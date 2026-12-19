# SPDX-License-Identifier: GPL-3.0-or-later
import pathlib
import subprocess
import sys
import tempfile

tool = sys.argv[1:]
if not tool:
    raise SystemExit("Pass the executable or dotnet followed by the DLL")
root = pathlib.Path(__file__).parent
before = root / "before.a2l"
text = before.read_text(encoding="utf-8-sig")
count = 0


def check(args, status, expected=""):
    global count
    r = subprocess.run(tool + args, capture_output=True, timeout=15)
    assert r.returncode == status and expected.encode() in r.stdout, (r.stdout, r.stderr)
    if status:
        assert not r.stdout
    count += 1
    return r.stdout


check([], 2)
check([before], 0, "LIST\tECU\tTorque")
check([before, root / "after.a2l"], 0, "CHANGED\tECU\tTorque\tMAP@0x00001000\tMAP@0x00001200")
with tempfile.TemporaryDirectory() as folder:
    other = pathlib.Path(folder) / "other.a2l"
    def variant(data):
        other.write_text(data, encoding="utf-8")
        return [before, other]

    assert len(check(variant(text.replace("0x1000", "4096")), 0).splitlines()) == 1
    changed = check(variant(text.replace("Torque", "Pressure")), 0, "REMOVED")
    assert b"ADDED" in changed
    check(variant(text.replace(" MAP ", " CURVE ")), 0, "CHANGED")
    check(variant(text.replace('"Demo"', '"// /end /*"')), 0)
    item = text[text.index("/begin CHARACTERISTIC"):text.index("/end MODULE")]
    for invalid in ("", "/*", '/include "example"', text.replace("0x1000","-1"),
                    text.replace("0x1000","0x100000000"), text.replace("/end MODULE","/end BAD"),
                    text.replace("/end MODULE",item+"/end MODULE"),
                    text.replace("/end CHARACTERISTIC","ECU_ADDRESS_EXTENSION 1 /end CHARACTERISTIC")):
        check(variant(invalid), 2)
import json
report = json.loads(check(["--format", "json", before, root / "after.a2l"], 0))
assert report == [dict(status="CHANGED", module="ECU", characteristic="Torque",
                       before="MAP@0x00001000", after="MAP@0x00001200")]
assert json.loads(check(["--format","json",before,before],0)) == []
check(["--format","csv",before],0,"LIST,ECU,Torque,MAP@0x00001000,")
check(["--format","html",before],0,"<td>Torque</td>")
check(["--format","unknown",before],2)
demo = json.loads(check(["--format", "json", root / "demo-v1.a2l", root / "demo-v2.a2l"], 0))
assert len(demo)==8
assert {s:sum(r["status"]==s for r in demo) for s in ("ADDED","REMOVED","CHANGED")}=={"ADDED":2,"REMOVED":2,"CHANGED":4}
assert demo[-1]["before"].startswith("VALUE@") and demo[-1]["after"].startswith("MAP@")
csv_demo = check(["--format", "csv", root / "demo-v1.a2l", root / "demo-v2.a2l"], 0)
assert csv_demo.splitlines() == (root / "example.csv").read_bytes().splitlines()
print(count, "checks passed")
for doc in ("README.md", "README.pl.md", "CONTRIBUTING.md"):
    assert "\ufffd" not in (root / doc).read_text(encoding="utf-8-sig")
