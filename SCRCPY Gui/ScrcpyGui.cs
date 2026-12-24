using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

class App : Form
{
    TableLayoutPanel t = new TableLayoutPanel { AutoSize = true, ColumnCount = 3, Padding = new Padding(12) };
    TextBox chemin = new TextBox { Width = 220 }, fichier = new TextBox { Width = 220 };
    ComboBox appareil = new ComboBox { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
    Dictionary<string, ComboBox> choix = new Dictionary<string, ComboBox>();
    Dictionary<string, CheckBox> cases = new Dictionary<string, CheckBox>();
    ComboBox mode = new ComboBox { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
    ComboBox sens = new ComboBox { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList, Enabled = false };
    ComboBox preset = new ComboBox { Width = 220 };
    string dossier = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ScrcpyGui");
    Label etat = new Label { AutoSize = true };
    int r = 0;

    App()
    {
        Text = "Lanceur scrcpy";
        try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch (Exception) { }
        Font = new Font("Segoe UI", 9);
        AutoScaleMode = AutoScaleMode.Font;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        BackColor = Fond; ForeColor = Color.White;
        Font = new Font("Segoe UI", 9.5f);
        var racine = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown, WrapContents = false, Padding = new Padding(14) };
        Controls.Add(racine);

        var entete = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 0, 0, 10) };
        var logo = new PictureBox { Size = new Size(48, 48), SizeMode = PictureBoxSizeMode.Zoom };
        var png = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream("logo.png");
        if (png != null) logo.Image = Image.FromStream(png);
        var titres = new FlowLayoutPanel { AutoSize = true, FlowDirection = FlowDirection.TopDown };
        titres.Controls.Add(new Label { Text = "scrcpy GUI", AutoSize = true, Font = new Font("Segoe UI", 16, FontStyle.Bold) });
        titres.Controls.Add(telephone);
        entete.Controls.Add(logo);
        entete.Controls.Add(titres);
        racine.Controls.Add(entete);

        string local = Path.Combine(Application.StartupPath, "scrcpy.exe");
        chemin.Text = File.Exists(local) ? local : "scrcpy.exe";
        string memo = Path.Combine(dossier, "chemin.cfg");
        if (!File.Exists(local) && File.Exists(memo)) chemin.Text = File.ReadAllText(memo).Trim();
        racine.Controls.Add(Page());
        Ligne("scrcpy", chemin, Bouton("Parcourir", delegate {
            var d = new OpenFileDialog { Filter = "scrcpy.exe|scrcpy.exe" };
            if (d.ShowDialog() == DialogResult.OK) {
                chemin.Text = d.FileName;
                Directory.CreateDirectory(dossier);
                File.WriteAllText(Path.Combine(dossier, "chemin.cfg"), d.FileName);
                Actualiser();
            }
        }));
        Ligne("Appareil", appareil, Bouton("Actualiser", delegate { Actualiser(); }));
        var boutons = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
        boutons.Controls.Add(Bouton("Enregistrer", delegate { Enregistrer(); }));
        boutons.Controls.Add(Bouton("Supprimer", delegate { Supprimer(); }));
        Ligne("Préréglage", preset, boutons);

        var barre = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 12, 0, 0) };
        var zone = new Panel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, MinimumSize = new Size(440, 0), BackColor = Carte };
        racine.Controls.Add(barre);
        racine.Controls.Add(zone);

        Onglet(barre, zone, "Affichage");
        Choix("Débit vidéo", "--video-bit-rate", "2M", "4M", "8M", "16M");
        Choix("FPS max", "--max-fps", "30", "60", "90", "120");
        Choix("Codec vidéo", "--video-codec", "h264", "h265", "av1");
        Case("Plein écran", "--fullscreen");
        Case("Toujours au premier plan", "--always-on-top");
        Case("Sans son", "--no-audio");

        Onglet(barre, zone, "Nouvel écran");
        mode.Items.AddRange(new object[] { "Duplication", "Nouvel écran" });
        mode.SelectedIndex = 0;
        Ligne("Mode", mode, null);
        Choix("Résolution", "hauteur", "480", "720", "1080", "1440");
        Choix("Ratio", "--new-display", "16:9", "16:10", "5:3", "21:9", "4:3");
        sens.Items.AddRange(new object[] { "Paysage", "Portrait" });
        sens.SelectedIndex = 0;
        Ligne("Orientation", sens, null);
        Choix("DPI", "dpi", "120", "160", "240", "320", "480");
        choix["hauteur"].Enabled = choix["--new-display"].Enabled = choix["dpi"].Enabled = false;
        mode.SelectedIndexChanged += delegate {
            choix["hauteur"].Enabled = choix["--new-display"].Enabled = choix["dpi"].Enabled = sens.Enabled = mode.SelectedIndex == 1;
        };

        Onglet(barre, zone, "Contrôles");
        Choix("Manettes", "--gamepad", "uhid", "aoa");
        Case("Éteindre l'écran du téléphone", "--turn-screen-off");
        Case("Garder le téléphone éveillé (USB)", "--stay-awake");
        Case("Afficher les touches", "--show-touches");
        Case("Affichage seul (pas de contrôle)", "--no-control");

        Onglet(barre, zone, "Enregistrement");
        Ligne("Fichier vidéo", fichier, Bouton("Choisir", delegate {
            var d = new SaveFileDialog { Filter = "MP4|*.mp4|MKV|*.mkv" };
            if (d.ShowDialog() == DialogResult.OK) fichier.Text = d.FileName;
        }));

        Onglet(barre, zone, "Terminal");
        t.Controls.Add(listeLogs, 0, 0);
        t.SetColumnSpan(listeLogs, 3);
        t.Controls.Add(zoneLogs, 0, 1);
        t.SetColumnSpan(zoneLogs, 3);
        t.Controls.Add(saisie, 0, 2);
        t.SetColumnSpan(saisie, 3);
        saisie.KeyDown += Touche;
        var actions = new FlowLayoutPanel { AutoSize = true, WrapContents = false };
        actions.Controls.Add(Bouton("Arrêter la commande", delegate { ArreterShell(); }));
        actions.Controls.Add(Bouton("Effacer", delegate { if (logActif != null) ((TextBox)logActif.Tag).Clear(); }));
        actions.Controls.Add(Bouton("Fermer ce log", delegate { FermerLog(); }));
        t.Controls.Add(actions, 0, 3);
        t.SetColumnSpan(actions, 3);
        FormClosing += delegate { ArreterShell(); };

        var go = Bouton("▶  Lancer", delegate { Lancer(); });
        go.AutoSize = false;
        go.Size = new Size(440, 46);
        go.Margin = new Padding(0, 14, 0, 6);
        go.Font = new Font("Segoe UI", 13, FontStyle.Bold);
        racine.Controls.Add(go);
        etat.Text = "Prêt";
        racine.Controls.Add(etat);

        preset.SelectedIndexChanged += delegate { Charger(); };
        ListerPresets();
        Styler(this);
        go.BackColor = Vert; go.ForeColor = Fond;
        Montrer(0);
        terminal = NouveauLog("");
        boutonTerminal = logActif;
        boutonTerminal.Text = "Terminal";
        numero = 0;
        Ecrire(terminal, "Commandes adb sans écrire « adb » (ex. : devices, shell, logcat), puis Entrée.");
        appareil.SelectedIndexChanged += delegate { Statut(); };
        Actualiser();
    }

    static readonly Color Fond = Color.FromArgb(24, 28, 30), Carte = Color.FromArgb(34, 40, 42),
        Champ = Color.FromArgb(48, 56, 58), Vert = Color.FromArgb(48, 220, 128);
    Label telephone = new Label { AutoSize = true };
    List<Button> onglets = new List<Button>();
    List<Control> pages = new List<Control>();

    TableLayoutPanel Page()
    {
        r = 0;
        t = new TableLayoutPanel { AutoSize = true, ColumnCount = 3, Padding = new Padding(6), MinimumSize = new Size(440, 0) };
        t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
        return t;
    }

    void Onglet(Control barre, Control zone, string nom)
    {
        int n = pages.Count;
        var b = Bouton(nom, delegate { Montrer(n); });
        b.Margin = new Padding(0, 0, 2, 0);
        onglets.Add(b);
        barre.Controls.Add(b);
        var page = Page();
        pages.Add(page);
        zone.Controls.Add(page);
    }

    void Montrer(int n)
    {
        for (int i = 0; i < pages.Count; i++)
        {
            pages[i].Visible = i == n;
            onglets[i].BackColor = i == n ? Vert : Carte;
            onglets[i].ForeColor = i == n ? Fond : Color.White;
        }
        PerformLayout();
    }

    void Styler(Control parent)
    {
        foreach (Control c in parent.Controls)
        {
            if (c is TextBox) { c.BackColor = Champ; c.ForeColor = Color.White; ((TextBox)c).BorderStyle = BorderStyle.FixedSingle; }
            if (c is ComboBox) { c.BackColor = Champ; c.ForeColor = Color.White; ((ComboBox)c).FlatStyle = FlatStyle.Flat; }
            var b = c as Button;
            if (b != null) { b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = 0; b.BackColor = Champ; b.Cursor = MainSysteme; }
            Styler(c);
        }
    }

    // La main de Windows (celle du thème de l'utilisateur), pas celle de WinForms
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern IntPtr LoadCursor(IntPtr instance, int id);
    static readonly Cursor MainSysteme = ChargerMain();

    static Cursor ChargerMain()
    {
        try
        {
            IntPtr h = LoadCursor(IntPtr.Zero, 32649); // IDC_HAND
            if (h != IntPtr.Zero) return new Cursor(h);
        }
        catch (Exception) { }
        return Cursors.Hand;
    }

    void Statut()
    {
        bool ok = appareil.SelectedItem != null;
        telephone.Text = ok ? "● Connecté : " + appareil.SelectedItem : "● Aucun téléphone détecté";
        telephone.ForeColor = ok ? Vert : Color.Salmon;
    }

    // Barre de titre sombre (ignoré par les anciens Windows)
    [System.Runtime.InteropServices.DllImport("dwmapi.dll")]
    static extern int DwmSetWindowAttribute(IntPtr h, int attribut, ref int valeur, int taille);

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        int oui = 1;
        try { DwmSetWindowAttribute(Handle, 20, ref oui, 4); } catch (Exception) { }
    }

    Button Bouton(string texte, EventHandler clic)
    {
        var b = new Button { Text = texte, AutoSize = true };
        b.Click += clic;
        return b;
    }

    void Ligne(string texte, Control c, Control b)
    {
        t.Controls.Add(new Label { Text = texte, AutoSize = true, Anchor = AnchorStyles.Left }, 0, r);
        t.Controls.Add(c, 1, r);
        if (b != null) t.Controls.Add(b, 2, r);
        r++;
    }

    void Choix(string texte, string option, params string[] valeurs)
    {
        var c = new ComboBox { Width = 220 };
        c.Items.Add("");
        c.Items.AddRange(valeurs);
        choix[option] = c;
        Ligne(texte, c, null);
    }

    void Case(string texte, string option)
    {
        var c = new CheckBox { Text = texte, AutoSize = true };
        cases[option] = c;
        t.Controls.Add(c, 0, r++);
        t.SetColumnSpan(c, 3);
    }

    // Un fichier texte par préréglage, dans %APPDATA%\ScrcpyGui
    string FichierPreset()
    {
        string nom = preset.Text.Trim();
        foreach (char ch in Path.GetInvalidFileNameChars()) nom = nom.Replace(ch, '_');
        return nom == "" ? null : Path.Combine(dossier, nom + ".txt");
    }

    void ListerPresets()
    {
        preset.Items.Clear();
        if (Directory.Exists(dossier))
            foreach (var f in Directory.GetFiles(dossier, "*.txt"))
                preset.Items.Add(Path.GetFileNameWithoutExtension(f));
    }

    void Enregistrer()
    {
        string f = FichierPreset();
        if (f == null) { etat.Text = "Tape d'abord un nom de préréglage"; return; }
        var lignes = new List<string> { "mode=" + mode.SelectedIndex, "sens=" + sens.SelectedIndex };
        foreach (var c in choix) lignes.Add(c.Key + "=" + c.Value.Text);
        foreach (var c in cases) lignes.Add(c.Key + "=" + c.Value.Checked);
        try
        {
            Directory.CreateDirectory(dossier);
            File.WriteAllLines(f, lignes.ToArray());
            ListerPresets();
            preset.Text = Path.GetFileNameWithoutExtension(f);
            etat.Text = "Préréglage enregistré";
        }
        catch (Exception e) { MessageBox.Show(this, e.Message, "Enregistrement impossible"); }
    }

    void Charger()
    {
        string f = FichierPreset();
        if (f == null || !File.Exists(f)) return;
        foreach (var ligne in File.ReadAllLines(f))
        {
            var p = ligne.Split(new[] { '=' }, 2);
            if (p.Length != 2) continue;
            if (p[0] == "mode") mode.SelectedIndex = p[1] == "1" ? 1 : 0;
            else if (p[0] == "sens") sens.SelectedIndex = p[1] == "1" ? 1 : 0;
            else if (choix.ContainsKey(p[0])) choix[p[0]].Text = p[1];
            else if (cases.ContainsKey(p[0])) cases[p[0]].Checked = p[1] == "True";
        }
        etat.Text = "Préréglage chargé";
    }

    void Supprimer()
    {
        string f = FichierPreset();
        if (f == null || !File.Exists(f)) return;
        if (MessageBox.Show(this, "Supprimer « " + preset.Text + " » ?", "Préréglage",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        File.Delete(f);
        preset.Text = "";
        ListerPresets();
        etat.Text = "Préréglage supprimé";
    }

    // Cherche adb.exe : dossier de scrcpy, dossier de l'appli, PATH, SDK Android
    string TrouverAdb()
    {
        var dossiers = new List<string>();
        try
        {
            if (File.Exists(chemin.Text)) dossiers.Add(Path.GetDirectoryName(Path.GetFullPath(chemin.Text)));
            dossiers.Add(Application.StartupPath);
            dossiers.AddRange(Directory.GetDirectories(Application.StartupPath, "scrcpy*"));
        }
        catch (Exception) { }
        dossiers.AddRange((Environment.GetEnvironmentVariable("PATH") ?? "").Split(Path.PathSeparator));
        dossiers.Add(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Android\Sdk\platform-tools"));
        foreach (var d in dossiers)
        {
            try
            {
                string f = Path.Combine(d.Trim('"'), "adb.exe");
                if (File.Exists(f)) return f;
            }
            catch (ArgumentException) { /* entrée du PATH invalide */ }
        }
        return null;
    }

    void Actualiser()
    {
        appareil.Items.Clear();
        try
        {
            // adb.exe est fourni dans le dossier de scrcpy
            string adb = TrouverAdb();
            if (adb == null) throw new FileNotFoundException();
            var p = Process.Start(new ProcessStartInfo(adb, "devices") {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true });
            foreach (var l in p.StandardOutput.ReadToEnd().Split('\n'))
                if (l.Trim().EndsWith("\tdevice")) appareil.Items.Add(l.Split('\t')[0]);
        }
        catch (Exception) { /* adb introuvable : liste vide */ }
        if (appareil.Items.Count > 0) appareil.SelectedIndex = 0;
        Statut();
    }

    FlowLayoutPanel listeLogs = new FlowLayoutPanel { Size = new Size(428, 58), AutoScroll = true, WrapContents = false };
    Panel zoneLogs = new Panel { Size = new Size(428, 160) };
    TextBox saisie = new TextBox { Width = 420, Font = new Font("Consolas", 9.5f) }, terminal;
    Button boutonTerminal;
    Process shell;
    List<string> historique = new List<string>();
    int position = 0;
    int numero = 0;
    Button logActif;

    // Crée le sous-onglet d'une instance ; sa zone de texte est dans Tag
    TextBox NouveauLog(string titre)
    {
        var texte = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Both, WordWrap = false,
            Dock = DockStyle.Fill, BackColor = Champ, ForeColor = Color.White, BorderStyle = BorderStyle.None,
            Font = new Font("Consolas", 8.5f), Visible = false };
        var b = Bouton("#" + (++numero) + " " + titre, null);
        b.FlatStyle = FlatStyle.Flat;
        b.FlatAppearance.BorderSize = 0;
        b.Cursor = MainSysteme;
        b.Tag = texte;
        b.Click += delegate { MontrerLog(b); };
        listeLogs.Controls.Add(b);
        zoneLogs.Controls.Add(texte);
        MontrerLog(b);
        return texte;
    }

    void MontrerLog(Button choisi)
    {
        logActif = choisi;
        foreach (Button b in listeLogs.Controls)
        {
            ((TextBox)b.Tag).Visible = b == choisi;
            b.BackColor = b == choisi ? Vert : Champ;
            b.ForeColor = b == choisi ? Fond : Color.White;
        }
        listeLogs.ScrollControlIntoView(choisi);
    }

    // Retire le log affiché (l'instance de scrcpy, elle, reste ouverte)
    void FermerLog()
    {
        if (logActif == null || logActif == boutonTerminal) return;
        listeLogs.Controls.Remove(logActif);
        ((TextBox)logActif.Tag).Dispose();
        logActif.Dispose();
        logActif = null;
        int n = listeLogs.Controls.Count;
        if (n > 0) MontrerLog((Button)listeLogs.Controls[n - 1]);
    }

    // Utilisable depuis les threads qui lisent la sortie de scrcpy
    void Ecrire(TextBox log, string ligne)
    {
        try
        {
            if (InvokeRequired) BeginInvoke((MethodInvoker)delegate { Ecrire(log, ligne); });
            else if (!log.IsDisposed)
            {
                if (log.TextLength > 200000) log.Text = log.Text.Substring(100000);
                log.AppendText(ligne + Environment.NewLine);
            }
        }
        catch (InvalidOperationException) { /* fenêtre en cours de fermeture */ }
    }

    void Touche(object envoyeur, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            Executer(saisie.Text);
            saisie.Clear();
        }
        else if ((e.KeyCode == Keys.Up || e.KeyCode == Keys.Down) && historique.Count > 0)
        {
            e.SuppressKeyPress = true;
            position = Math.Max(0, Math.Min(historique.Count, position + (e.KeyCode == Keys.Up ? -1 : 1)));
            saisie.Text = position < historique.Count ? historique[position] : "";
            saisie.SelectionStart = saisie.TextLength;
        }
    }

    // Seul adb est lancé (sans cmd) : impossible d'exécuter un autre programme du PC
    void Executer(string commande)
    {
        commande = commande.Trim();
        if (commande == "") return;
        historique.Add(commande);
        position = historique.Count;
        MontrerLog(boutonTerminal);
        Ecrire(terminal, "> " + commande);
        try
        {
            // Si une commande tourne (ex. : shell), la ligne lui est envoyée
            if (shell != null && !shell.HasExited) { shell.StandardInput.WriteLine(commande); return; }

            if (commande == "adb") commande = "help";
            else if (commande.StartsWith("adb ")) commande = commande.Substring(4).Trim();
            bool cible = commande.StartsWith("-s ") || commande == "-d" || commande.StartsWith("-d ") || commande.StartsWith("-e ");
            if (!cible && appareil.SelectedItem != null) commande = "-s " + appareil.SelectedItem + " " + commande;

            string dir = Path.GetDirectoryName(Path.GetFullPath(chemin.Text));
            string adb = TrouverAdb();
            if (adb == null)
            {
                Ecrire(terminal, "adb.exe introuvable. Clique sur « Parcourir » et choisis scrcpy.exe dans le dossier où tu l'as décompressé.");
                return;
            }
            var info = new ProcessStartInfo(adb, commande) {
                UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true,
                RedirectStandardOutput = true, RedirectStandardError = true,
                StandardOutputEncoding = System.Text.Encoding.UTF8, StandardErrorEncoding = System.Text.Encoding.UTF8,
                WorkingDirectory = Directory.Exists(dir) ? dir : Application.StartupPath };
            shell = new Process { StartInfo = info };
            DataReceivedEventHandler noter = (s, e) => { if (e.Data != null) Ecrire(terminal, e.Data); };
            shell.OutputDataReceived += noter;
            shell.ErrorDataReceived += noter;
            shell.Start();
            shell.BeginOutputReadLine();
            shell.BeginErrorReadLine();
        }
        catch (Exception e) { shell = null; Ecrire(terminal, e.Message); }
    }

    // Arrête seulement la commande en cours, pas le serveur adb
    void ArreterShell()
    {
        try
        {
            if (shell == null || shell.HasExited) return;
            shell.Kill();
            shell = null;
            Ecrire(terminal, "[commande arrêtée]");
        }
        catch (Exception e) { Ecrire(terminal, e.Message); }
    }

    void Lancer()
    {
        var args = new List<string>();
        if (appareil.SelectedItem != null) args.Add("--serial=" + appareil.SelectedItem);
        bool sansControle = cases["--no-control"].Checked;
        int h;
        if (!int.TryParse(choix["hauteur"].Text.Trim().TrimEnd('p'), out h) || h <= 0) h = 0;
        bool nouvelEcran = mode.SelectedIndex == 1;
        string ratio = choix["--new-display"].Text.Trim();
        if (ratio == "") ratio = "16:9";
        foreach (var c in choix)
        {
            string v = c.Value.Text.Trim();
            if (c.Key == "hauteur" || c.Key == "dpi" || c.Key == "--new-display" || v == "") continue;
            if (c.Key == "--gamepad" && sansControle) continue;
            args.Add(c.Key + "=" + v);
        }
        if (nouvelEcran)
        {
            // Écran virtuel : largeur calculée à partir de la hauteur et du ratio
            var m = System.Text.RegularExpressions.Regex.Match(ratio, @"^(\d+):(\d+)$");
            if (m.Success)
            {
                int hv = h > 0 ? h : 1080;
                int larg = hv * int.Parse(m.Groups[1].Value) / int.Parse(m.Groups[2].Value);
                ratio = (larg / 8 * 8) + "x" + hv;
            }
            // Portrait : largeur et hauteur inversées
            string[] cotes = ratio.Split('x');
            int l1, l2;
            if (cotes.Length == 2 && int.TryParse(cotes[0], out l1) && int.TryParse(cotes[1], out l2))
                ratio = sens.SelectedIndex == 1 ? Math.Min(l1, l2) + "x" + Math.Max(l1, l2)
                                                : Math.Max(l1, l2) + "x" + Math.Min(l1, l2);
            int dpi;
            if (int.TryParse(choix["dpi"].Text.Trim(), out dpi) && dpi > 0) ratio += "/" + dpi;
            args.Add("--new-display=" + ratio);
        }
        foreach (var c in cases)
        {
            bool besoinControle = c.Key == "--turn-screen-off" || c.Key == "--stay-awake" || c.Key == "--show-touches";
            if (c.Value.Checked && !(sansControle && besoinControle)) args.Add(c.Key);
        }
        if (fichier.Text != "") args.Add("\"--record=" + fichier.Text + "\"");

        var log = NouveauLog(appareil.SelectedItem == null ? "scrcpy" : appareil.SelectedItem.ToString());
        Ecrire(log, DateTime.Now.ToString("HH:mm:ss") + " > scrcpy " + string.Join(" ", args.ToArray()));
        try
        {
            // La console reste cachée ; les erreurs de scrcpy sont affichées
            var p = new Process();
            p.StartInfo = new ProcessStartInfo(chemin.Text, string.Join(" ", args.ToArray())) {
                UseShellExecute = false, CreateNoWindow = true,
                RedirectStandardError = true, RedirectStandardOutput = true,
                WorkingDirectory = Path.GetDirectoryName(Path.GetFullPath(chemin.Text)) };
            string journal = "";
            DataReceivedEventHandler noter = (s, e) => {
                if (e.Data == null) return;
                Ecrire(log, e.Data);
                lock (p) { journal += e.Data + "\n"; if (journal.Length > 1500) journal = journal.Substring(journal.Length - 1500); }
            };
            p.ErrorDataReceived += noter;
            p.OutputDataReceived += noter;
            p.SynchronizingObject = this; // les messages s'affichent devant la fenêtre
            p.EnableRaisingEvents = true;
            p.Exited += (s, e) => {
                p.WaitForExit();
                etat.Text = "scrcpy fermé (code " + p.ExitCode + ")";
                Ecrire(log, etat.Text);
                if (p.ExitCode != 0)
                    MessageBox.Show(this, journal == "" ? "Code d'erreur " + p.ExitCode : journal, "scrcpy s'est arrêté");
            };
            etat.Text = "Lancement de scrcpy…";
            p.Start();
            p.BeginErrorReadLine();
            p.BeginOutputReadLine();
        }
        catch (Exception e) { etat.Text = "Échec du lancement"; Ecrire(log, e.Message); MessageBox.Show(this, e.Message + "\n\nVérifie le chemin de scrcpy.exe.", "Impossible de lancer scrcpy"); }
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new App());
    }
}
