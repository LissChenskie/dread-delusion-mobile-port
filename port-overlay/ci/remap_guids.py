#!/usr/bin/env python3
"""M3: перелинковка m_Script с dummy-DLL GUID'ов на UPM-пакетные GUID'ы.
Использование: remap_guids.py <projectDir> <dll-map.json> <package-map.json>
dll-map: {"entries":[{"key":"<guid>:<fid_signed>","type":"Full.TypeName"}]}
package-map: {"entries":[{"type":"Full.TypeName","guid":"...","fid":11500000}]}
В YAML fileID для DLL-типов записан как unsigned (fid & 0xFFFFFFFF).
"""
import json
import os
import re
import sys

project = sys.argv[1]
dll = json.load(open(sys.argv[2], encoding="utf-8"))
pkg = json.load(open(sys.argv[3], encoding="utf-8"))
pkg_by_type = {e["type"]: e for e in pkg["entries"]}

repl = {}
unmatched = []
for e in dll["entries"]:
    guid, fid_signed = e["key"].split(":")
    # В YAML fileID записан со знаком (бывает отрицательным) — сравниваем как есть.
    t = e["type"]
    if t not in pkg_by_type:
        unmatched.append((e["key"], t))
        continue
    repl[(guid, fid_signed.strip())] = (pkg_by_type[t]["guid"], str(pkg_by_type[t]["fid"]))

print(f"remap entries: {len(repl)}, unmatched types: {unmatched}")

pat = re.compile(r"\{fileID: (-?\d+), guid: ([0-9a-f]{32})")
counter = [0, 0]  # replacements, files changed


def sub(m):
    key = (m.group(2), m.group(1))
    if key in repl:
        counter[0] += 1
        pguid, pfid = repl[key]
        return "{fileID: %s, guid: %s" % (pfid, pguid)
    return m.group(0)


assets = os.path.join(project, "Assets")
for dp, _dns, fns in os.walk(assets):
    for fn in fns:
        if not fn.endswith((".unity", ".prefab", ".asset")):
            continue
        p = os.path.join(dp, fn)
        with open(p, encoding="utf-8", errors="ignore") as f:
            text = f.read()
        new = pat.sub(sub, text)
        if new != text:
            with open(p, "w", encoding="utf-8", newline="") as f:
                f.write(new)
            counter[1] += 1

print(f"replacements: {counter[0]} in files: {counter[1]}")
if unmatched:
    print("WARNING unmatched dll types (refs left as-is):", unmatched)
print("remap done")
