using System;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows.Forms;

internal sealed class LayerPeek : Form
{
    private const int HotkeyId = 1;
    private const int WmHotkey = 0x0312;
    private const uint Alt = 0x0001, Control = 0x0002, NoRepeat = 0x4000;

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RegisterHotKey(IntPtr window, int id, uint mods, uint key);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnregisterHotKey(IntPtr window, int id);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool DestroyIcon(IntPtr handle);

    private static Icon CreateCharybdisIcon()
    {
        using (Bitmap bmp = new Bitmap(32, 32))
        using (Graphics g = Graphics.FromImage(bmp))
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.Transparent);

            using (SolidBrush body = new SolidBrush(Color.FromArgb(40, 40, 40)))
            using (Pen border = new Pen(Color.FromArgb(235, 219, 178), 1.6f))
            using (SolidBrush key = new SolidBrush(Color.FromArgb(131, 165, 152)))
            using (SolidBrush ball = new SolidBrush(Color.FromArgb(254, 128, 25)))
            using (SolidBrush highlight = new SolidBrush(Color.FromArgb(250, 189, 47)))
            {
                // Left half (angled split outline)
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

                // Left key accents (3x2 minimal grid)
                g.FillRectangle(key, 4f, 11f, 2.2f, 2.2f);
                g.FillRectangle(key, 7.2f, 10.2f, 2.2f, 2.2f);
                g.FillRectangle(key, 10.2f, 9.5f, 2.2f, 2.2f);
                g.FillRectangle(key, 4.3f, 14.5f, 2.2f, 2.2f);
                g.FillRectangle(key, 7.5f, 13.7f, 2.2f, 2.2f);
                g.FillRectangle(key, 10.5f, 13f, 2.2f, 2.2f);

                // Right half (angled split outline)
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

                // Right key accents
                g.FillRectangle(key, 25.8f, 11f, 2.2f, 2.2f);
                g.FillRectangle(key, 22.6f, 10.2f, 2.2f, 2.2f);
                g.FillRectangle(key, 19.6f, 9.5f, 2.2f, 2.2f);

                // Right-side Charybdis trackball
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

    private readonly Bitmap preview;
    private bool allowClose;

    private LayerPeek(Bitmap preview)
    {
        this.preview = preview;
        Text = "Charybdis Layers | Ctrl+Alt+K, Esc, or X: hide";
        TopMost = true;
        ShowInTaskbar = false;
        FormBorderStyle = FormBorderStyle.SizableToolWindow;
        StartPosition = FormStartPosition.Manual;
        MinimumSize = new Size(240, 150);

        Controls.Add(new PictureBox
        {
            Dock = DockStyle.Fill,
            Image = preview,
            BackColor = Color.FromArgb(26, 26, 26),
            SizeMode = PictureBoxSizeMode.Zoom,
            TabStop = false
        });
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

        // Re-evaluate the monitor each time, including after a docking change.
        Rectangle work = Screen.FromPoint(Cursor.Position).WorkingArea;
        // Measure the frame so the whole popup fits within the half-screen limits.
        Size frame = SizeFromClientSize(Size.Empty);
        int maxW = Math.Max(1, work.Width / 2 - frame.Width);
        int maxH = Math.Max(1, work.Height / 2 - frame.Height);
        double scale = Math.Min((double)maxW / preview.Width, (double)maxH / preview.Height);
        ClientSize = new Size(Math.Max(1, (int)(preview.Width * scale)),
                              Math.Max(1, (int)(preview.Height * scale)));
        Location = new Point(work.Left + (work.Width - Width) / 2,
                             work.Top + (work.Height - Height) / 2);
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

                ContextMenuStrip menu = new ContextMenuStrip();
                menu.Items.Add("Show / Hide (Ctrl+Alt+K)", null, delegate { window.Toggle(); });
                menu.Items.Add(new ToolStripSeparator());
                menu.Items.Add("Exit Layer Peek", null, delegate { window.RequestExit(); });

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
