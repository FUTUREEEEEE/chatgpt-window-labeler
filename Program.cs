using System;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Windows.Forms;

[assembly: AssemblyTitle("ChatGPT Window Labeler")]
[assembly: AssemblyDescription("Manually label individual ChatGPT desktop windows.")]
[assembly: AssemblyCompany("XiaqiangTang")]
[assembly: AssemblyProduct("ChatGPT Window Labeler")]
[assembly: AssemblyVersion("1.0.0.0")]
[assembly: AssemblyFileVersion("1.0.0.0")]

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        bool created;
        using (var mutex = new Mutex(true, @"Local\ChatGPTWindowLabeler", out created))
        {
            if (!created) return;

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                using (var context = new LabelerContext())
                    Application.Run(context);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "ChatGPT Window Labeler", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

internal sealed class LabelerContext : ApplicationContext
{
    private readonly NotifyIcon trayIcon;
    private readonly HotkeyWindow hotkeyWindow;
    private readonly Icon trayImage;

    public LabelerContext()
    {
        var menu = new ContextMenuStrip();
        menu.Items.Add("Ctrl+Alt+T: Label active ChatGPT window").Enabled = false;
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add("Exit", null, delegate { ExitThread(); });

        trayImage = IconFactory.CreateTagIcon();
        trayIcon = new NotifyIcon
        {
            Icon = trayImage,
            Text = "ChatGPT Window Labeler - Ctrl+Alt+T",
            ContextMenuStrip = menu,
            Visible = true
        };

        hotkeyWindow = new HotkeyWindow(RenameForegroundWindow);
    }


private void RenameForegroundWindow(IntPtr target)
{
        
    if (!NativeMethods.IsWindow(target))
    {
                return;
    }

    uint processId;
    NativeMethods.GetWindowThreadProcessId(target, out processId);

    Process process;

    try
    {
        process = Process.GetProcessById((int)processId);
    }
    catch (Exception ex)
    {
                return;
    }

    string processName = process.ProcessName;
    string currentTitle = NativeMethods.GetTitle(target);

            
    bool isNativeChatGPT = processName.Equals(
        "ChatGPT", StringComparison.OrdinalIgnoreCase);
		
	bool isChromeProcess =
		processName.Equals("chrome", StringComparison.OrdinalIgnoreCase);

	bool isOriginalChatGPTTitle =
		string.Equals(currentTitle, "ChatGPT", StringComparison.Ordinal);

	bool isLabeledChatGPTTitle =
		currentTitle.StartsWith("ChatGPT - ", StringComparison.Ordinal);

			
	bool isChatGPTAppWindow = isChromeProcess	&& (isOriginalChatGPTTitle || isLabeledChatGPTTitle);
    	
		    if (!isNativeChatGPT && !isChatGPTAppWindow)
    {
                        return;
    }

    
    string currentLabel = currentTitle.StartsWith(
        "ChatGPT - ", StringComparison.Ordinal)
        ? currentTitle.Substring("ChatGPT - ".Length)
        : string.Empty;

    string label;

    bool dialogResult = LabelDialog.TryShow(
        target, currentLabel, out label);

    
    if (!dialogResult)
    {
                        return;
    }

    string newTitle = "ChatGPT - " + label.Trim();

    
    bool result = NativeMethods.SetWindowTextW(target, newTitle);

    if (!result)
    {
                    Marshal.GetLastWin32Error());

                return;
    }

    string actualTitle = NativeMethods.GetTitle(target);

        
    if (!string.Equals(actualTitle, newTitle, StringComparison.Ordinal))
    {
            }
    else
    {
            }

    NativeMethods.SetForegroundWindow(target);

    }


    protected override void ExitThreadCore()
    {
        hotkeyWindow.Dispose();
        trayIcon.Visible = false;
        trayIcon.Dispose();
        trayImage.Dispose();
        base.ExitThreadCore();
    }

    public new void Dispose()
    {
        ExitThreadCore();
        base.Dispose();
    }
}

internal static class IconFactory
{
    public static Icon CreateTagIcon()
    {
        using (var bitmap = new Bitmap(32, 32))
        using (Graphics graphics = Graphics.FromImage(bitmap))
        {
            graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            graphics.Clear(Color.Transparent);
            Point[] tag =
            {
                new Point(3, 7), new Point(17, 7), new Point(29, 19),
                new Point(18, 30), new Point(3, 15)
            };
            using (var fill = new SolidBrush(Color.FromArgb(18, 132, 121)))
            using (var border = new Pen(Color.FromArgb(7, 77, 70), 2f))
            using (var hole = new SolidBrush(Color.White))
            {
                graphics.FillPolygon(fill, tag);
                graphics.DrawPolygon(border, tag);
                graphics.FillEllipse(hole, 7, 10, 6, 6);
            }

            IntPtr handle = bitmap.GetHicon();
            try
            {
                using (Icon temporary = Icon.FromHandle(handle))
                    return (Icon)temporary.Clone();
            }
            finally { NativeMethods.DestroyIcon(handle); }
        }
    }
}

internal sealed class HotkeyWindow : NativeWindow, IDisposable
{
    private const int HotkeyId = 1;
    private const int WmHotkey = 0x0312;
    private const uint ModAlt = 0x0001;
    private const uint ModControl = 0x0002;
    private const uint ModNoRepeat = 0x4000;
    private const uint VkT = 0x54;
    private readonly Action<IntPtr> callback;

    public HotkeyWindow(Action<IntPtr> callback)
    {
        this.callback = callback;
        CreateHandle(new CreateParams());
        if (!NativeMethods.RegisterHotKey(Handle, HotkeyId, ModAlt | ModControl | ModNoRepeat, VkT))
        {
            DestroyHandle();
            throw new InvalidOperationException("Ctrl+Alt+T is already in use. Close the conflicting application and try again.");
        }
    }

    protected override void WndProc(ref Message message)
    {
        if (message.Msg == WmHotkey && message.WParam.ToInt32() == HotkeyId)
        {
            	    IntPtr target = NativeMethods.GetForegroundWindow();
            if (target != IntPtr.Zero) {        }
        base.WndProc(ref message);
    }

    public void Dispose()
    {
        if (Handle != IntPtr.Zero)
        {
            NativeMethods.UnregisterHotKey(Handle, HotkeyId);
            DestroyHandle();
        }
    }
}

internal static class LabelDialog
{
    public static bool TryShow(IntPtr owner, string initialValue, out string value)
    {
        using (var form = new Form())
        using (var input = new TextBox())
        using (var ok = new Button())
        using (var cancel = new Button())
        using (var prompt = new Label())
        {
            form.Text = "Label ChatGPT Window";
            form.ClientSize = new Size(390, 126);
            form.FormBorderStyle = FormBorderStyle.FixedDialog;
            form.MaximizeBox = false;
            form.MinimizeBox = false;
            form.ShowInTaskbar = false;
            form.StartPosition = FormStartPosition.CenterParent;

            prompt.Text = "Window label:";
            prompt.AutoSize = true;
            prompt.Location = new Point(16, 17);

            input.Text = initialValue;
            input.Location = new Point(16, 40);
            input.Size = new Size(358, 23);
            input.SelectAll();

            ok.Text = "OK";
            ok.DialogResult = DialogResult.OK;
            ok.Location = new Point(218, 82);
            ok.Size = new Size(75, 28);

            cancel.Text = "Cancel";
            cancel.DialogResult = DialogResult.Cancel;
            cancel.Location = new Point(299, 82);
            cancel.Size = new Size(75, 28);

            form.Controls.AddRange(new Control[] { prompt, input, ok, cancel });
            form.AcceptButton = ok;
            form.CancelButton = cancel;

            bool accepted = form.ShowDialog(new WindowOwner(owner)) == DialogResult.OK && !string.IsNullOrWhiteSpace(input.Text);
            value = accepted ? input.Text : null;
            return accepted;
        }
    }

    private sealed class WindowOwner : IWin32Window
    {
        public WindowOwner(IntPtr handle) { Handle = handle; }
        public IntPtr Handle { get; private set; }
    }
}

internal static class NativeMethods
{
    [DllImport("user32.dll")]
    internal static extern IntPtr GetForegroundWindow();
	
    internal const uint GwOwner = 4;

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool IsWindow(IntPtr window);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool IsWindowVisible(IntPtr window);

    [DllImport("user32.dll")]
    internal static extern IntPtr GetParent(IntPtr window);

    [DllImport("user32.dll")]
    internal static extern IntPtr GetWindow(IntPtr window, uint command);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetClassNameW(
        IntPtr window,
        StringBuilder className,
        int maxCount);

    internal static string GetWindowClass(IntPtr window)
    {
        var className = new StringBuilder(256);
        GetClassNameW(window, className, className.Capacity);
        return className.ToString();
    }

    [DllImport("user32.dll")]
    internal static extern uint GetWindowThreadProcessId(IntPtr window, out uint processId);

    [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool SetWindowTextW(IntPtr window, string title);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowTextW(IntPtr window, StringBuilder text, int maxCount);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool RegisterHotKey(IntPtr window, int id, uint modifiers, uint virtualKey);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool UnregisterHotKey(IntPtr window, int id);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool SetForegroundWindow(IntPtr window);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    internal static extern bool DestroyIcon(IntPtr icon);

    internal static string GetTitle(IntPtr window)
    {
        var text = new StringBuilder(512);
        GetWindowTextW(window, text, text.Capacity);
        return text.ToString();
    }
}
