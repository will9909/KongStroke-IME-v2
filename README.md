# 港筆輸入法（KongStroke）獨立安裝檔自動編譯套件

本套件基於開源專案 [rime/weasel](https://github.com/rime/weasel)（GPL v3 授權），透過 **GitHub Actions** 在雲端自動完成改名、換圖示、整合字庫與設定程式，並產出單一獨立安裝檔 **`KongStroke_Setup.exe`**。

安裝到新電腦後：
- **完全無需另行安裝小狼毫**
- `Win + Space` 鍵盤清單直接顯示 **「港筆輸入法」** 與專屬 **「港」** 字圖示
- 內置最新 v3 港筆字庫（已修正 `排`、`純`、`朗`、`今` 及全面香港筆順與常用字排序）
- 內置 **選字記憶功能**（記憶檔獨立存於 `文件\KongStroke_UserData\kongstroke_freq.tsv`，重裝亦保留）
- 內置 **`KongStroke_Settings.exe`**（自動於桌面建立捷徑，字首功能預設 OFF、標點符號預設跟隨中英文）

## 使用步驟（免裝 Visual Studio，約 15 分鐘完成）

1. 登入 GitHub，按右上角 **+** → **New repository**，建立一個新倉庫（例如命名為 `KongStroke-IME`）。
2. 將本壓縮包解壓後的**全部資料夾與檔案**（包括 `.github/`、`scripts/`、`kongstroke_assets/`、`kongstroke_data/`、`README.md`）上傳（或 `git push`）到該倉庫的根目錄。
3. 在 GitHub 倉庫上方點擊 **Actions** 分頁。
4. 在左側選取 **Build KongStroke Standalone Installer**，然後按右側的 **Run workflow** 按鈕。
5. 等待雲端自動編譯完成（出現綠色勾號）後，點入該次執行紀錄，在最下方的 **Artifacts** 下載 **`KongStroke_Setup_Windows`**，解壓即得 **`KongStroke_Setup.exe`**。

> **授權提醒**：由於底層引擎源自 GPL v3 開源的 [rime/weasel](https://github.com/rime/weasel)，若你日後將編譯出的 `KongStroke_Setup.exe` 公開發佈給他人使用，請一併保持此倉庫為公開（Public）以符合 GPL v3 條款；如只作個人自用，倉庫設為 Private 即可。
