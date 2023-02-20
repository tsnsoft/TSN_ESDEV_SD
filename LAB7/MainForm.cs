using System;
using System.Windows.Forms;

namespace LAB7
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}
		
		void TextBox1DragDrop(object sender, DragEventArgs e)
		{
			e.Effect = DragDropEffects.Copy;
			string receivedText = (string)e.Data.GetData(DataFormats.Text);
			if ((receivedText != null) && (receivedText != "") &&
			    (((Control)sender).Text != receivedText)) {
				((Control)sender).Text = receivedText;
			}
		}
		
		void TextBox1DragEnter(object sender, DragEventArgs e)
		{
			if (e.Data.GetDataPresent(DataFormats.Text))
				e.Effect = DragDropEffects.Copy;
			else
				e.Effect = DragDropEffects.None;
		}
		
		void TextBox1MouseDown(object sender, MouseEventArgs e)
		{
			if (!(sender is Button)) {
				string st = ((Control)sender).Text;
				(sender as Control).DoDragDrop(st, DragDropEffects.Copy | DragDropEffects.Move);
			}
		}
		
		void Button1Click(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
