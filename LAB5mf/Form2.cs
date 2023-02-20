using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB5mf
{
	public partial class Form2 : Form
	{
		MainForm mainForm;
		
		public Form2()
		{
			InitializeComponent();
		}
		
		public Form2(MainForm mainForm)
			: this()
		{
			this.mainForm = mainForm;
		}
		
		void Button2_BackClick(object sender, EventArgs e)
		{
			this.Hide();
			mainForm.Show();
		}
		
		void Button2_NextClick(object sender, EventArgs e)
		{
			this.Hide();
			Form3 form3 = new Form3(this);
			form3.Show();			
		}
		
		
		void Form2FormClosing(object sender, FormClosingEventArgs e)
		{
			Application.Exit();
		}
		
		void ListBox1SelectedValueChanged(object sender, EventArgs e)
		{
			label2.Text = "Выбран(-а): " + listBox1.SelectedItem.ToString();
			MySingleton.getInstance().setForm2_listBox1(listBox1.SelectedItem.ToString());
		}
		
		void Form2Load(object sender, EventArgs e)
		{
			listBox1.SelectedIndex = 0;
		}
	}
}
