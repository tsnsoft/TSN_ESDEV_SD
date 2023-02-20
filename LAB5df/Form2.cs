using System;
using System.Windows.Forms;

namespace LAB5df
{

	public partial class Form2 : Form
	{
		MainForm mainForm;
		 
		public Form2()
		{
			InitializeComponent();
		}
		
		public Form2(MainForm mainForm): this()
		{
			this.mainForm = mainForm;
			label1.Text = "Итак, вы любите C#? " +
			(mainForm.checkBox1.Checked ? "Да!" : "нет...") + "\n" +
			mainForm.label2.Text;
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			this.Hide();
			mainForm.Show();
		}
		
		void Button2Click(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
		void Form2FormClosed(object sender, FormClosedEventArgs e)
		{
			Button1Click(null, null);
		}
	}
}
