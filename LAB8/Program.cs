using System;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace LAB8
{
	internal sealed class Program
	{
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern int AllocConsole();
		[DllImport("kernel32.dll", SetLastError = true)]
		internal static extern int FreeConsole();
		
		[STAThread]
		private static void Main(string[] args)
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			Application.Run(new MainForm());
		}
	}
}
