import os
import sys
import tempfile
import unittest

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import remap_guids as rg  # noqa: E402

OLD = "a" * 32
NEW = "b" * 32
DLL = {"entries": [{"key": f"{OLD}:-123", "type": "Foo.Bar"}, {"key": f"{OLD}:7", "type": "Missing.Type"}]}
PKG = {"entries": [{"type": "Foo.Bar", "guid": NEW, "fid": 11500000}]}


class RemapTests(unittest.TestCase):
    def test_build_repl_reports_unmatched(self):
        repl, unmatched = rg.build_repl(DLL, PKG)
        self.assertEqual(repl, {(OLD, "-123"): (NEW, "11500000")})
        self.assertEqual(unmatched, [(f"{OLD}:7", "Missing.Type")])

    def test_remap_text_only_matching_pairs(self):
        repl, _ = rg.build_repl(DLL, PKG)
        text = f"m_Script: {{fileID: -123, guid: {OLD}, type: 3}}\nx: {{fileID: 7, guid: {OLD}, type: 3}}"
        new, n = rg.remap_text(text, repl)
        self.assertEqual(n, 1)
        self.assertIn(f"{{fileID: 11500000, guid: {NEW}, type: 3}}", new)
        self.assertIn(f"{{fileID: 7, guid: {OLD}, type: 3}}", new)  # не в карте — не тронут

    def test_project_preserves_crlf_invalid_bytes_and_binary(self):
        repl, _ = rg.build_repl(DLL, PKG)
        with tempfile.TemporaryDirectory() as d:
            ad = os.path.join(d, "Assets")
            os.makedirs(ad)
            yaml = (f"a: 1\r\nm_Script: {{fileID: -123, guid: {OLD}, type: 3}}\r\n").encode() + b"junk \xff\xfe end\r\n"
            with open(os.path.join(ad, "a.unity"), "wb") as f:
                f.write(yaml)
            binary = b"\x00\x01" + f"{{fileID: -123, guid: {OLD}".encode()
            with open(os.path.join(ad, "b.asset"), "wb") as f:
                f.write(binary)
            with open(os.path.join(ad, "c.txt"), "wb") as f:
                f.write(f"{{fileID: -123, guid: {OLD}".encode())
            n, files = rg.remap_project(d, repl)
            self.assertEqual((n, files), (1, 1))
            out = open(os.path.join(ad, "a.unity"), "rb").read()
            self.assertEqual(out, yaml.replace(OLD.encode(), NEW.encode()).replace(b"fileID: -123", b"fileID: 11500000"))
            self.assertEqual(open(os.path.join(ad, "b.asset"), "rb").read(), binary)


if __name__ == "__main__":
    unittest.main()
