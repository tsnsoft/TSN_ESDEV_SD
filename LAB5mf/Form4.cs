using System;
using System.Drawing;
using System.Windows.Forms;

namespace LAB5mf
{
	public partial class Form4 : Form
	{
		Form3 form3;
		
		public Form4()
		{
			InitializeComponent();
		}
		
		public Form4(Form3 form3): this()
		{
			this.form3 = form3;
		}
		
		void Button4_NextClick(object sender, EventArgs e)
		{
			this.Hide();
			Form5 form5 = new Form5(this);
			form5.Show();
		}
		
		void Button4_BackClick(object sender, EventArgs e)
		{
			this.Hide();
			form3.Show();
		}
		
		void Form4FormClosing(object sender, FormClosingEventArgs e)
		{
			Application.Exit();
		}
		
		void Form4Load(object sender, EventArgs e)
		{
			int row = 5;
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
			
			dataGridView1.Rows[0].Cells[0].Value = "Зима";
			dataGridView1.Rows[0].Cells[0].Style.BackColor = Color.White;
			
			dataGridView1.Rows[1].Cells[0].Value = "Весна";
			dataGridView1.Rows[1].Cells[0].Style.BackColor = Color.White;
			
			dataGridView1.Rows[2].Cells[0].Value = "Лето";
			dataGridView1.Rows[2].Cells[0].Style.BackColor = Color.White;
			
			dataGridView1.Rows[3].Cells[0].Value = "Осень";
			dataGridView1.Rows[3].Cells[0].Style.BackColor = Color.White;
			
			dataGridView1.Rows[4].Cells[0].Value = "Не знаю";
			dataGridView1.Rows[4].Cells[0].Style.BackColor = Color.White;
			
			DataGridView1Click(null, null);
		}
		
		void DataGridView1Click(object sender, EventArgs e)
		{
			try {
				{
					int r = dataGridView1.CurrentCell.RowIndex;
					int c = dataGridView1.CurrentCell.ColumnIndex;
					label_Info.Text = "Элемент: " + dataGridView1.Rows[r].Cells[c].Value.ToString();
					MySingleton.getInstance().setForm4_dataGridView1(dataGridView1.Rows[r].Cells[c].Value.ToString());
				}
			} catch (Exception) {
				label_Info.Text = "Странная какая-то ошибка!";
				MySingleton.getInstance().setForm4_dataGridView1(label_Info.Text);
			}
		}
		
	}
}
