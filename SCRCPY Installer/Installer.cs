using System;
using System.IO;
using System.Net;
using System.IO.Compression;
using System.Text.RegularExpressions;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

public class InstallerForm : Form
{
    private const string EmbeddedGuiName = "ScrcpyGui.exe";

    private Panel headerPanel;
    private Label titleLabel;
    private Label subtitleLabel;
    private Panel contentPanel;
    private Panel footerPanel;

    private Button backButton;
    private Button nextButton;
    private Button cancelButton;

    // Pages
    private Panel pageOptions;
    private Panel pageInstall;
    private Panel pageFinish;

    // Contrôles Page 0 (Choix)
    private RadioButton rbModeInstall;
    private RadioButton rbModeUninstall;
    private RadioButton rbAppData;
    private RadioButton rbProgramFiles;
    private CheckBox chkGui;
    private CheckBox chkShortcuts;
    private Label lblGuiStatus;

    // Contrôles Page 1 (Progression)
    private Label lblStep;
    private ProgressBar progressBar;
    private TextBox txtLog;

    // Contrôles Page 2 (Fin)
    private Label lblFinishPath;
    private CheckBox chkLaunch;

    private int currentPage = 0;
    private string selectedInstallDir;
    private bool installSucceeded = false;
    private bool hasEmbeddedGui = false;
    private bool isUninstallMode = false;
    private bool isGlobalInstall = false;

    public InstallerForm()
    {
        hasEmbeddedGui = HasEmbeddedResource(EmbeddedGuiName);

        this.Text = "Installation et désinstallation de SCRCPY";
        this.Size = new Size(720, 540);
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Font = new Font("Segoe UI", 9.5f);
        this.BackColor = SystemColors.Control;

        BuildHeader();
        BuildFooter();
        BuildContent();

        ShowPage(0);
    }

    private void BuildHeader()
    {
        headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 78,
            BackColor = Color.White
        };

        titleLabel = new Label
        {
            Location = new Point(24, 14),
            AutoSize = true,
            Font = new Font("Segoe UI", 14f, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 25, 25),
            Text = "Assistant SCRCPY"
        };

        subtitleLabel = new Label
        {
            Location = new Point(26, 46),
            AutoSize = true,
            ForeColor = Color.FromArgb(90, 90, 90),
            Text = "Choisissez l'action, l'emplacement et les options."
        };

        Panel border = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 1,
            BackColor = Color.FromArgb(220, 220, 220)
        };

        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(subtitleLabel);
        headerPanel.Controls.Add(border);
        this.Controls.Add(headerPanel);
    }

    private void BuildFooter()
    {
        footerPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 60,
            BackColor = SystemColors.Control
        };

        Panel border = new Panel
        {
            Dock = DockStyle.Top,
            Height = 1,
            BackColor = Color.FromArgb(215, 215, 215)
        };

        cancelButton = new Button
        {
            Text = "Annuler",
            Size = new Size(100, 32),
            Location = new Point(592, 14)
        };
        cancelButton.Click += (s, e) => this.Close();

        nextButton = new Button
        {
            Text = "Installer",
            Size = new Size(116, 32),
            Location = new Point(468, 14)
        };
        nextButton.Click += NextButton_Click;

        backButton = new Button
        {
            Text = "Précédent",
            Size = new Size(100, 32),
            Location = new Point(360, 14),
            Enabled = false,
            Visible = false
        };
        backButton.Click += (s, e) => ShowPage(currentPage - 1);

        footerPanel.Controls.Add(border);
        footerPanel.Controls.Add(backButton);
        footerPanel.Controls.Add(nextButton);
        footerPanel.Controls.Add(cancelButton);
        this.Controls.Add(footerPanel);
    }

    private void BuildContent()
    {
        contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(24, 18, 24, 14)
        };
        this.Controls.Add(contentPanel);
        contentPanel.BringToFront();

        // --- PAGE 0 : Action, Emplacement & Options ---
        pageOptions = new Panel { Dock = DockStyle.Fill };

        GroupBox grpAction = new GroupBox
        {
            Text = "Action",
            Location = new Point(0, 0),
            Size = new Size(656, 68)
        };

        rbModeInstall = new RadioButton
        {
            Text = "Installer ou mettre à jour SCRCPY",
            Location = new Point(16, 28),
            Size = new Size(260, 24),
            Checked = true
        };
        rbModeInstall.CheckedChanged += ModeChanged;

        rbModeUninstall = new RadioButton
        {
            Text = "Désinstaller SCRCPY",
            Location = new Point(290, 28),
            Size = new Size(230, 24)
        };
        rbModeUninstall.CheckedChanged += ModeChanged;

        grpAction.Controls.Add(rbModeInstall);
        grpAction.Controls.Add(rbModeUninstall);

        string appDataPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SCRCPY");
        string progFilesPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "SCRCPY");

        GroupBox grpLocation = new GroupBox
        {
            Text = "Dossier cible nommé SCRCPY",
            Location = new Point(0, 80),
            Size = new Size(656, 114)
        };

        rbAppData = new RadioButton
        {
            Text = "Installation locale (Seulement cet utilisateur)\n" + appDataPath,
            Location = new Point(16, 26),
            Size = new Size(624, 36),
            Checked = true
        };

        rbProgramFiles = new RadioButton
        {
            Text = "Installation globale (Tous les utilisateurs)\n" + progFilesPath,
            Location = new Point(16, 66),
            Size = new Size(624, 36)
        };

        grpLocation.Controls.Add(rbAppData);
        grpLocation.Controls.Add(rbProgramFiles);

        GroupBox grpOptions = new GroupBox
        {
            Text = "Options d'installation",
            Location = new Point(0, 206),
            Size = new Size(656, 128)
        };

        chkGui = new CheckBox
        {
            Text = "Installer ScrcpyGui.exe intégré à la racine de SCRCPY",
            Location = new Point(16, 26),
            Size = new Size(620, 24),
            Checked = hasEmbeddedGui,
            Enabled = hasEmbeddedGui
        };

        lblGuiStatus = new Label
        {
            Location = new Point(36, 52),
            Size = new Size(600, 22),
            Font = new Font("Segoe UI", 8.5f),
            ForeColor = hasEmbeddedGui ? Color.FromArgb(40, 120, 40) : Color.FromArgb(160, 60, 40),
            Text = hasEmbeddedGui
                ? "ScrcpyGui.exe est intégré dans cet installateur."
                : "ScrcpyGui.exe n'a pas été intégré lors de la compilation."
        };

        chkShortcuts = new CheckBox
        {
            Text = "Créer les raccourcis dans le menu Démarrer dossier SCRCPY",
            Location = new Point(16, 84),
            Size = new Size(620, 24),
            Checked = true
        };

        grpOptions.Controls.Add(chkGui);
        grpOptions.Controls.Add(lblGuiStatus);
        grpOptions.Controls.Add(chkShortcuts);

        pageOptions.Controls.Add(grpAction);
        pageOptions.Controls.Add(grpLocation);
        pageOptions.Controls.Add(grpOptions);

        // --- PAGE 1 : Progression ---
        pageInstall = new Panel { Dock = DockStyle.Fill, Visible = false };

        lblStep = new Label
        {
            Location = new Point(0, 6),
            Size = new Size(656, 24),
            Text = "Préparation..."
        };

        progressBar = new ProgressBar
        {
            Location = new Point(0, 36),
            Size = new Size(656, 26),
            Style = ProgressBarStyle.Continuous
        };

        txtLog = new TextBox
        {
            Location = new Point(0, 74),
            Size = new Size(656, 280),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = Color.White,
            Font = new Font("Consolas", 8.5f)
        };

        pageInstall.Controls.Add(lblStep);
        pageInstall.Controls.Add(progressBar);
        pageInstall.Controls.Add(txtLog);

        // --- PAGE 2 : Terminé ---
        pageFinish = new Panel { Dock = DockStyle.Fill, Visible = false };

        Label lblDone = new Label
        {
            Location = new Point(0, 14),
            Size = new Size(656, 30),
            Font = new Font("Segoe UI", 12f, FontStyle.Bold),
            Text = "Opération terminée."
        };

        lblFinishPath = new Label
        {
            Location = new Point(0, 54),
            Size = new Size(656, 70),
            Text = ""
        };

        chkLaunch = new CheckBox
        {
            Location = new Point(0, 138),
            Size = new Size(620, 26),
            Checked = true,
            Visible = false,
            Text = "Lancer ScrcpyGui.exe maintenant"
        };

        pageFinish.Controls.Add(lblDone);
        pageFinish.Controls.Add(lblFinishPath);
        pageFinish.Controls.Add(chkLaunch);

        contentPanel.Controls.Add(pageOptions);
        contentPanel.Controls.Add(pageInstall);
        contentPanel.Controls.Add(pageFinish);
    }

    private void ModeChanged(object sender, EventArgs e)
    {
        bool uninstall = rbModeUninstall.Checked;
        chkGui.Enabled = !uninstall && hasEmbeddedGui;
        chkShortcuts.Enabled = !uninstall;
        nextButton.Text = uninstall ? "Désinstaller" : "Installer";
    }

    private void ShowPage(int page)
    {
        currentPage = page;
        pageOptions.Visible = (page == 0);
        pageInstall.Visible = (page == 1);
        pageFinish.Visible = (page == 2);

        if (page == 0)
        {
            titleLabel.Text = "Assistant SCRCPY";
            subtitleLabel.Text = "Choisissez l'action, l'emplacement et les options.";
            backButton.Visible = false;
            nextButton.Text = rbModeUninstall.Checked ? "Désinstaller" : "Installer";
            nextButton.Enabled = true;
            cancelButton.Enabled = true;
        }
        else if (page == 1)
        {
            titleLabel.Text = isUninstallMode ? "Désinstallation en cours" : "Installation en cours";
            subtitleLabel.Text = isUninstallMode ? "Arrêt de ScrcpyGui et d'adb et suppression des fichiers SCRCPY..." : "Nettoyage des anciennes versions, téléchargement et extraction...";
            backButton.Visible = false;
            nextButton.Enabled = false;
            cancelButton.Enabled = false;
        }
        else if (page == 2)
        {
            titleLabel.Text = installSucceeded ? "Opération terminée" : "Échec de l'opération";
            subtitleLabel.Text = installSucceeded ? "Tout s'est déroulé correctement." : "Consultez les détails ci-dessous.";
            backButton.Visible = false;
            nextButton.Text = "Terminer";
            nextButton.Enabled = true;
            cancelButton.Enabled = false;
        }
    }

    private static bool IsRunningAsAdministrator()
    {
        using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
        {
            WindowsPrincipal principal = new WindowsPrincipal(identity);
            return principal.IsInRole(WindowsBuiltInRole.Administrator);
        }
    }

    private bool TryElevateAndRestart()
    {
        if (IsRunningAsAdministrator())
            return true;

        try
        {
            string exePath = Application.ExecutablePath;
            ProcessStartInfo psi = new ProcessStartInfo(exePath)
            {
                UseShellExecute = true,
                Verb = "runas"
            };
            Process.Start(psi);
            Application.Exit();
            return false;
        }
        catch
        {
            MessageBox.Show(
                "Les droits administrateur sont requis pour une installation globale (Tous les utilisateurs).",
                "Droits administrateur requis",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning
            );
            return false;
        }
    }

    private string GetStartMenuFolder(bool globalInstall)
    {
        string baseStartMenu = globalInstall
            ? Environment.GetFolderPath(Environment.SpecialFolder.CommonStartMenu)
            : Environment.GetFolderPath(Environment.SpecialFolder.StartMenu);
        return Path.Combine(baseStartMenu, "Programs", "SCRCPY");
    }

    private async void NextButton_Click(object sender, EventArgs e)
    {
        if (currentPage == 0)
        {
            isGlobalInstall = rbProgramFiles.Checked;
            if (isGlobalInstall && !TryElevateAndRestart())
                return;

            string baseDir = isGlobalInstall
                ? Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles)
                : Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            selectedInstallDir = Path.Combine(baseDir, "SCRCPY");
            isUninstallMode = rbModeUninstall.Checked;

            ShowPage(1);
            if (isUninstallMode)
                await RunUninstallAsync(selectedInstallDir, isGlobalInstall);
            else
                await RunInstallAsync(selectedInstallDir, isGlobalInstall, chkGui.Checked, chkShortcuts.Checked);
        }
        else if (currentPage == 2)
        {
            if (!isUninstallMode && installSucceeded && chkLaunch.Visible && chkLaunch.Checked)
            {
                string guiExe = Path.Combine(selectedInstallDir, "ScrcpyGui.exe");
                if (File.Exists(guiExe))
                {
                    try
                    {
                        Process.Start(new ProcessStartInfo(guiExe)
                        {
                            WorkingDirectory = selectedInstallDir,
                            UseShellExecute = true
                        });
                    }
                    catch { }
                }
            }
            this.Close();
        }
    }

    private void RemoveExistingScrcpyInstallations(string extraTargetDir, bool globalInstall, bool removeStartMenu)
    {
        int killedGui = KillProcessesByName("ScrcpyGui");
        AppendLog(killedGui > 0
            ? killedGui + " processus ScrcpyGui.exe arrêté."
            : "Aucun processus ScrcpyGui.exe en cours d'exécution.");

        int killedAdb = KillAdbProcesses();
        AppendLog(killedAdb > 0
            ? killedAdb + " processus adb.exe arrêté."
            : "Aucun processus adb.exe en cours d'exécution.");

        Thread.Sleep(400);

        if (removeStartMenu)
        {
            string[] startMenuFolders = new string[]
            {
                GetStartMenuFolder(false), // AppData (utilisateur actuel)
                GetStartMenuFolder(true)   // ProgramData (tous les utilisateurs)
            };

            foreach (string startMenuFolder in startMenuFolders)
            {
                try
                {
                    if (Directory.Exists(startMenuFolder))
                    {
                        Directory.Delete(startMenuFolder, true);
                        AppendLog("Dossier raccourcis supprimé : " + startMenuFolder);
                    }
                }
                catch (UnauthorizedAccessException)
                {
                    AppendLog("Accès refusé pour supprimer : " + startMenuFolder + " (relancez en administrateur si nécessaire).");
                }
            }
        }

        string[] candidateDirs = globalInstall
            ? new string[]
              {
                  Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "SCRCPY"),
                  extraTargetDir
              }
            : new string[]
              {
                  Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SCRCPY"),
                  extraTargetDir
              };

        foreach (string dir in candidateDirs)
        {
            if (!string.IsNullOrWhiteSpace(dir) && Directory.Exists(dir))
            {
                Directory.Delete(dir, true);
                AppendLog("Ancienne version supprimée : " + dir);
            }
        }
    }

    private async Task RunUninstallAsync(string installDir, bool globalInstall)
    {
        try
        {
            SetStatus("Arrêt de ScrcpyGui et d'adb et suppression des versions installées...", 25);
            await Task.Run(() => RemoveExistingScrcpyInstallations(installDir, globalInstall, true));

            SetStatus("Désinstallation terminée !", 100);
            installSucceeded = true;
            lblFinishPath.Text = "Les versions installées de SCRCPY ont été supprimées.";
            chkLaunch.Visible = false;
            ShowPage(2);
        }
        catch (UnauthorizedAccessException)
        {
            installSucceeded = false;
            lblFinishPath.Text = "Accès refusé lors de la suppression.\nRelancez l'installateur en tant qu'administrateur.";
            chkLaunch.Visible = false;
            ShowPage(2);
        }
        catch (Exception ex)
        {
            installSucceeded = false;
            lblFinishPath.Text = "Erreur lors de la désinstallation :\n" + ex.Message;
            chkLaunch.Visible = false;
            ShowPage(2);
        }
    }

    static int KillProcessesByName(string processName)
    {
        int count = 0;
        Process[] procs = Process.GetProcessesByName(processName);
        foreach (Process p in procs)
        {
            try
            {
                if (!p.HasExited)
                {
                    p.Kill();
                    p.WaitForExit(3000);
                    count++;
                }
            }
            catch { }
            finally
            {
                p.Dispose();
            }
        }
        return count;
    }

    static int KillAdbProcesses()
    {
        return KillProcessesByName("adb");
    }

    private async Task RunInstallAsync(string installDir, bool globalInstall, bool installGui, bool createShortcuts)
    {
        try
        {
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;

            SetStatus("Suppression des anciennes versions de SCRCPY et arrêt de ScrcpyGui / adb...", 5);
            await Task.Run(() => RemoveExistingScrcpyInstallations(installDir, globalInstall, true));

            SetStatus("Création du dossier " + installDir + "...", 10);
            Directory.CreateDirectory(installDir);

            SetStatus("Recherche de la dernière version sur GitHub...", 15);
            string downloadUrl = await Task.Run(() => GetLatestScrcpyZipUrl());
            if (string.IsNullOrEmpty(downloadUrl))
                throw new Exception("Impossible de trouver l'archive Windows 64-bit sur GitHub.");

            AppendLog("URL : " + downloadUrl);

            string tempZip = Path.Combine(Path.GetTempPath(), "scrcpy_latest.zip");
            string tempExtract = Path.Combine(Path.GetTempPath(), "scrcpy_extract_" + Guid.NewGuid().ToString("N"));

            SetStatus("Téléchargement de scrcpy...", 22);
            using (WebClient wc = new WebClient())
            {
                wc.Headers.Add("User-Agent", "ScrcpyInstaller");
                wc.DownloadProgressChanged += (s, ev) =>
                {
                    int pct = 22 + (int)(ev.ProgressPercentage * 0.48);
                    SetStatus("Téléchargement de scrcpy... " + ev.ProgressPercentage + "%", pct);
                };
                await wc.DownloadFileTaskAsync(new Uri(downloadUrl), tempZip);
            }

            SetStatus("Extraction des fichiers à la racine de SCRCPY...", 75);
            await Task.Run(() =>
            {
                ZipFile.ExtractToDirectory(tempZip, tempExtract);
                string[] subDirs = Directory.GetDirectories(tempExtract);
                string sourceRoot = subDirs.Length == 1 ? subDirs[0] : tempExtract;
                CopyDirectory(sourceRoot, installDir);

                try { File.Delete(tempZip); } catch { }
                try { Directory.Delete(tempExtract, true); } catch { }
            });
            AppendLog("scrcpy extrait dans : " + installDir);

            string guiDest = Path.Combine(installDir, "ScrcpyGui.exe");
            bool guiInstalled = false;
            if (installGui && hasEmbeddedGui)
            {
                SetStatus("Extraction de ScrcpyGui.exe...", 86);
                await Task.Run(() => ExtractEmbeddedResource(EmbeddedGuiName, guiDest));
                guiInstalled = File.Exists(guiDest);
                AppendLog("ScrcpyGui.exe extrait à la racine de SCRCPY.");
            }

            if (createShortcuts)
            {
                SetStatus("Création des raccourcis dans le menu Démarrer...", 93);
                await Task.Run(() =>
                {
                    string startMenuFolder = GetStartMenuFolder(globalInstall);
                    Directory.CreateDirectory(startMenuFolder);

                    string scrcpyExe = Path.Combine(installDir, "scrcpy.exe");
                    if (File.Exists(scrcpyExe))
                        CreateShortcut(Path.Combine(startMenuFolder, "SCRCPY.lnk"), scrcpyExe, installDir, "Lancer scrcpy");

                    if (guiInstalled)
                        CreateShortcut(Path.Combine(startMenuFolder, "Scrcpy GUI.lnk"), guiDest, installDir, "Interface graphique pour scrcpy");
                });
                AppendLog("Raccourcis créés dans " + GetStartMenuFolder(globalInstall) + ".");
            }

            SetStatus("Terminé !", 100);
            installSucceeded = true;
            lblFinishPath.Text = "Les fichiers ont été installés à la racine du dossier :\n" + installDir;

            if (guiInstalled)
            {
                chkLaunch.Text = "Lancer ScrcpyGui.exe maintenant";
                chkLaunch.Visible = true;
                chkLaunch.Checked = true;
            }
            else
            {
                chkLaunch.Visible = false;
                chkLaunch.Checked = false;
            }

            ShowPage(2);
        }
        catch (UnauthorizedAccessException)
        {
            installSucceeded = false;
            lblFinishPath.Text = "Accès refusé pour :\n" + installDir + "\nRelancez l'installateur en tant qu'administrateur.";
            chkLaunch.Visible = false;
            ShowPage(2);
        }
        catch (Exception ex)
        {
            installSucceeded = false;
            lblFinishPath.Text = "Une erreur s'est produite :\n" + ex.Message;
            chkLaunch.Visible = false;
            ShowPage(2);
        }
    }

    private void SetStatus(string text, int progress)
    {
        if (this.InvokeRequired)
        {
            this.BeginInvoke(new Action(() => SetStatus(text, progress)));
            return;
        }
        lblStep.Text = text;
        if (progress >= 0 && progress <= 100)
            progressBar.Value = progress;
    }

    private void AppendLog(string message)
    {
        if (this.InvokeRequired)
        {
            this.BeginInvoke(new Action(() => AppendLog(message)));
            return;
        }
        txtLog.AppendText(message + Environment.NewLine);
    }

    static bool HasEmbeddedResource(string resourceName)
    {
        Assembly asm = Assembly.GetExecutingAssembly();
        foreach (string name in asm.GetManifestResourceNames())
        {
            if (name.Equals(resourceName, StringComparison.OrdinalIgnoreCase))
                return true;
        }
        return false;
    }

    static void ExtractEmbeddedResource(string resourceName, string outputPath)
    {
        Assembly asm = Assembly.GetExecutingAssembly();
        using (Stream stream = asm.GetManifestResourceStream(resourceName))
        {
            if (stream == null)
                throw new Exception("Ressource embarquée introuvable : " + resourceName);
            using (FileStream fs = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                stream.CopyTo(fs);
            }
        }
    }

    static string GetLatestScrcpyZipUrl()
    {
        string apiUrl = "https://api.github.com/repos/Genymobile/scrcpy/releases/latest";
        using (WebClient wc = new WebClient())
        {
            wc.Headers.Add("User-Agent", "ScrcpyInstaller");
            string json = wc.DownloadString(apiUrl);
            Match m = Regex.Match(json, @"""browser_download_url""\s*:\s*""(https://github\.com/Genymobile/scrcpy/releases/download/[^""]*scrcpy-win64-[^""]*\.zip)""");
            if (m.Success)
                return m.Groups[1].Value;
        }
        return null;
    }

    static void CopyDirectory(string sourceDir, string targetDir)
    {
        Directory.CreateDirectory(targetDir);
        foreach (string file in Directory.GetFiles(sourceDir))
        {
            string dest = Path.Combine(targetDir, Path.GetFileName(file));
            File.Copy(file, dest, true);
        }
        foreach (string subDir in Directory.GetDirectories(sourceDir))
        {
            string dest = Path.Combine(targetDir, Path.GetFileName(subDir));
            CopyDirectory(subDir, dest);
        }
    }

    static void CreateShortcut(string shortcutPath, string targetPath, string workingDir, string description)
    {
        string psScript = string.Format(
            "$ws = New-Object -ComObject WScript.Shell; " +
            "$s = $ws.CreateShortcut('{0}'); " +
            "$s.TargetPath = '{1}'; " +
            "$s.WorkingDirectory = '{2}'; " +
            "$s.Description = '{3}'; " +
            "$s.Save();",
            shortcutPath.Replace("'", "''"),
            targetPath.Replace("'", "''"),
            workingDir.Replace("'", "''"),
            description.Replace("'", "''")
        );

        ProcessStartInfo psi = new ProcessStartInfo("powershell.exe", "-NoProfile -ExecutionPolicy Bypass -Command \"" + psScript + "\"");
        psi.CreateNoWindow = true;
        psi.UseShellExecute = false;
        using (Process p = Process.Start(psi))
        {
            p.WaitForExit();
        }
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new InstallerForm());
    }
}