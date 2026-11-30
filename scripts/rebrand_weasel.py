#!/usr/bin/env python3
"""
Rebrand rime/weasel source tree to KongStroke (港筆輸入法) before building.
"""
import os
import re
import shutil
import sys

WEASEL_DIR = os.path.abspath(sys.argv[1]) if len(sys.argv) > 1 else os.path.abspath("weasel")
REPO_ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), ".."))
ASSETS_DIR = os.path.join(REPO_ROOT, "kongstroke_assets")
DATA_DIR = os.path.join(REPO_ROOT, "kongstroke_data")

print(f"[Rebrand] Weasel source dir: {WEASEL_DIR}")
print(f"[Rebrand] KongStroke data dir: {DATA_DIR}")

# 1. Replace icons in resource/
res_dir = os.path.join(WEASEL_DIR, "resource")
ico_main = os.path.join(ASSETS_DIR, "kongstroke.ico")
ico_en = os.path.join(ASSETS_DIR, "kongstroke_en.ico")

for target_ico in ["weasel.ico", "zh.ico"]:
    dst = os.path.join(res_dir, target_ico)
    if os.path.exists(dst):
        shutil.copy2(ico_main, dst)
        print(f"  [OK] Replaced icon: {dst}")

en_dst = os.path.join(res_dir, "en.ico")
if os.path.exists(en_dst) and os.path.exists(ico_en):
    shutil.copy2(ico_en, en_dst)
    print(f"  [OK] Replaced icon: {en_dst}")

# 2. Replace user-visible display names
replacements = [
    ("【小狼毫】", "【港筆輸入法】"),
    ("小狼毫輸入法", "港筆輸入法"),
    ("小狼毫输入法", "港筆輸入法"),
    ("小狼毫算法服務", "港筆輸入法服務"),
    ("小狼毫算法服务", "港筆輸入法服務"),
    ("小狼毫", "港筆輸入法"),
]

target_exts = (".rc", ".cpp", ".h", ".nsi", ".nsh")
scan_dirs = [
    os.path.join(WEASEL_DIR, "WeaselTSF"),
    os.path.join(WEASEL_DIR, "WeaselSetup"),
    os.path.join(WEASEL_DIR, "WeaselServer"),
    os.path.join(WEASEL_DIR, "WeaselDeployer"),
    os.path.join(WEASEL_DIR, "output"),
]

patched_files = 0
for sdir in scan_dirs:
    if not os.path.isdir(sdir):
        continue
    for dirpath, _, filenames in os.walk(sdir):
        for fn in filenames:
            if not fn.lower().endswith(target_exts):
                continue
            fpath = os.path.join(dirpath, fn)
            raw = open(fpath, "rb").read()
            encoding = None
            if raw.startswith(b"\xff\xfe"):
                encoding = "utf-16"
            else:
                try:
                    raw.decode("utf-8")
                    encoding = "utf-8"
                except UnicodeDecodeError:
                    continue
            text = raw.decode(encoding)
            new_text = text
            for old_s, new_s in replacements:
                new_text = new_text.replace(old_s, new_s)
            if new_text != text:
                with open(fpath, "wb") as f:
                    f.write(new_text.encode(encoding))
                patched_files += 1
                print(f"  [OK] Patched display strings in: {os.path.relpath(fpath, WEASEL_DIR)}")

print(f"[Rebrand] Patched {patched_files} source/resource files.")

# 3. Copy KongStroke Rime files into weasel/output/kongstroke_bundle/
bundle_dir = os.path.join(WEASEL_DIR, "output", "kongstroke_bundle")
os.makedirs(bundle_dir, exist_ok=True)
for fn in ["default.custom.yaml", "g6code.dict.yaml", "g6code.schema.yaml", "rime.lua", "weasel.custom.yaml"]:
    shutil.copy2(os.path.join(DATA_DIR, fn), os.path.join(bundle_dir, fn))
print(f"  [OK] Staged 5 KongStroke data files into {bundle_dir}")

# 4. Patch output/install.nsi safely using lambda (no backslash escape issues)
nsi_path = os.path.join(WEASEL_DIR, "output", "install.nsi")
if os.path.exists(nsi_path):
    nsi_raw = open(nsi_path, "rb").read()
    has_bom = nsi_raw.startswith(b"\xef\xbb\xbf")
    nsi_text = nsi_raw.decode("utf-8-sig")

    nsi_text = re.sub(
        r'OutFile\s+"[^"]+"',
        lambda m: 'OutFile "archives\\KongStroke_Setup.exe"',
        nsi_text,
        count=1
    )

    kongstroke_nsi_snippet = (
        "\r\n"
        "  ; === KongStroke Bundled Data & Settings App ===\r\n"
        '  CreateDirectory "$APPDATA\\Rime"\r\n'
        '  SetOutPath "$APPDATA\\Rime"\r\n'
        '  File "kongstroke_bundle\\default.custom.yaml"\r\n'
        '  File "kongstroke_bundle\\g6code.dict.yaml"\r\n'
        '  File "kongstroke_bundle\\g6code.schema.yaml"\r\n'
        '  File "kongstroke_bundle\\rime.lua"\r\n'
        '  File "kongstroke_bundle\\weasel.custom.yaml"\r\n'
        "\r\n"
        "  ; Preserve persistent user typing memory folder outside Rime directory\r\n"
        '  CreateDirectory "$DOCUMENTS\\KongStroke_UserData"\r\n'
        "\r\n"
        "  ; Install KongStroke Settings GUI app + Desktop shortcut\r\n"
        '  SetOutPath "$APPDATA\\Rime"\r\n'
        '  File "kongstroke_bundle\\KongStroke_Settings.exe"\r\n'
        '  CreateShortCut "$DESKTOP\\KongStroke Settings.lnk" "$APPDATA\\Rime\\KongStroke_Settings.exe" "" "$APPDATA\\Rime\\KongStroke_Settings.exe" 0\r\n'
        "  ; === End KongStroke Bundle ===\r\n"
    )

    if 'WeaselDeployer.exe' in nsi_text:
        nsi_text = re.sub(
            r'([ \t]*ExecWait\s+[^\r\n]*WeaselDeployer\.exe[^\r\n]*)',
            lambda m: kongstroke_nsi_snippet + '\r\n' + m.group(1),
            nsi_text,
            count=1
        )
    else:
        nsi_text = nsi_text.replace("SectionEnd", kongstroke_nsi_snippet + "\r\nSectionEnd", 1)

    with open(nsi_path, "wb") as f:
        if has_bom:
            f.write(b"\xef\xbb\xbf")
        f.write(nsi_text.encode("utf-8"))
    print(f"  [OK] Patched NSIS installer script: {nsi_path}")

print("[Rebrand] Completed successfully.")
