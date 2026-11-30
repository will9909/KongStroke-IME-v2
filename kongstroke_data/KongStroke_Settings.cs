using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Win32;

namespace KongStrokeSettings
{
    public class SettingsForm : Form
    {
        private RadioButton rbRadOff;
        private RadioButton rbRadOn;

        private RadioButton rbPunctHalf;
        private RadioButton rbPunctFull;
        private RadioButton rbPunctAuto;

        private RadioButton rbSel12345;
        private RadioButton rbSel09876;

        private RadioButton rbLayoutUio;
        private RadioButton rbLayoutNumpad;

        private RadioButton rbMemOn;
        private RadioButton rbMemOff;

        private Label lblStatus;
        private Button btnSave;
        private Button btnMemFolder;
        private Button btnReset;
        private Button btnClose;

        private string rimeDir;
        private string luaPath;
        private string schemaPath;
        private string memDir;

        public SettingsForm()
        {
            rimeDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Rime");
            luaPath = Path.Combine(rimeDir, "rime.lua");
            schemaPath = Path.Combine(rimeDir, "g6code.schema.yaml");
            memDir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "KongStroke_UserData");

            InitializeUI();
            LoadCurrentSettings();
        }

        private void InitializeUI()
        {
            this.Text = "港筆 KongStroke 設定";
            this.ClientSize = new Size(476, 560);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Microsoft JhengHei UI", 9.5F, FontStyle.Regular);
            this.BackColor = Color.White;

            Label lblTitle = new Label();
            lblTitle.Text = "港筆 KongStroke (Rime 小狼毫) 偏好設定";
            lblTitle.Font = new Font("Microsoft JhengHei UI", 11.5F, FontStyle.Bold);
            lblTitle.Location = new Point(18, 14);
            lblTitle.Size = new Size(440, 28);
            this.Controls.Add(lblTitle);

            // Group 1: 字首／部首功能
            GroupBox gbRad = new GroupBox();
            gbRad.Text = "1. 字首／部首功能 (Radical Mode)";
            gbRad.Location = new Point(18, 48);
            gbRad.Size = new Size(440, 72);

            rbRadOff = new RadioButton();
            rbRadOff.Text = "關閉 OFF（預設：純筆畫直出，不顯示部首鎖定）";
            rbRadOff.Location = new Point(14, 22);
            rbRadOff.Size = new Size(412, 22);

            rbRadOn = new RadioButton();
            rbRadOn.Text = "開啟 ON（輸入部首筆畫按 1 鎖定字首／部首）";
            rbRadOn.Location = new Point(14, 44);
            rbRadOn.Size = new Size(412, 22);

            gbRad.Controls.Add(rbRadOff);
            gbRad.Controls.Add(rbRadOn);
            this.Controls.Add(gbRad);

            // Group 2: 標點符號模式
            GroupBox gbPunct = new GroupBox();
            gbPunct.Text = "2. 標點符號模式 (Punctuation)";
            gbPunct.Location = new Point(18, 128);
            gbPunct.Size = new Size(440, 96);

            rbPunctAuto = new RadioButton();
            rbPunctAuto.Text = "根據中英文自動切換（預設：中文全形、英文半形）";
            rbPunctAuto.Location = new Point(14, 22);
            rbPunctAuto.Size = new Size(412, 22);

            rbPunctHalf = new RadioButton();
            rbPunctHalf.Text = "總是半形符號（, . ? !）";
            rbPunctHalf.Location = new Point(14, 44);
            rbPunctHalf.Size = new Size(412, 22);

            rbPunctFull = new RadioButton();
            rbPunctFull.Text = "總是全形符號（， 。 ？ ！）";
            rbPunctFull.Location = new Point(14, 66);
            rbPunctFull.Size = new Size(412, 22);

            gbPunct.Controls.Add(rbPunctAuto);
            gbPunct.Controls.Add(rbPunctHalf);
            gbPunct.Controls.Add(rbPunctFull);
            this.Controls.Add(gbPunct);

            // Group 3: 選字記憶功能
            GroupBox gbMem = new GroupBox();
            gbMem.Text = "3. 選字記憶功能 (Smart Frequency Memory)";
            gbMem.Location = new Point(18, 232);
            gbMem.Size = new Size(440, 72);

            rbMemOn = new RadioButton();
            rbMemOn.Text = "開啟 ON（預設：打得越多排越前，重裝亦保留記憶）";
            rbMemOn.Location = new Point(14, 22);
            rbMemOn.Size = new Size(412, 22);

            rbMemOff = new RadioButton();
            rbMemOff.Text = "關閉 OFF（固定使用預設常用字排序）";
            rbMemOff.Location = new Point(14, 44);
            rbMemOff.Size = new Size(412, 22);

            gbMem.Controls.Add(rbMemOn);
            gbMem.Controls.Add(rbMemOff);
            this.Controls.Add(gbMem);

            // Group 4: 選字數字鍵
            GroupBox gbSel = new GroupBox();
            gbSel.Text = "4. 選字數字鍵 (Selection Keys)";
            gbSel.Location = new Point(18, 312);
            gbSel.Size = new Size(440, 72);

            rbSel12345 = new RadioButton();
            rbSel12345.Text = "1–9 正序選字（預設）";
            rbSel12345.Location = new Point(14, 22);
            rbSel12345.Size = new Size(412, 22);

            rbSel09876 = new RadioButton();
            rbSel09876.Text = "0–9 倒序選字（右手單手）";
            rbSel09876.Location = new Point(14, 44);
            rbSel09876.Size = new Size(412, 22);

            gbSel.Controls.Add(rbSel12345);
            gbSel.Controls.Add(rbSel09876);
            this.Controls.Add(gbSel);

            // Group 5: 筆畫按鍵佈局
            GroupBox gbLayout = new GroupBox();
            gbLayout.Text = "5. 筆畫按鍵佈局 (Stroke Layout)";
            gbLayout.Location = new Point(18, 392);
            gbLayout.Size = new Size(440, 72);

            rbLayoutUio = new RadioButton();
            rbLayoutUio.Text = "字母鍵 U I O J K L（預設）";
            rbLayoutUio.Location = new Point(14, 22);
            rbLayoutUio.Size = new Size(412, 22);

            rbLayoutNumpad = new RadioButton();
            rbLayoutNumpad.Text = "右側數字鍵盤 Numpad";
            rbLayoutNumpad.Location = new Point(14, 44);
            rbLayoutNumpad.Size = new Size(412, 22);

            gbLayout.Controls.Add(rbLayoutUio);
            gbLayout.Controls.Add(rbLayoutNumpad);
            this.Controls.Add(gbLayout);

            // Status label
            lblStatus = new Label();
            lblStatus.Text = "";
            lblStatus.ForeColor = Color.FromArgb(0, 102, 204);
            lblStatus.Location = new Point(18, 474);
            lblStatus.Size = new Size(440, 22);
            this.Controls.Add(lblStatus);

            // Buttons
            btnSave = new Button();
            btnSave.Text = "儲存並重新部署";
            btnSave.Location = new Point(18, 504);
            btnSave.Size = new Size(135, 34);
            btnSave.BackColor = Color.FromArgb(28, 28, 28);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Click += new EventHandler(BtnSave_Click);
            this.Controls.Add(btnSave);

            btnMemFolder = new Button();
            btnMemFolder.Text = "記憶檔資料夾";
            btnMemFolder.Location = new Point(161, 504);
            btnMemFolder.Size = new Size(112, 34);
            btnMemFolder.Click += new EventHandler(BtnMemFolder_Click);
            this.Controls.Add(btnMemFolder);

            btnReset = new Button();
            btnReset.Text = "恢復預設";
            btnReset.Location = new Point(281, 504);
            btnReset.Size = new Size(86, 34);
            btnReset.Click += new EventHandler(BtnReset_Click);
            this.Controls.Add(btnReset);

            btnClose = new Button();
            btnClose.Text = "關閉";
            btnClose.Location = new Point(375, 504);
            btnClose.Size = new Size(83, 34);
            btnClose.Click += new EventHandler(BtnClose_Click);
            this.Controls.Add(btnClose);
        }

        private void LoadCurrentSettings()
        {
            string punct = "auto";
            string sel = "12345";
            string layout = "uiojkl";
            string rad = "off";
            string mem = "on";

            if (File.Exists(luaPath))
            {
                try
                {
                    string text = File.ReadAllText(luaPath, new UTF8Encoding(false));
                    punct = ExtractSetting(text, "CFG_PUNCT_MODE", punct);
                    sel = ExtractSetting(text, "CFG_SEL_KEYS", sel);
                    layout = ExtractSetting(text, "CFG_STROKE_LAYOUT", layout);
                    rad = ExtractSetting(text, "CFG_RADICAL_MODE", rad);
                    mem = ExtractSetting(text, "CFG_MEMORY_MODE", mem);
                }
                catch (Exception ex)
                {
                    lblStatus.Text = "讀取設定失敗：" + ex.Message;
                }
            }
            else
            {
                lblStatus.ForeColor = Color.DarkRed;
                lblStatus.Text = "未找到 %APPDATA%\\Rime\\rime.lua，請先執行 install.bat。";
            }

            rbRadOn.Checked = (rad == "on");
            rbRadOff.Checked = !rbRadOn.Checked;

            rbPunctFull.Checked = (punct == "always_full");
            rbPunctHalf.Checked = (punct == "always_half");
            rbPunctAuto.Checked = (!rbPunctFull.Checked && !rbPunctHalf.Checked);

            rbMemOff.Checked = (mem == "off");
            rbMemOn.Checked = !rbMemOff.Checked;

            rbSel09876.Checked = (sel == "09876");
            rbSel12345.Checked = !rbSel09876.Checked;

            rbLayoutNumpad.Checked = (layout == "numpad");
            rbLayoutUio.Checked = !rbLayoutNumpad.Checked;
        }

        private string ExtractSetting(string text, string key, string fallback)
        {
            Match m = Regex.Match(text, @"local\s+" + key + @"\s*=\s*""([^""]+)""");
            if (m.Success)
            {
                return m.Groups[1].Value;
            }
            return fallback;
        }

        private void BtnMemFolder_Click(object sender, EventArgs e)
        {
            try
            {
                if (!Directory.Exists(memDir))
                {
                    Directory.CreateDirectory(memDir);
                }
                Process.Start("explorer.exe", memDir);
            }
            catch (Exception ex)
            {
                MessageBox.Show("無法開啟資料夾：\n" + ex.Message, "港筆 KongStroke 設定", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            rbRadOff.Checked = true;
            rbPunctAuto.Checked = true;
            rbMemOn.Checked = true;
            rbSel12345.Checked = true;
            rbLayoutUio.Checked = true;
            lblStatus.ForeColor = Color.FromArgb(0, 102, 204);
            lblStatus.Text = "已切換為預設選項，請按「儲存並重新部署」套用。";
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!File.Exists(luaPath))
            {
                MessageBox.Show("找不到 " + luaPath + "\n請先執行 install.bat 安裝港筆檔案。", "港筆 KongStroke 設定", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string punct = rbPunctFull.Checked ? "always_full" : (rbPunctHalf.Checked ? "always_half" : "auto");
            string sel = rbSel09876.Checked ? "09876" : "12345";
            string layout = rbLayoutNumpad.Checked ? "numpad" : "uiojkl";
            string rad = rbRadOn.Checked ? "on" : "off";
            string mem = rbMemOff.Checked ? "off" : "on";

            try
            {
                if (!Directory.Exists(memDir))
                {
                    Directory.CreateDirectory(memDir);
                }

                UTF8Encoding utf8NoBom = new UTF8Encoding(false);
                string text = File.ReadAllText(luaPath, utf8NoBom);

                string newBlock =
                    "-- === KONGSTROKE_SETTINGS_START ===\n" +
                    "local CFG_PUNCT_MODE = \"" + punct + "\"\n" +
                    "local CFG_SEL_KEYS = \"" + sel + "\"\n" +
                    "local CFG_STROKE_LAYOUT = \"" + layout + "\"\n" +
                    "local CFG_RADICAL_MODE = \"" + rad + "\"\n" +
                    "local CFG_MEMORY_MODE = \"" + mem + "\"\n" +
                    "-- === KONGSTROKE_SETTINGS_END ===";

                Regex blockRegex = new Regex(@"-- === KONGSTROKE_SETTINGS_START ===[\s\S]*?-- === KONGSTROKE_SETTINGS_END ===");
                if (blockRegex.IsMatch(text))
                {
                    text = blockRegex.Replace(text, newBlock, 1);
                }
                else
                {
                    text = newBlock + "\n\n" + text;
                }
                File.WriteAllText(luaPath, text, utf8NoBom);

                if (File.Exists(schemaPath))
                {
                    string schemaText = File.ReadAllText(schemaPath, utf8NoBom);
                    string resetVal = (rad == "on") ? "1" : "0";
                    schemaText = Regex.Replace(
                        schemaText,
                        @"(- name: radical_mode\s+reset:\s*)[01]",
                        "${1}" + resetVal
                    );
                    File.WriteAllText(schemaPath, schemaText, utf8NoBom);
                }

                string deployer = FindWeaselDeployer();
                if (!string.IsNullOrEmpty(deployer))
                {
                    lblStatus.ForeColor = Color.FromArgb(0, 102, 204);
                    lblStatus.Text = "正在重新部署小狼毫...";
                    Application.DoEvents();

                    ProcessStartInfo psi = new ProcessStartInfo();
                    psi.FileName = deployer;
                    psi.Arguments = "/deploy";
                    psi.UseShellExecute = false;
                    Process proc = Process.Start(psi);
                    if (proc != null)
                    {
                        proc.WaitForExit(15000);
                    }
                    lblStatus.ForeColor = Color.DarkGreen;
                    lblStatus.Text = "已儲存設定並完成重新部署！";
                }
                else
                {
                    lblStatus.ForeColor = Color.DarkGreen;
                    lblStatus.Text = "已儲存設定，請在小狼毫圖示按「重新部署」生效。";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("儲存設定時發生錯誤：\n" + ex.Message, "港筆 KongStroke 設定", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string FindWeaselDeployer()
        {
            string[] regPaths = new string[] {
                @"SOFTWARE\WOW6432Node\Rime\Weasel",
                @"SOFTWARE\Rime\Weasel"
            };
            for (int i = 0; i < regPaths.Length; i++)
            {
                try
                {
                    using (RegistryKey rk = Registry.LocalMachine.OpenSubKey(regPaths[i]))
                    {
                        if (rk != null)
                        {
                            object val = rk.GetValue("WeaselRoot");
                            if (val != null)
                            {
                                string p = Path.Combine(val.ToString(), "WeaselDeployer.exe");
                                if (File.Exists(p)) return p;
                            }
                        }
                    }
                }
                catch { }
            }

            string[] progDirs = new string[] {
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86),
                Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)
            };
            for (int i = 0; i < progDirs.Length; i++)
            {
                if (string.IsNullOrEmpty(progDirs[i])) continue;
                string rimeRoot = Path.Combine(progDirs[i], "Rime");
                if (Directory.Exists(rimeRoot))
                {
                    string[] dirs = Directory.GetDirectories(rimeRoot, "weasel-*");
                    for (int j = 0; j < dirs.Length; j++)
                    {
                        string p = Path.Combine(dirs[j], "WeaselDeployer.exe");
                        if (File.Exists(p)) return p;
                    }
                }
            }
            return null;
        }

        [STAThread]
        public static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SettingsForm());
        }
    }
}
