#!/usr/bin/env python3
"""M3: перелинковка m_Script с dummy-DLL GUID'ов на UPM-пакетные GUID'ы.
Использование: remap_guids.py <projectDir> <dll-map.json> <package-map.json>
dll-map: {"entries":[{"key":"<guid>:<fid_signed>","type":"Full.TypeName"}]}
package-map: {"entries":[{"type":"Full.TypeName","guid":"...","fid":11500000}]}
В YAML fileID для DLL-типов записан как unsigned (fid & 0xFFFFFFFF).

AUDIT: файлы читаются/пишутся как байты (utf-8 + surrogateescape), поэтому невалидные байты и
переводы строк (CRLF) сохраняются без изменений; бинарные .asset (с NUL) не трогаются.
"""
import json
import os
import re
import sys

PAT = re.compile(r"\{fileID: (-?\d+), guid: ([0-9a-f]{32})")
EXTS = (".unity", ".prefab", ".asset", ".playable", ".anim", ".controller")  # .playable: без него Timeline пустые (камера меню, катсцены)


def build_repl(dll, pkg):
    pkg_by_type = {e["type"]: e for e in pkg["entries"]}
    repl = {}
    unmatched = []
    for e in dll["entries"]:
        guid, fid_signed = e["key"].split(":")
        t = e["type"]
        if t not in pkg_by_type:
            unmatched.append((e["key"], t))
            continue
        repl[(guid, fid_signed.strip())] = (pkg_by_type[t]["guid"], str(pkg_by_type[t]["fid"]))
    return repl, unmatched


def remap_text(text, repl):
    """Возвращает (новый_текст, число_замен)."""
    n = [0]

    def sub(m):
        key = (m.group(2), m.group(1))
        if key in repl:
            n[0] += 1
            pguid, pfid = repl[key]
            return "{fileID: %s, guid: %s" % (pfid, pguid)
        return m.group(0)

    return PAT.sub(sub, text), n[0]


def remap_project(project, repl):
    replacements = 0
    files_changed = 0
    for dp, _dns, fns in os.walk(os.path.join(project, "Assets")):
        for fn in fns:
            if not fn.endswith(EXTS):
                continue
            p = os.path.join(dp, fn)
            with open(p, "rb") as f:
                raw = f.read()
            if b"\x00" in raw:  # бинарная сериализация — не YAML
                continue
            text = raw.decode("utf-8", errors="surrogateescape")
            new, n = remap_text(text, repl)
            if n:
                with open(p, "wb") as f:
                    f.write(new.encode("utf-8", errors="surrogateescape"))
                replacements += n
                files_changed += 1
    return replacements, files_changed


def main(argv):
    project = argv[1]
    dll = json.load(open(argv[2], encoding="utf-8"))
    pkg = json.load(open(argv[3], encoding="utf-8"))
    repl, unmatched = build_repl(dll, pkg)
    print(f"remap entries: {len(repl)}, unmatched types: {unmatched}")
    replacements, files_changed = remap_project(project, repl)
    print(f"replacements: {replacements} in files: {files_changed}")
    if unmatched:
        print("WARNING unmatched dll types (refs left as-is):", unmatched)
    print("remap done")


if __name__ == "__main__":
    main(sys.argv)
