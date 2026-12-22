#!/usr/bin/env python3
"""Заменяет шейдеры-пустышки TextMeshPro из экспорта AssetRipper на настоящие из пакета TMP.

Пустышки рисуют каждый глиф сплошным прямоугольником («квадратики вместо текста»).
Содержимое .shader заменяется, .meta остаётся — GUID и ссылки материалов не меняются.
Использование: real_tmp_shaders.py <game-project> [локальный TMP Essential Resources.unitypackage]
"""
import io
import pathlib
import re
import sys
import tarfile
import urllib.request

VERSION = "3.0.6"
URLS = [
    f"https://packages.unity.com/com.unity.textmeshpro/-/com.unity.textmeshpro-{VERSION}.tgz",
    f"https://codeload.github.com/needle-mirror/com.unity.textmeshpro/tar.gz/refs/tags/{VERSION}",
]
NAME_RE = re.compile(rb'^\s*Shader\s+"([^"]+)"', re.M)


def fetch_essentials():
    for url in URLS:
        try:
            data = urllib.request.urlopen(url, timeout=120).read()
            with tarfile.open(fileobj=io.BytesIO(data), mode="r:gz") as tar:
                for member in tar.getmembers():
                    if member.name.endswith("TMP Essential Resources.unitypackage"):
                        print(f"TMP essentials from {url}")
                        return tar.extractfile(member).read()
        except Exception as ex:  # пробуем следующий источник
            print(f"warning: {url}: {ex}")
    sys.exit("error: не удалось получить TMP Essential Resources")


def read_package(data):
    """unitypackage = tar.gz с папками <guid>/{asset,pathname}."""
    paths, assets = {}, {}
    with tarfile.open(fileobj=io.BytesIO(data), mode="r:gz") as tar:
        for member in tar.getmembers():
            parts = member.name.lstrip("./").split("/")
            if len(parts) != 2 or not member.isfile():
                continue
            guid, kind = parts
            if kind == "pathname":
                paths[guid] = tar.extractfile(member).read().decode("utf-8").splitlines()[0]
            elif kind == "asset":
                assets[guid] = tar.extractfile(member).read()
    return {paths[g]: assets[g] for g in paths if g in assets}


def main():
    shader_dir = pathlib.Path(sys.argv[1]) / "Assets" / "Shader"
    data = pathlib.Path(sys.argv[2]).read_bytes() if len(sys.argv) > 2 else fetch_essentials()
    files = read_package(data)
    real = {}
    for path, content in files.items():
        if path.endswith(".shader"):
            match = NAME_RE.search(content)
            if match:
                real[match.group(1)] = content
    replaced, missing = 0, []
    for stub in sorted(shader_dir.glob("TextMeshPro*.shader")):
        match = NAME_RE.search(stub.read_bytes())
        name = match.group(1) if match else None
        if name in real:
            stub.write_bytes(real[name])
            replaced += 1
            print(f"replaced: {stub.name} ({name.decode()})")
        else:
            missing.append(stub.name)
    includes = [p for p in files if p.endswith(".cginc")]
    for path in includes:
        (shader_dir / pathlib.PurePosixPath(path).name).write_bytes(files[path])
    print(f"TMP shaders replaced: {replaced}, includes: {len(includes)}")
    if missing or not replaced or not includes:
        sys.exit(f"error: TMP shaders not replaced: {missing}")


if __name__ == "__main__":
    main()
