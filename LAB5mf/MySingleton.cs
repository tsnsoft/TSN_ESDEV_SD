using System;

namespace LAB5mf

{
	public class MySingleton
	{
		private static MySingleton instance;
		
		private string form2_listBox1;		
		private string form3_comboBox1;
		private string form4_dataGridView1;

		
		public void setForm2_listBox1(string s) {
			this.form2_listBox1 = s;
		}
		
		public string getForm2_listBox1() {
			return this.form2_listBox1;
		}
		
		public void setForm3_comboBox1(string s) {
			this.form3_comboBox1 = s;
		}
		
		public string getForm3_comboBox1() {
			return this.form3_comboBox1;
		}
		
		public void setForm4_dataGridView1(string s) {
			this.form4_dataGridView1 = s;
		}
		
		public string getForm4_dataGridView1() {
			return this.form4_dataGridView1;
		}
			
		public static MySingleton getInstance()
		{
			if (instance == null)
				instance = new MySingleton();
			return instance;
		}
	}
}
