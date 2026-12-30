using System;
using Eto.Forms;
using Eto.Drawing;

namespace MathSolver
{
	class Program
	{
		[STAThread]
		static void Main(string[] args)
		{
			var app = new Application(Eto.Platform.Detect);
			if (app.Platform.IsWpf)
				app.Theme = Themes.System;
			app.Run(new MainForm());
		}
	}
}
