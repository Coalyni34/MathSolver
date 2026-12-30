using System;
using Eto;
using Eto.Forms;

namespace MathSolver.UI;

public static class Program
{
    [STAThread]
    public static void Main(string[] args)
    {
#if ETO_WINFORMS
        var platform = Platforms.WinForms;
#elif ETO_GTK
        var platform = Platforms.Gtk;
#elif ETO_MAC
        var platform = Platforms.Mac64;
#else
        throw new PlatformNotSupportedException("ОС не поддерживается.");
#endif
        new Application(platform).Run(new MainForm());
    }
}