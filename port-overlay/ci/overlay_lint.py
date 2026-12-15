#!/usr/bin/env python3
"""Быстрый линтер overlay-скриптов против базовых заглушек (секунды вместо 30-минутной Unity-сборки).

Ловит классы ошибок, на которых уже падали сборки:
  1. синтаксические ошибки C# (tree-sitter);
  2. [ERROR] переписанный класс потерял/переименовал/переставил/сменил тип сериализуемого поля базы
     (ломает раскладку данных сцен);
  3. [ERROR] переписанный класс потерял метод базы (CS1061 в других файлах);
  4. [WARN]  ссылка Type.Member / Type.Instance.Member на член, которого нет в цепочке классов проекта.

Использование: overlay_lint.py <base_scripts_dir> <overlay_scripts_dir>
Требует: pip install tree-sitter tree-sitter-c-sharp
"""
import glob
import os
import re
import sys

import tree_sitter_c_sharp as tcs
from tree_sitter import Language, Parser

PARSER = Parser(Language(tcs.language()))
TYPE_KINDS = ("class_declaration", "struct_declaration", "enum_declaration", "interface_declaration")
UNITY_MEMBERS = {
    "gameObject", "transform", "name", "tag", "enabled", "GetComponent", "GetComponentInChildren",
    "GetComponentInParent", "GetComponents", "GetComponentsInChildren", "GetComponentsInParent",
    "StartCoroutine", "StopCoroutine", "StopAllCoroutines", "Invoke", "InvokeRepeating", "CancelInvoke",
    "hideFlags", "isActiveAndEnabled", "useGUILayout", "BroadcastMessage", "SendMessage",
    "SendMessageUpwards", "TryGetComponent", "CompareTag", "Destroy", "Instantiate", "DontDestroyOnLoad",
    "FindObjectOfType", "FindObjectsOfType", "ToString", "GetType", "Equals", "GetHashCode",
    "GetInstanceID", "instance", "Instance", "Awake", "Start", "Update", "OnEnable", "OnDisable",
    "OnDestroy", "FixedUpdate", "LateUpdate", "Reset", "OnValidate", "IsInvoking", "Init",
}


def _txt(node, src):
    return src[node.start_byte:node.end_byte].decode("utf-8", "replace")


def _walk(node):
    yield node
    for c in node.children:
        yield from _walk(c)


def syntax_errors(src):
    tree = PARSER.parse(src)
    return [n.start_point[0] + 1 for n in _walk(tree.root_node) if n.type == "ERROR" or n.is_missing]


def collect_types(src):
    """class name -> {'node','fields','methods','members','bases'}"""
    tree = PARSER.parse(src)
    out = {}
    for node in _walk(tree.root_node):
        if node.type not in TYPE_KINDS:
            continue
        name_node = node.child_by_field_name("name")
        if name_node is None:
            continue
        name = _txt(name_node, src)
        if name.startswith("_003C"):  # compiler-generated iterator/closure classes
            continue
        info = {"fields": [], "methods": set(), "members": set(), "bases": []}
        for bl in (c for c in node.children if c.type == "base_list"):
            for t in bl.children:
                if t.type in ("identifier", "generic_name", "qualified_name"):
                    info["bases"].append(re.sub(r"<.*", "", _txt(t, src)).split(".")[-1])
        body = node.child_by_field_name("body")
        if body is not None:
            for m in body.children:
                if m.type == "field_declaration":
                    for vd in (c for c in m.children if c.type == "variable_declaration"):
                        ty = re.sub(r"\s+", "", _txt(vd.child_by_field_name("type"), src))
                        for d in (c for c in vd.children if c.type == "variable_declarator"):
                            fname = _txt(d.children[0], src)
                            info["fields"].append((fname, ty))
                            info["members"].add(fname)
                elif m.type == "method_declaration":
                    nm = _txt(m.child_by_field_name("name"), src)
                    pl = m.child_by_field_name("parameters")
                    info["methods"].add((nm, re.sub(r"\s+", " ", _txt(pl, src)) if pl else "()"))
                    info["members"].add(nm)
                elif m.type in ("property_declaration", "enum_member_declaration", "class_declaration",
                                "struct_declaration", "enum_declaration", "delegate_declaration"):
                    n = m.child_by_field_name("name")
                    if n is not None:
                        info["members"].add(_txt(n, src))
                elif m.type == "event_field_declaration":
                    info["members"].update(re.findall(r"\b(\w+)\s*[;,]", _txt(m, src)))
        out.setdefault(name, info)
    return out


def _chain_members(universe, cls, seen=None):
    seen = seen if seen is not None else set()
    if cls in seen or cls not in universe:
        return set()
    seen.add(cls)
    members = set(universe[cls]["members"])
    for b in universe[cls]["bases"]:
        members |= _chain_members(universe, b, seen)
    return members


def lint(base_dir, overlay_dir):
    errors, warnings = [], []
    base_files = {os.path.relpath(f, base_dir): f for f in glob.glob(os.path.join(base_dir, "**", "*.cs"), recursive=True)}
    overlay_files = sorted(glob.glob(os.path.join(overlay_dir, "*.cs")))

    universe = {}
    for rel, f in base_files.items():
        if os.path.basename(f) in {os.path.basename(o) for o in overlay_files}:
            continue  # заменён overlay'ем — берём версию overlay
        universe.update(collect_types(open(f, "rb").read()))
    overlay_types = {}
    for f in overlay_files:
        t = collect_types(open(f, "rb").read())
        overlay_types[f] = t
        universe.update(t)

    for f in overlay_files:
        name = os.path.basename(f)
        src = open(f, "rb").read()
        for line in syntax_errors(src):
            errors.append(f"{name}:{line}: синтаксическая ошибка C#")
        bpath = base_files.get(name)
        if bpath is None:
            continue
        base_types = collect_types(open(bpath, "rb").read())
        for cname, binfo in base_types.items():
            oinfo = overlay_types[f].get(cname)
            if oinfo is None:
                errors.append(f"{name}: класс {cname} из базы отсутствует в overlay")
                continue
            bf = [x[0] for x in binfo["fields"]]
            of = [x[0] for x in oinfo["fields"]]
            bty = dict(binfo["fields"])
            oty = dict(oinfo["fields"])
            for fld in bf:
                if fld not in oty:
                    errors.append(f"{name}: {cname}.{fld} — поле базы потеряно (сломает раскладку сериализации)")
                elif bty[fld] != oty[fld]:
                    errors.append(f"{name}: {cname}.{fld} — тип изменён {bty[fld]} -> {oty[fld]}")
            if [x for x in of if x in bf] != [x for x in bf if x in of]:
                errors.append(f"{name}: {cname} — порядок полей базы нарушен")
            omethods = {m[0] for m in oinfo["methods"]}
            for mname, _sig in sorted(binfo["methods"]):
                if mname not in omethods:
                    errors.append(f"{name}: {cname}.{mname}() — метод базы отсутствует (CS1061 в других файлах)")

    unity = UNITY_MEMBERS
    for f in overlay_files:
        s = open(f, encoding="utf-8", errors="replace").read()
        s = re.sub(r"//.*", "", s)
        s = re.sub(r'"(?:\\.|[^"\\])*"', '""', s)
        seen = set()
        for pat in (r"\b([A-Z]\w+)\.(?:Instance|instance)\.(\w+)", r"\b([A-Z]\w+)\.([A-Za-z_]\w*)"):
            for m in re.finditer(pat, s):
                c, mem = m.groups()
                if c in universe and mem not in unity and mem not in _chain_members(universe, c) and (c, mem) not in seen:
                    seen.add((c, mem))
                    warnings.append(f"{os.path.basename(f)}: {c}.{mem} не найден в цепочке классов проекта")
    return errors, warnings


def main(argv):
    errors, warnings = lint(argv[1], argv[2])
    for w in warnings:
        print(f"::warning::{w}")
    for e in errors:
        print(f"::error::{e}")
    print(f"overlay_lint: errors={len(errors)} warnings={len(warnings)}")
    return 1 if errors else 0


if __name__ == "__main__":
    sys.exit(main(sys.argv))
