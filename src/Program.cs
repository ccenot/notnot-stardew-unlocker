using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NotNotStardewUnlocker
{
    internal static class Bootstrap
    {
        internal static string Dir;

        [STAThread]
        private static void Main()
        {
            Dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "NOTNOT", "StardewUnlocker");
            Directory.CreateDirectory(Dir);

            Extract("steam_api64.dll");
            Extract("Steamworks.NET.dll");
            File.WriteAllText(Path.Combine(Dir, "steam_appid.txt"), "413150");

            SetDllDirectory(Dir);
            Directory.SetCurrentDirectory(Dir);

            AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs e)
            {
                string path = Path.Combine(Dir, new System.Reflection.AssemblyName(e.Name).Name + ".dll");
                return File.Exists(path) ? System.Reflection.Assembly.LoadFrom(path) : null;
            };

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }

        private static void Extract(string name)
        {
            using (Stream src = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
            {
                if (src == null) return;
                using (FileStream dst = File.Create(Path.Combine(Dir, name))) src.CopyTo(dst);
            }
        }

        [DllImport("kernel32", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern bool SetDllDirectory(string path);
    }

    internal static class Skin
    {
        public static readonly Color Bg = Color.FromArgb(18, 16, 25);
        public static readonly Color Panel = Color.FromArgb(26, 23, 36);
        public static readonly Color PanelHover = Color.FromArgb(34, 29, 49);
        public static readonly Color Border = Color.FromArgb(42, 36, 64);
        public static readonly Color Accent = Color.FromArgb(139, 108, 255);
        public static readonly Color AccentDim = Color.FromArgb(58, 46, 100);
        public static readonly Color Text = Color.FromArgb(236, 234, 255);
        public static readonly Color Muted = Color.FromArgb(138, 135, 160);
        public static readonly Color Green = Color.FromArgb(111, 227, 154);
        public static readonly Color Red = Color.FromArgb(255, 107, 129);

        public static readonly Font Title = new Font("Segoe UI", 25f, FontStyle.Bold);
        public static readonly Font Brand = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        public static readonly Font Body = new Font("Segoe UI", 10f);
        public static readonly Font Small = new Font("Segoe UI", 8.5f);
        public static readonly Font RowName = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        public static readonly Font Mono = new Font("Consolas", 8.5f);

        public static GraphicsPath Round(Rectangle r, int radius)
        {
            GraphicsPath p = new GraphicsPath();
            int d = radius * 2;
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    internal sealed class RoundButton : Button
    {
        public Color Fill = Skin.Accent;
        public Color FillHover = Color.FromArgb(158, 132, 255);
        public Color TextColor = Color.White;
        public bool Outline;
        private bool hovered;

        public RoundButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            Font = new Font("Segoe UI", 9f, FontStyle.Bold);
            Cursor = Cursors.Hand;
            Height = 30;
            MouseEnter += delegate { hovered = true; Invalidate(); };
            MouseLeave += delegate { hovered = false; Invalidate(); };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Skin.Round(r, 6))
            {
                if (Outline)
                {
                    using (Pen pen = new Pen(hovered ? Skin.Accent : Skin.Border, 1f)) g.DrawPath(pen, path);
                    using (SolidBrush b = new SolidBrush(hovered ? Skin.PanelHover : Skin.Panel)) g.FillPath(b, path);
                }
                else
                {
                    using (SolidBrush b = new SolidBrush(Enabled ? (hovered ? FillHover : Fill) : Skin.AccentDim)) g.FillPath(b, path);
                }
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, Enabled ? TextColor : Skin.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    internal sealed class Achievement
    {
        public string Api;
        public string Name;
        public string Description;
        public bool Unlocked;
    }

    internal sealed class AchRow : Panel
    {
        public readonly Achievement Data;
        public readonly Label NameLabel;
        public readonly Label DescLabel;
        public readonly RoundButton Action;
        private bool hovered;

        public AchRow(Achievement data, Action<Achievement> unlock)
        {
            Data = data;
            Height = 64;
            Margin = new Padding(0, 0, 0, 8);
            BackColor = Color.Transparent;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);

            NameLabel = new Label();
            NameLabel.AutoSize = false;
            NameLabel.BackColor = Color.Transparent;
            NameLabel.Font = Skin.RowName;
            NameLabel.ForeColor = data.Unlocked ? Skin.Green : Skin.Text;
            NameLabel.Text = data.Name;
            NameLabel.SetBounds(34, 9, 500, 22);
            NameLabel.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
            NameLabel.Cursor = Cursors.Default;

            DescLabel = new Label();
            DescLabel.AutoSize = false;
            DescLabel.BackColor = Color.Transparent;
            DescLabel.Font = Skin.Small;
            DescLabel.ForeColor = Skin.Muted;
            DescLabel.Text = data.Description;
            DescLabel.SetBounds(34, 32, 500, 18);
            DescLabel.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;

            Action = new RoundButton();
            Action.Text = data.Unlocked ? "UNLOCKED" : "UNLOCK";
            Action.Width = 116;
            Action.Height = 30;
            Action.Outline = data.Unlocked;
            Action.TextColor = Skin.Muted;
            Action.Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
            Action.SetBounds(Width - 140, 16, 116, 30);
            Action.Anchor = AnchorStyles.Right | AnchorStyles.Top;
            Action.Enabled = !data.Unlocked;
            Action.Click += delegate { if (!Data.Unlocked) unlock(Data); };

            Controls.Add(NameLabel);
            Controls.Add(DescLabel);
            Controls.Add(Action);

            MouseEnter += delegate { hovered = true; Invalidate(); };
            MouseLeave += delegate { hovered = false; Invalidate(); };
            foreach (Control c in Controls)
            {
                c.MouseEnter += delegate { hovered = true; Invalidate(); };
                c.MouseLeave += delegate { hovered = false; Invalidate(); };
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Action != null) Action.Left = Width - 140;
            if (NameLabel != null) NameLabel.Width = Math.Max(Width - 190, 100);
            if (DescLabel != null) DescLabel.Width = Math.Max(Width - 190, 100);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(0, 0, Width - 1, Height - 1);
            using (GraphicsPath path = Skin.Round(r, 8))
            {
                using (SolidBrush b = new SolidBrush(hovered ? Skin.PanelHover : Skin.Panel)) g.FillPath(b, path);
                using (Pen p = new Pen(Data.Unlocked ? Color.FromArgb(52, 82, 66) : Skin.Border, 1f)) g.DrawPath(p, path);
            }
            using (SolidBrush dot = new SolidBrush(Data.Unlocked ? Skin.Green : Skin.Accent)) g.FillEllipse(dot, 15, 28, 7, 7);
        }
    }

    internal sealed class MainForm : Form
    {
        private readonly List<Achievement> achievements = new List<Achievement>();
        private readonly FlowLayoutPanel list;
        private readonly Label status;
        private readonly Label counter;
        private readonly TextBox search;
        private readonly System.Windows.Forms.Timer pump;
        private bool steamReady;
        private bool busy;

        public MainForm()
        {
            Text = "NOTNOT CHEAT UNLOCKED STARDEW";
            try { this.Icon = System.Drawing.Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(940, 660);
            MinimumSize = new Size(820, 560);
            BackColor = Skin.Bg;
            ForeColor = Skin.Text;
            Font = Skin.Body;
            DoubleBuffered = true;

            Label brand = new Label();
            brand.Text = "NOTNOT CHEAT";
            brand.Font = Skin.Brand;
            brand.ForeColor = Skin.Accent;
            brand.SetBounds(28, 20, 300, 20);

            Label title = new Label();
            title.Text = "UNLOCKED STARDEW";
            title.Font = Skin.Title;
            title.ForeColor = Skin.Text;
            title.SetBounds(26, 38, 640, 44);

            Label subtitle = new Label();
            subtitle.Text = "Steam achievement unlocker  -  no game files touched";
            subtitle.Font = Skin.Small;
            subtitle.ForeColor = Skin.Muted;
            subtitle.SetBounds(29, 84, 560, 18);

            Label mark = new Label();
            mark.Text = "NOTNOT.STORE";
            mark.Font = Skin.Brand;
            mark.ForeColor = Skin.Muted;
            mark.TextAlign = ContentAlignment.MiddleRight;
            mark.SetBounds(ClientSize.Width - 208, 28, 180, 20);
            mark.Anchor = AnchorStyles.Top | AnchorStyles.Right;

            Panel searchBox = new Panel();
            searchBox.SetBounds(28, 124, 380, 36);
            searchBox.BackColor = Skin.Panel;
            searchBox.Paint += delegate(object s, PaintEventArgs e)
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath p = Skin.Round(new Rectangle(0, 0, searchBox.Width - 1, searchBox.Height - 1), 7))
                using (Pen pen = new Pen(Skin.Border, 1f)) e.Graphics.DrawPath(pen, p);
            };

            search = new TextBox();
            search.BorderStyle = BorderStyle.None;
            search.BackColor = Skin.Panel;
            search.ForeColor = Skin.Muted;
            search.Font = Skin.Body;
            search.Text = "Search achievements...";
            search.SetBounds(12, 9, 356, 20);
            search.GotFocus += delegate { if (search.Text == "Search achievements...") { search.Text = ""; search.ForeColor = Skin.Text; } };
            search.LostFocus += delegate { if (search.Text.Trim().Length == 0) { search.Text = "Search achievements..."; search.ForeColor = Skin.Muted; } };
            search.TextChanged += delegate { RebuildRows(); };
            searchBox.Controls.Add(search);

            RoundButton refresh = MakeButton("REFRESH", 520, 124, 108, false);
            refresh.Click += async delegate { await LoadAsync(); };
            RoundButton lockAll = MakeButton("LOCK ALL", 638, 124, 108, true);
            lockAll.Click += async delegate { await SetAllAsync(false); };
            RoundButton unlockAll = MakeButton("UNLOCK ALL", 756, 124, 156, false);
            unlockAll.Click += async delegate { await SetAllAsync(true); };

            list = new FlowLayoutPanel();
            list.SetBounds(28, 176, ClientSize.Width - 56, ClientSize.Height - 246);
            list.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
            list.AutoScroll = true;
            list.FlowDirection = FlowDirection.TopDown;
            list.WrapContents = false;
            list.BackColor = Skin.Bg;
            list.Padding = new Padding(0, 0, 8, 0);
            list.Resize += delegate { ResizeRows(); };

            status = new Label();
            status.Text = "Connecting to Steam...";
            status.Font = Skin.Small;
            status.ForeColor = Skin.Muted;
            status.SetBounds(28, ClientSize.Height - 54, 560, 20);
            status.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

            counter = new Label();
            counter.Text = "";
            counter.Font = Skin.Mono;
            counter.ForeColor = Skin.Muted;
            counter.TextAlign = ContentAlignment.MiddleRight;
            counter.SetBounds(ClientSize.Width - 288, ClientSize.Height - 54, 260, 20);
            counter.Anchor = AnchorStyles.Right | AnchorStyles.Bottom;

            Controls.Add(brand);
            Controls.Add(title);
            Controls.Add(subtitle);
            Controls.Add(mark);
            Controls.Add(searchBox);
            Controls.Add(refresh);
            Controls.Add(lockAll);
            Controls.Add(unlockAll);
            Controls.Add(list);
            Controls.Add(status);
            Controls.Add(counter);

            pump = new System.Windows.Forms.Timer();
            pump.Interval = 100;
            pump.Tick += delegate { if (steamReady) Steamworks.SteamAPI.RunCallbacks(); };
            pump.Start();

            Shown += async delegate
            {
                if (await InitSteamAsync()) await LoadAsync();
            };
            FormClosed += delegate { try { if (steamReady) Steamworks.SteamAPI.Shutdown(); } catch { } };
        }

        private RoundButton MakeButton(string text, int x, int y, int w, bool outline)
        {
            RoundButton b = new RoundButton();
            b.Text = text;
            b.Outline = outline;
            b.TextColor = outline ? Skin.Muted : Color.White;
            b.SetBounds(x, y, w, 36);
            if (!outline) b.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            else b.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            return b;
        }

        private async Task<bool> InitSteamAsync()
        {
            if (steamReady) return true;
            bool ok = await Task.Run(() =>
            {
                try { return Steamworks.SteamAPI.Init(); }
                catch { return false; }
            });
            steamReady = ok;
            if (!ok)
            {
                SetStatus("Could not init Steam. Make sure Steam is running and you are logged in.", Skin.Red);
                return false;
            }
            return true;
        }

        private async Task LoadAsync()
        {
            if (!steamReady || busy) return;
            busy = true;
            SetStatus("Reading achievements from Steam...", Skin.Muted);
            try
            {
                List<Achievement> loaded = await Task.Run(() =>
                {
                    List<Achievement> result = new List<Achievement>();
                    try
                    {
                        Steamworks.SteamUserStats.RequestCurrentStats();
                        Thread.Sleep(1200);

                        uint total = Steamworks.SteamUserStats.GetNumAchievements();
                        for (uint i = 0; i < total; i++)
                        {
                            string api = Steamworks.SteamUserStats.GetAchievementName(i);
                            if (string.IsNullOrEmpty(api)) continue;
                            bool unlocked = false;
                            Steamworks.SteamUserStats.GetAchievement(api, out unlocked);

                            string name = Steamworks.SteamUserStats.GetAchievementDisplayAttribute(api, "name");
                            string desc = Steamworks.SteamUserStats.GetAchievementDisplayAttribute(api, "desc");
                            result.Add(new Achievement
                            {
                                Api = api,
                                Name = string.IsNullOrEmpty(name) ? api : name,
                                Description = string.IsNullOrEmpty(desc) ? api : desc,
                                Unlocked = unlocked
                            });
                        }
                    }
                    catch { }
                    return result.OrderBy(a => a.Name).ToList();
                });

                achievements.Clear();
                achievements.AddRange(loaded);

                if (achievements.Count == 0)
                {
                    SetStatus("No achievements visible. Own Stardew Valley on this account and restart Steam.", Skin.Red);
                }
                else
                {
                    int open = achievements.Count(a => !a.Unlocked);
                    SetStatus("Connected. " + open + " achievement(s) still locked.", open == 0 ? Skin.Green : Skin.Muted);
                }
                RebuildRows();
            }
            finally
            {
                busy = false;
            }
        }

        private void RebuildRows()
        {
            string filter = search.Text == "Search achievements..." ? "" : search.Text.Trim();

            list.SuspendLayout();
            while (list.Controls.Count > 0)
            {
                Control c = list.Controls[0];
                list.Controls.RemoveAt(0);
                c.Dispose();
            }

            IEnumerable<Achievement> visible = achievements;
            if (filter.Length > 0)
            {
                visible = achievements.Where(a =>
                    a.Name.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    a.Description.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0 ||
                    a.Api.IndexOf(filter, StringComparison.OrdinalIgnoreCase) >= 0);
            }

            int width = Math.Max(list.ClientSize.Width - 24, 320);
            foreach (Achievement a in visible)
            {
                AchRow row = new AchRow(a, UnlockOneAsync);
                row.Width = width;
                list.Controls.Add(row);
            }
            list.ResumeLayout();

            int unlocked = achievements.Count(a => a.Unlocked);
            counter.Text = unlocked + " / " + achievements.Count + " UNLOCKED";
        }

        private void ResizeRows()
        {
            int width = Math.Max(list.ClientSize.Width - 24, 320);
            foreach (Control c in list.Controls) c.Width = width;
        }

        private async void UnlockOneAsync(Achievement a)
        {
            if (busy) return;
            busy = true;
            SetStatus("Unlocking: " + a.Name, Skin.Muted);
            bool ok = await Task.Run(() =>
            {
                try
                {
                    bool set = Steamworks.SteamUserStats.SetAchievement(a.Api);
                    Steamworks.SteamUserStats.StoreStats();
                    Thread.Sleep(300);
                    return set;
                }
                catch { return false; }
            });
            a.Unlocked = ok;
            busy = false;
            RebuildRows();
            SetStatus(ok ? "Unlocked: " + a.Name : "Failed to unlock: " + a.Name, ok ? Skin.Green : Skin.Red);
        }

        private async Task SetAllAsync(bool unlock)
        {
            if (!steamReady || busy) return;
            busy = true;
            List<Achievement> targets = achievements.Where(a => a.Unlocked != unlock).ToList();

            if (targets.Count == 0)
            {
                busy = false;
                SetStatus("Nothing to " + (unlock ? "unlock." : "lock."), Skin.Muted);
                return;
            }

            int done = 0;
            await Task.Run(() =>
            {
                foreach (Achievement a in targets)
                {
                    try
                    {
                        if (unlock) Steamworks.SteamUserStats.SetAchievement(a.Api);
                        else Steamworks.SteamUserStats.ClearAchievement(a.Api);
                        done++;
                        if (done % 8 == 0) Steamworks.SteamUserStats.StoreStats();
                    }
                    catch { }
                }
                Steamworks.SteamUserStats.StoreStats();
                Thread.Sleep(500);
            });

            foreach (Achievement a in targets) a.Unlocked = unlock;
            busy = false;
            RebuildRows();
            SetStatus((unlock ? "Unlocked " : "Locked ") + done + " achievement(s). Start Stardew to see them in-game.", Skin.Green);
        }

        private void SetStatus(string text, Color color)
        {
            status.Text = text;
            status.ForeColor = color;
        }
    }
}
