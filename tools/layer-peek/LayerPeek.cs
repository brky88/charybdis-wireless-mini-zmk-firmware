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

                tray.Icon = SystemIcons.Application;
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
        catch (Exception error)
        {
            MessageBox.Show(error.Message, "Layer Peek", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
