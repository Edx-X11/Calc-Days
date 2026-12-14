"""Gets the app ready to build: copies the website into app/dist (with a small script so outside links open in the
browser), and stamps the version from pyproject.toml (or the first argument) into the app's files."""
import json, os, re, shutil, sys, tomllib

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.dirname(HERE)
version = sys.argv[1] if len(sys.argv) > 1 and sys.argv[1] else tomllib.load(open(os.path.join(ROOT, "pyproject.toml"), "rb"))["project"]["version"]
version = version.lstrip("v")

dist = os.path.join(HERE, "dist")
shutil.rmtree(dist, ignore_errors=True)
shutil.copytree(os.path.join(ROOT, "site"), dist, ignore=shutil.ignore_patterns("vrchat", "vpm*", "CNAME", "*.unitypackage"))
OPEN_OUTSIDE = (
    "<script>document.addEventListener('click',function(e){var a=e.target.closest&&e.target.closest('a[href]');"
    "if(!a)return;var u=a.href;if(/^(https?:|mailto:|vcc:)/.test(u)&&a.host!==location.host){e.preventDefault();"
    "try{window.__TAURI__.opener.openUrl(u)}catch(x){}}},true)</script>")
for name in os.listdir(dist):
    if name.endswith(".html"):
        p = os.path.join(dist, name)
        s = open(p, encoding="utf-8").read()
        s = s.replace("</body>", OPEN_OUTSIDE + "</body>", 1)
        open(p, "w", encoding="utf-8").write(s)

conf_path = os.path.join(HERE, "src-tauri", "tauri.conf.json")
conf = json.load(open(conf_path))
conf["version"] = version
json.dump(conf, open(conf_path, "w"), indent=2)
cargo = os.path.join(HERE, "src-tauri", "Cargo.toml")
s = open(cargo).read()
s = re.sub(r'^version = ".*?"', 'version = "' + version + '"', s, count=1, flags=re.M)
open(cargo, "w").write(s)
print("EDX Days", version, "ready in app/dist")
