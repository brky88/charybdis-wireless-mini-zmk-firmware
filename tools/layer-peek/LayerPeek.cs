using Microsoft.Win32;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Windows.Forms;

internal sealed class LayerPeek : Form
{
    private const int HotkeyId = 1;
    private const int WmHotkey = 0x0312;
    private const uint Alt = 0x0001, Control = 0x0002, NoRepeat = 0x4000;
    private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string RunValueName = "LayerPeek";

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RegisterHotKey(IntPtr window, int id, uint mods, uint key);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnregisterHotKey(IntPtr window, int id);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(IntPtr handle);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

    private const uint SwpNoSize = 0x0001;
    private const uint SwpNoZOrder = 0x0004;
    private const uint SwpNoActivate = 0x0010;

    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

    private const int DwmwaUseImmersiveDarkMode = 20;
    private const int DwmwaWindowCornerPreference = 33;
    private const int DwmwcpRound = 2;

    private static bool IsSystemDarkMode()
    {
        try
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize"))
            {
                object val = key != null ? key.GetValue("SystemUsesLightTheme") : null;
                if (val is int) return ((int)val) == 0;
            }
        }
        catch { }
        return true;
    }

    private static bool IsStartupEnabled()
    {
        try
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, false))
                return key != null && key.GetValue(RunValueName) != null;
        }
        catch { return false; }
    }

    private static void SetStartupEnabled(bool enabled)
    {
        try
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
            {
                if (key == null) return;
                if (enabled)
                    key.SetValue(RunValueName, "\"" + Application.ExecutablePath + "\"");
                else
                    key.DeleteValue(RunValueName, false);
            }
        }
        catch { }
    }

    private static void ApplyDwmWindowTheme(IntPtr handle, bool dark)
    {
        try
        {
            int darkFlag = dark ? 1 : 0;
            int round = DwmwcpRound;
            DwmSetWindowAttribute(handle, DwmwaUseImmersiveDarkMode, ref darkFlag, sizeof(int));
            DwmSetWindowAttribute(handle, DwmwaWindowCornerPreference, ref round, sizeof(int));
        }
        catch { }
    }

    private sealed class ModernMenuRenderer : ToolStripProfessionalRenderer
    {
        private readonly Color bg;
        private readonly Color hover;
        private readonly Color text;
        private readonly Color separator;
        private readonly Color border;

        public ModernMenuRenderer(bool dark)
        {
            bg = dark ? Color.FromArgb(44, 44, 44) : Color.FromArgb(249, 249, 249);
            hover = dark ? Color.FromArgb(58, 58, 58) : Color.FromArgb(236, 236, 236);
            text = dark ? Color.FromArgb(242, 242, 242) : Color.FromArgb(26, 26, 26);
            separator = dark ? Color.FromArgb(66, 66, 66) : Color.FromArgb(224, 224, 224);
            border = dark ? Color.FromArgb(72, 72, 72) : Color.FromArgb(212, 212, 212);
            RoundedEdges = false;
        }

        public Color BackgroundColor { get { return bg; } }
        public Color TextColor { get { return text; } }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(bg))
                e.Graphics.FillRectangle(b, e.AffectedBounds);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            Rectangle r = new Rectangle(0, 0, e.ToolStrip.Width - 1, e.ToolStrip.Height - 1);
            using (Pen p = new Pen(border, 1f))
                e.Graphics.DrawRectangle(p, r);
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            if (!e.Item.Selected) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = new Rectangle(5, 2, e.Item.Width - 10, e.Item.Height - 4);
            using (GraphicsPath path = RoundedRect(r, 4))
            using (SolidBrush b = new SolidBrush(hover))
                e.Graphics.FillPath(b, path);
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            Rectangle textRect = new Rectangle(e.TextRectangle.Left, 0, e.TextRectangle.Width, e.Item.Height);
            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix;
            TextRenderer.DrawText(e.Graphics, e.Text, e.TextFont, textRect, text, flags);
        }

        protected override void OnRenderItemCheck(ToolStripItemImageRenderEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            Rectangle r = e.ImageRectangle;
            float size = 6f;
            float x = r.Left + (r.Width - size) / 2f;
            float y = (e.Item.Height - size) / 2f;
            using (SolidBrush dot = new SolidBrush(text))
                e.Graphics.FillEllipse(dot, x, y, size, size);
        }

        protected override void OnRenderImageMargin(ToolStripRenderEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(bg))
                e.Graphics.FillRectangle(b, e.AffectedBounds);
        }

        protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e)
        {
            e.ArrowColor = text;
            base.OnRenderArrow(e);
        }

        protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
        {
            int y = e.Item.Height / 2;
            using (Pen p = new Pen(separator, 1f))
                e.Graphics.DrawLine(p, 10, y, e.Item.Width - 10, y);
        }

        private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
        {
            int d = radius * 2;
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    private static void ApplyModernMenuTheme(ToolStripDropDown menu)
    {
        bool dark = IsSystemDarkMode();
        ModernMenuRenderer renderer = new ModernMenuRenderer(dark);
        menu.Renderer = renderer;
        menu.BackColor = renderer.BackgroundColor;
        menu.ForeColor = renderer.TextColor;
        foreach (ToolStripItem item in menu.Items)
            item.ForeColor = renderer.TextColor;
        ApplyDwmWindowTheme(menu.Handle, dark);
    }

    private static Icon CreateCharybdisIcon()
    {
        using (Bitmap bmp = new Bitmap(32, 32))
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using (SolidBrush body = new SolidBrush(Color.FromArgb(40, 40, 40)))
            using (Pen border = new Pen(Color.FromArgb(235, 219, 178), 1.6f))
            using (SolidBrush key = new SolidBrush(Color.FromArgb(131, 165, 152)))
            using (SolidBrush ball = new SolidBrush(Color.FromArgb(254, 128, 25)))
            using (SolidBrush highlight = new SolidBrush(Color.FromArgb(250, 189, 47)))
            {
                PointF[] leftHalf =
                {
                    new PointF(1.5f, 9f),
                    new PointF(12.5f, 6.5f),
                    new PointF(14.5f, 18.5f),
                    new PointF(9.5f, 24.5f),
                    new PointF(2.5f, 21.5f)
                };
                g.FillPolygon(body, leftHalf);
                g.DrawPolygon(border, leftHalf);

                g.FillRectangle(key, 4f, 11f, 2.2f, 2.2f);
                g.FillRectangle(key, 7.2f, 10.2f, 2.2f, 2.2f);
                g.FillRectangle(key, 10.2f, 9.5f, 2.2f, 2.2f);
                g.FillRectangle(key, 4.3f, 14.5f, 2.2f, 2.2f);
                g.FillRectangle(key, 7.5f, 13.7f, 2.2f, 2.2f);
                g.FillRectangle(key, 10.5f, 13f, 2.2f, 2.2f);

                PointF[] rightHalf =
                {
                    new PointF(30.5f, 9f),
                    new PointF(19.5f, 6.5f),
                    new PointF(17.5f, 18.5f),
                    new PointF(22.5f, 24.5f),
                    new PointF(29.5f, 21.5f)
                };
                g.FillPolygon(body, rightHalf);
                g.DrawPolygon(border, rightHalf);

                g.FillRectangle(key, 25.8f, 11f, 2.2f, 2.2f);
                g.FillRectangle(key, 22.6f, 10.2f, 2.2f, 2.2f);
                g.FillRectangle(key, 19.6f, 9.5f, 2.2f, 2.2f);

                g.FillEllipse(ball, 19.2f, 14.2f, 8.2f, 8.2f);
                g.FillEllipse(highlight, 21.1f, 15.8f, 2.4f, 2.4f);
            }

            IntPtr hIcon = bmp.GetHicon();
            try
            {
                using (Icon temp = Icon.FromHandle(hIcon))
                    return (Icon)temp.Clone();
            }
            finally
            {
                DestroyIcon(hIcon);
            }
        }
    }

    private sealed class LayerPeekSettings
    {
        public int ScalePercent { get; set; }
        public int OpacityPercent { get; set; }
        public bool HideOnDeactivate { get; set; }

        public LayerPeekSettings()
        {
            ScalePercent = 50;
            OpacityPercent = 100;
            HideOnDeactivate = false;
        }
    }

    private readonly Bitmap preview;
    private readonly LayerPeekSettings settings;
    private bool allowClose;

    private static readonly int[] ScaleOptions = { 50, 60, 70, 80 };
    private static readonly int[] OpacityOptions = { 100, 95, 90, 85 };

    private static string SettingsPath
    {
        get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "settings.json"); }
    }

    private static bool IsInList(int[] list, int value)
    {
        foreach (int opt in list)
            if (opt == value) return true;
        return false;
    }

    private static LayerPeekSettings LoadSettings()
    {
        LayerPeekSettings loaded = new LayerPeekSettings();
        try
        {
            if (File.Exists(SettingsPath))
            {
                JavaScriptSerializer serializer = new JavaScriptSerializer();
                LayerPeekSettings parsed = serializer.Deserialize<LayerPeekSettings>(File.ReadAllText(SettingsPath));
                if (parsed != null)
                {
                    if (IsInList(ScaleOptions, parsed.ScalePercent))
                        loaded.ScalePercent = parsed.ScalePercent;
                    if (IsInList(OpacityOptions, parsed.OpacityPercent))
                        loaded.OpacityPercent = parsed.OpacityPercent;
                    loaded.HideOnDeactivate = parsed.HideOnDeactivate;
                }
                return loaded;
            }

            // Migrate legacy scale.txt if present.
            string legacyPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "scale.txt");
            if (File.Exists(legacyPath))
            {
                int value;
                if (int.TryParse(File.ReadAllText(legacyPath).Trim(), out value) && IsInList(ScaleOptions, value))
                    loaded.ScalePercent = value;
                SaveSettings(loaded);
            }
        }
        catch { }
        return loaded;
    }

    private static void SaveSettings(LayerPeekSettings settings)
    {
        try
        {
            JavaScriptSerializer serializer = new JavaScriptSerializer();
            File.WriteAllText(SettingsPath, serializer.Serialize(settings));
        }
        catch { }
    }

    private LayerPeek(Bitmap preview)
    {
        this.preview = preview;
        settings = LoadSettings();
        Text = "Charybdis Layers | Ctrl+Alt+K, Esc, or X: hide";
        TopMost = true;
        ShowInTaskbar = false;
        FormBorderStyle = FormBorderStyle.SizableToolWindow;
        StartPosition = FormStartPosition.Manual;
        MinimumSize = new Size(240, 150);
        BackColor = Color.FromArgb(40, 40, 40);
        Opacity = settings.OpacityPercent / 100.0;

        Controls.Add(new PictureBox
        {
            Dock = DockStyle.Fill,
            Image = preview,
            BackColor = Color.FromArgb(40, 40, 40),
            SizeMode = PictureBoxSizeMode.Zoom,
            TabStop = false
        });
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        ApplyDwmWindowTheme(Handle, IsSystemDarkMode());
    }

    protected override void OnDeactivate(EventArgs e)
    {
        base.OnDeactivate(e);
        if (settings.HideOnDeactivate && Visible)
            Hide();
    }

    private void SetScalePercent(int percent)
    {
        settings.ScalePercent = percent;
        SaveSettings(settings);
        if (Visible)
            ApplyScaleAndCenter();
    }

    private void SetOpacityPercent(int percent)
    {
        settings.OpacityPercent = percent;
        Opacity = percent / 100.0;
        SaveSettings(settings);
    }

    private void ToggleHideOnDeactivate()
    {
        settings.HideOnDeactivate = !settings.HideOnDeactivate;
        SaveSettings(settings);
        if (settings.HideOnDeactivate && Visible && GetForegroundWindow() != Handle)
            Hide();
    }

    private void ApplyScaleAndCenter()
    {
        Rectangle work = Screen.FromPoint(Cursor.Position).WorkingArea;
        Size frame = SizeFromClientSize(Size.Empty);
        double fraction = settings.ScalePercent / 100.0;
        int maxW = Math.Max(1, (int)(work.Width * fraction) - frame.Width);
        int maxH = Math.Max(1, (int)(work.Height * fraction) - frame.Height);
        double scale = Math.Min((double)maxW / preview.Width, (double)maxH / preview.Height);
        ClientSize = new Size(Math.Max(1, (int)(preview.Width * scale)),
                              Math.Max(1, (int)(preview.Height * scale)));
        Location = new Point(work.Left + (work.Width - Width) / 2,
                             work.Top + (work.Height - Height) / 2);
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!allowClose && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            Hide();
            return;
        }
        base.OnFormClosing(e);
    }

    private void RequestExit()
    {
        allowClose = true;
        Close();
    }

    private void Toggle()
    {
        if (Visible) { Hide(); return; }

        ApplyDwmWindowTheme(Handle, IsSystemDarkMode());
        Opacity = settings.OpacityPercent / 100.0;
        ApplyScaleAndCenter();
        Show();
        Activate();
    }

    protected override void WndProc(ref Message message)
    {
        if (message.Msg == WmHotkey && message.WParam.ToInt32() == HotkeyId)
        {
            Toggle();
            return;
        }
        base.WndProc(ref message);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.Escape) { Hide(); return true; }
        return base.ProcessCmdKey(ref msg, keyData);
    }

    private static void SnapSubMenuToParent(ContextMenuStrip parent, ToolStripDropDownMenu subMenu)
    {
        Action reposition = delegate
        {
            if (!subMenu.Visible || !parent.Visible) return;
            int targetX = (subMenu.Left >= parent.Left)
                ? parent.Right - 1
                : parent.Left - subMenu.Width + 1;
            SetWindowPos(subMenu.Handle, IntPtr.Zero, targetX, subMenu.Top, 0, 0, SwpNoSize | SwpNoZOrder | SwpNoActivate);
        };
        reposition();
        subMenu.BeginInvoke(reposition);
    }

    private static ToolStripDropDownMenu CreateStyledSubMenu(ToolStripMenuItem parent)
    {
        ToolStripDropDownMenu dropDown = (ToolStripDropDownMenu)parent.DropDown;
        dropDown.ShowImageMargin = false;
        dropDown.ShowCheckMargin = true;
        dropDown.Padding = new Padding(0, 5, 0, 5);
        dropDown.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);
        return dropDown;
    }

    [STAThread]
    private static void Main()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        try
        {
            string file = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "layers.png");
            if (!File.Exists(file))
                throw new InvalidOperationException("Put your layout image next to LayerPeek.exe and name it layers.png, then start Layer Peek again.");

            Bitmap bitmap;
            using (Image original = Image.FromFile(file))
                bitmap = new Bitmap(original);

            using (bitmap)
            using (LayerPeek window = new LayerPeek(bitmap))
            using (NotifyIcon tray = new NotifyIcon())
            {
                IntPtr handle = window.Handle;
                if (!RegisterHotKey(handle, HotkeyId, Alt | Control | NoRepeat, (uint)Keys.K))
                    throw new InvalidOperationException("Ctrl+Alt+K is unavailable. Layer Peek may already be running, or another app may be using the shortcut. Windows error: " + Marshal.GetLastWin32Error());

                Padding itemPad = new Padding(4, 4, 16, 4);
                bool closingForAction = false;

                ContextMenuStrip menu = new ContextMenuStrip();
                menu.ShowImageMargin = false;
                menu.ShowCheckMargin = true;
                menu.Padding = new Padding(0, 5, 0, 5);
                menu.Font = new Font("Segoe UI", 9.5f, FontStyle.Regular);

                ToolStripMenuItem toggleItem = new ToolStripMenuItem("Show / Hide (Ctrl+Alt+K)");
                toggleItem.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
                toggleItem.Padding = itemPad;
                toggleItem.Click += delegate
                {
                    closingForAction = true;
                    window.Toggle();
                    menu.Close();
                };

                ToolStripSeparator sep1 = new ToolStripSeparator();
                sep1.Padding = new Padding(0, 2, 0, 2);

                // Scale submenu
                ToolStripMenuItem scaleMenu = new ToolStripMenuItem("Scale");
                scaleMenu.Padding = itemPad;
                ToolStripDropDownMenu scaleDropDown = CreateStyledSubMenu(scaleMenu);
                ToolStripMenuItem[] scaleItems = new ToolStripMenuItem[ScaleOptions.Length];

                // Opacity submenu
                ToolStripMenuItem opacityMenu = new ToolStripMenuItem("Opacity");
                opacityMenu.Padding = itemPad;
                ToolStripDropDownMenu opacityDropDown = CreateStyledSubMenu(opacityMenu);
                ToolStripMenuItem[] opacityItems = new ToolStripMenuItem[OpacityOptions.Length];

                ToolStripMenuItem autoHideItem = new ToolStripMenuItem("Auto-hide on click outside");
                autoHideItem.Padding = itemPad;

                ToolStripMenuItem startupItem = new ToolStripMenuItem("Start with Windows");
                startupItem.Padding = itemPad;

                Action refreshLabels = delegate
                {
                    scaleMenu.Text = "Scale (" + window.settings.ScalePercent + "%)";
                    opacityMenu.Text = "Opacity (" + window.settings.OpacityPercent + "%)";
                    autoHideItem.Checked = window.settings.HideOnDeactivate;
                    startupItem.Checked = IsStartupEnabled();
                    foreach (ToolStripMenuItem si in scaleItems)
                        si.Checked = ((int)si.Tag) == window.settings.ScalePercent;
                    foreach (ToolStripMenuItem oi in opacityItems)
                        oi.Checked = ((int)oi.Tag) == window.settings.OpacityPercent;
                    menu.Invalidate(true);
                    scaleDropDown.Invalidate(true);
                    opacityDropDown.Invalidate(true);
                };

                for (int i = 0; i < ScaleOptions.Length; i++)
                {
                    int pct = ScaleOptions[i];
                    ToolStripMenuItem item = new ToolStripMenuItem(pct + "%");
                    item.Padding = itemPad;
                    item.Tag = pct;
                    item.Click += delegate
                    {
                        window.SetScalePercent(pct);
                        refreshLabels();
                    };
                    scaleItems[i] = item;
                    scaleDropDown.Items.Add(item);
                }

                for (int i = 0; i < OpacityOptions.Length; i++)
                {
                    int pct = OpacityOptions[i];
                    ToolStripMenuItem item = new ToolStripMenuItem(pct + "%");
                    item.Padding = itemPad;
                    item.Tag = pct;
                    item.Click += delegate
                    {
                        window.SetOpacityPercent(pct);
                        refreshLabels();
                    };
                    opacityItems[i] = item;
                    opacityDropDown.Items.Add(item);
                }

                autoHideItem.Click += delegate
                {
                    window.ToggleHideOnDeactivate();
                    refreshLabels();
                };

                startupItem.Click += delegate
                {
                    SetStartupEnabled(!IsStartupEnabled());
                    refreshLabels();
                };

                ToolStripSeparator sep2 = new ToolStripSeparator();
                sep2.Padding = new Padding(0, 2, 0, 2);

                ToolStripMenuItem exitItem = new ToolStripMenuItem("Exit Layer Peek");
                exitItem.Padding = itemPad;
                exitItem.Click += delegate
                {
                    closingForAction = true;
                    window.RequestExit();
                };

                menu.Items.Add(toggleItem);
                menu.Items.Add(sep1);
                menu.Items.Add(scaleMenu);
                menu.Items.Add(opacityMenu);
                menu.Items.Add(autoHideItem);
                menu.Items.Add(startupItem);
                menu.Items.Add(sep2);
                menu.Items.Add(exitItem);

                // Keep menus open when toggling options; close normally on click-outside/Esc or action items.
                scaleDropDown.Closing += delegate (object s, ToolStripDropDownClosingEventArgs e)
                {
                    if (e.CloseReason == ToolStripDropDownCloseReason.ItemClicked)
                        e.Cancel = true;
                };
                opacityDropDown.Closing += delegate (object s, ToolStripDropDownClosingEventArgs e)
                {
                    if (e.CloseReason == ToolStripDropDownCloseReason.ItemClicked)
                        e.Cancel = true;
                };
                menu.Closing += delegate (object s, ToolStripDropDownClosingEventArgs e)
                {
                    if (e.CloseReason == ToolStripDropDownCloseReason.ItemClicked && !closingForAction)
                        e.Cancel = true;
                    closingForAction = false;
                };

                scaleDropDown.Opening += delegate
                {
                    refreshLabels();
                    ApplyModernMenuTheme(scaleDropDown);
                };
                opacityDropDown.Opening += delegate
                {
                    refreshLabels();
                    ApplyModernMenuTheme(opacityDropDown);
                };
                scaleDropDown.Opened += delegate
                {
                    SnapSubMenuToParent(menu, scaleDropDown);
                };
                opacityDropDown.Opened += delegate
                {
                    SnapSubMenuToParent(menu, opacityDropDown);
                };
                menu.Opening += delegate
                {
                    refreshLabels();
                    ApplyModernMenuTheme(menu);
                };
                ApplyModernMenuTheme(menu);

                using (Icon trayIcon = CreateCharybdisIcon())
                {
                    tray.Icon = trayIcon;
                    tray.Text = "Layer Peek (Ctrl+Alt+K)";
                    tray.ContextMenuStrip = menu;
                    tray.DoubleClick += delegate { window.Toggle(); };
                    tray.Visible = true;

                    try
                    {
                        // Do not supply a main form: WinForms would show it at startup.
                        // Only Toggle() should size, position and show the popup.
                        window.FormClosed += delegate { Application.ExitThread(); };
                        Application.Run();
                    }
                    finally
                    {
                        tray.Visible = false;
                        menu.Dispose();
                        UnregisterHotKey(handle, HotkeyId);
                    }
                }
            }
        }
        catch (Exception error)
        {
            MessageBox.Show(error.Message, "Layer Peek", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
