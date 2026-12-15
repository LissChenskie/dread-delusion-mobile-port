import os
import sys
import tempfile
import unittest

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
try:
    import overlay_lint as ol
except ImportError:  # tree-sitter не установлен — тесты линтера пропускаются
    ol = None

BASE = """using UnityEngine;
public class Foo : MonoBehaviour
{
\tpublic int a;
\tpublic string b;
\tpublic void Run()
\t{
\t}
\tpublic void Stop(int x)
\t{
\t}
}
"""


def run(overlay_src, extra_overlay=None):
    with tempfile.TemporaryDirectory() as d:
        bd, od = os.path.join(d, "base"), os.path.join(d, "ov")
        os.makedirs(bd)
        os.makedirs(od)
        open(os.path.join(bd, "Foo.cs"), "w").write(BASE)
        open(os.path.join(od, "Foo.cs"), "w").write(overlay_src)
        for name, src in (extra_overlay or {}).items():
            open(os.path.join(od, name), "w").write(src)
        return ol.lint(bd, od)


@unittest.skipIf(ol is None, "tree-sitter не установлен")
class LintTests(unittest.TestCase):
    def test_clean_overlay_passes(self):
        e, w = run(BASE.replace("public void Run()\n\t{\n\t}", "public void Run()\n\t{\n\t\tint z = 1;\n\t}"))
        self.assertEqual((e, w), ([], []))

    def test_extra_private_field_and_method_are_ok(self):
        e, _ = run(BASE.replace("public string b;", "public string b;\n\tprivate float extra;").replace(
            "public void Stop(int x)", "private void Helper()\n\t{\n\t}\n\tpublic void Stop(int x)"))
        self.assertEqual(e, [])

    def test_missing_field_is_error(self):
        e, _ = run(BASE.replace("\tpublic string b;\n", ""))
        self.assertTrue(any("Foo.b" in x and "потеряно" in x for x in e), e)

    def test_field_type_change_is_error(self):
        e, _ = run(BASE.replace("public int a;", "public float a;"))
        self.assertTrue(any("Foo.a" in x and "тип изменён" in x for x in e), e)

    def test_field_reorder_is_error(self):
        e, _ = run(BASE.replace("\tpublic int a;\n\tpublic string b;\n", "\tpublic string b;\n\tpublic int a;\n"))
        self.assertTrue(any("порядок полей" in x for x in e), e)

    def test_missing_method_is_error(self):
        e, _ = run(BASE.replace("public void Stop(int x)\n\t{\n\t}\n", ""))
        self.assertTrue(any("Foo.Stop" in x for x in e), e)

    def test_syntax_error_is_error(self):
        e, _ = run(BASE.replace("public void Run()", "public void Run(") )
        self.assertTrue(any("синтаксическая" in x for x in e), e)

    def test_unresolved_member_is_warning_only(self):
        other = "using UnityEngine;\npublic class Bar : MonoBehaviour\n{\n\tpublic void X()\n\t{\n\t\tFoo.Instance.Nope();\n\t}\n}\n"
        e, w = run(BASE, {"Bar.cs": other})
        self.assertEqual(e, [])
        self.assertTrue(any("Foo.Nope" in x for x in w), w)


if __name__ == "__main__":
    unittest.main()
