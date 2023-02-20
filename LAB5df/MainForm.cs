using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace LAB5df
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();	
			listBox1.SelectedIndex = 0;			
		}
		
		private void checkBox1_CheckedChanged(object sender, EventArgs e)
		{
			if (checkBox1.Checked) {
				comboBox1.Enabled = true;
				if (comboBox1.SelectedIndex == -1) {
					comboBox1.SelectedIndex = 0;
				}
				label1.Visible = true;
				MessageBox.Show("Ну здорово!", "Спасибо");
			} else {
				comboBox1.Enabled = false;
				label1.Visible = false;
				MessageBox.Show("Да, Java рулит!", "Чистая правда");
			}
		}

		private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
		{
			label1.Text = "Итак, вы любите C# " +
			comboBox1.SelectedItem.ToString();
		}

		private void radioButton1_CheckedChanged(object sender, EventArgs e)
		{
			RadioButton radioButton = (RadioButton)sender;
			if (radioButton.Checked) {
				MessageBox.Show("Вы выбрали \"" + radioButton.Text + "\"", "Это ваш выбор?");
			}
		}

		private void Form1_Shown(object sender, EventArgs e)
		{
			radioButton1.Checked = true;
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (checkedListBox1.CheckedItems.Count != 0) {
				string s = "";
				for (int x = 0; x < checkedListBox1.CheckedItems.Count; x++) {
					s = s + (x + 1).ToString() + ") " + checkedListBox1.CheckedItems[x].ToString() + "\n";
				}
				MessageBox.Show(s, "Вы купили:");
			} else {
				MessageBox.Show("у вас нет денег...", "Жаль");
			}
		}

		private void listBox1_SelectedValueChanged(object sender, EventArgs e)
		{
			label2.Text = "Выбран(-а): " + listBox1.SelectedItem.ToString();
		}

		private void button2_Click(object sender, EventArgs e)
		{
			this.Hide();
			Form2 form2 = new Form2(this);
			form2.Show();   
		}

		private void monthCalendar1_DateSelected(object sender, DateRangeEventArgs e)
		{
			label3.Text = "Выбрана дата: " + monthCalendar1.SelectionStart.ToShortDateString();
		}

		private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
		{
			label3.Text = "Выбрано время: " + dateTimePicker1.Value.ToShortTimeString();
		}

		private void tabControl1_Selected(object sender, TabControlEventArgs e)
		{
			switch (tabControl1.SelectedIndex) {
				case 0:
					MessageBox.Show("Вы снова перешли на вкладку 1", "Внимание");
					break;
				case 1:
					dateTimePicker1_ValueChanged(sender, null);
					break;
			}
		}

		private void button3_Click(object sender, EventArgs e)
		{
			Application.Exit();
		}
	}
			
	
}
