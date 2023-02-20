using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LAB5mf
{
	public partial class MainForm : Form
	{
		
		public MainForm()
		{
			InitializeComponent();
		}
		
		void Button1_ExitClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
		void Button1_NextClick(object sender, EventArgs e)
		{
			this.Hide();
			Form2 form2 = new Form2(this);
			form2.Show();
		}
		
	}
}
