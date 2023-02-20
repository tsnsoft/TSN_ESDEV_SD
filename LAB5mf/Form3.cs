using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB5mf
{
	public partial class Form3 : Form
	{
		Form2 form2;
		
		public Form3()
		{
			InitializeComponent();
		}
		
		public Form3(Form2 form2)
			: this()
		{
			this.form2 = form2;
		}
		
		void Button3_NextClick(object sender, EventArgs e)
		{
			this.Hide();
			Form4 form4 = new Form4(this);
			form4.Show();
		}
		
		void Button3_BackClick(object sender, EventArgs e)
		{
			this.Hide();
			form2.Show();
		}
		
		void Form3FormClosing(object sender, FormClosingEventArgs e)
		{
			Application.Exit();
		}
		
		void ComboBox1SelectedIndexChanged(object sender, EventArgs e)
		{
			label1.Text = comboBox1.SelectedItem.ToString();
			MySingleton.getInstance().setForm3_comboBox1(comboBox1.SelectedItem.ToString());
		}
		
		void Form3Load(object sender, EventArgs e)
		{
			comboBox1.SelectedIndex = 0;
		}
	}
}
