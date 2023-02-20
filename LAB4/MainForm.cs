using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace LAB4
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
			
		}
		
		const int TABLE_ROW_COUNT = 7;
		// Количество строк в таблице
		const int TABLE_COLUMN_COUNT = 6;
		// Количество столбцов в таблице
		
		void DataGridViewClick(object sender, EventArgs e)
		{
			try {
				{
					int r = dataGridView1.CurrentCell.RowIndex;
					int c = dataGridView1.CurrentCell.ColumnIndex;
					label_Info.Text = "Элемент: " + dataGridView1.Rows[r].Cells[c].Value.ToString() +
					" (" + r.ToString() + ", " + c.ToString() + ")";
				}
			} catch (Exception) {
				label_Info.Text = "Странная какая-то ошибка!";
			}
		}
		void ButtonExitClick(object sender, EventArgs e)
		{
			this.Close();
		}
		void ButtonRandomClick(object sender, EventArgs e)
		{
			Random rnd = new Random();
			for (int r = 0; r < TABLE_ROW_COUNT; r++) {
				for (int c = 0; c < TABLE_COLUMN_COUNT; c++) {
					dataGridView1.Rows[r].Cells[c].Value = rnd.Next(0, 101);
					dataGridView1.Rows[r].Cells[c].Style.BackColor = Color.White;
				}
			}
		}
		
		void MainFormLoad(object sender, EventArgs e)
		{
			// Добавляем столбцы в таблицу
			for (int c = 0; c < TABLE_COLUMN_COUNT; c++) {
				dataGridView1.Columns.Add(c.ToString(), c.ToString());
			}
			// Убираем заголовок у таблицы
			dataGridView1.ColumnHeadersVisible = false;
			// Добавляем строки в таблицу
			for (int r = 0; r < TABLE_ROW_COUNT - 1; r++) {
				dataGridView1.Rows.Add();
			}
			ButtonRandomClick(null, null);
		}
		
		void LinkLabel1LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{
			Process.Start(new ProcessStartInfo {
				FileName = @"https://github.com/tsnsoft",
				UseShellExecute = true
			});
		}
		
		void ButtonTaskClick(object sender, EventArgs e)
		{
			try {
				int max_row = 0;
				int max_col = 0;
				int min_row = 0;
				int min_col = 0;
				int max = (int)dataGridView1.Rows[0].Cells[0].Value;
				int min = max;
				int k;
				for (int r = 0; r < TABLE_ROW_COUNT; r++) {
					for (int c = 0; c < TABLE_COLUMN_COUNT; c++) {
						k = Convert.ToInt32(dataGridView1.Rows[r].Cells[c].Value);
						dataGridView1.Rows[r].Cells[c].Style.BackColor = Color.White;
						if (k > max) {
							max = k;
							max_row = r;
							max_col = c;
						} else if (k < min) {
							min = k;
							min_row = r;
							min_col = c;
						}
					}
				}
				dataGridView1.Rows[min_row].Cells[min_col].Value = max;
				dataGridView1.Rows[max_row].Cells[max_col].Value = min;
				dataGridView1.Rows[min_row].Cells[min_col].Style.BackColor = Color.Red;
				dataGridView1.Rows[max_row].Cells[max_col].Style.BackColor = Color.Red;

				label_Info.Text = "Максимальный элемент: " + max.ToString() +
				" (" + min_row.ToString() + ", " + min_col.ToString() +
				")" + "\r" +
				"Минимальный элемент: " + min.ToString() +
				" (" + max_row.ToString() + ", " +
				max_col.ToString() + ")";
			} catch (Exception) {
				MessageBox.Show("Кажется у вас проблемные данные в таблице!",
					"Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
	}
}
