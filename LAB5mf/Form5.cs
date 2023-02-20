using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB5mf
{
	public partial class Form5 : Form
	{
		Form4 form4;
		
		public Form5()
		{
			InitializeComponent();
		}
		
		public Form5(Form4 form4)
			: this()
		{
			this.form4 = form4;
		}
		
		
		void Button5_ExitClick(object sender, EventArgs e)
		{
			Application.Exit();
		}
		
		void Button5_BackClick(object sender, EventArgs e)
		{
			this.Hide();
			form4.Show();
		}
		
		void Form5FormClosing(object sender, FormClosingEventArgs e)
		{
			Application.Exit();
		}
		
		void Form5Load(object sender, EventArgs e)
		{
			int row = 3;
			int col = 1;
			
			// Добавляем столбцы в таблицу
			for (int c = 0; c < col; c++) {
				dataGridView1.Columns.Add(c.ToString(), c.ToString());
				dataGridView1.Font = new Font("Arial", 18.5F, GraphicsUnit.Pixel);
			}
			// Убираем заголовок у таблицы
			dataGridView1.ColumnHeadersVisible = false;
			// Добавляем строки в таблицу
			for (int r = 0; r < row - 1; r++) {
				dataGridView1.Rows.Add();
			}
			//////////////////////////////////
			
			dataGridView1.Rows[0].Cells[0].Value = MySingleton.getInstance().getForm2_listBox1();
			dataGridView1.Rows[0].Cells[0].Style.BackColor = Color.White;
			
			dataGridView1.Rows[1].Cells[0].Value = MySingleton.getInstance().getForm3_comboBox1();
			dataGridView1.Rows[1].Cells[0].Style.BackColor = Color.White;
			
			dataGridView1.Rows[2].Cells[0].Value = MySingleton.getInstance().getForm4_dataGridView1();
			dataGridView1.Rows[2].Cells[0].Style.BackColor = Color.White;
		}

	}
}
