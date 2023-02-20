using System;
using System.Windows.Forms;

namespace LAB3
{
	public partial class MainForm : Form
	{
		public MainForm()
		{
			InitializeComponent();
		}

		void buttonSolutionOnClick(object sender, EventArgs e)
		{
			try {
				double a = Convert.ToDouble(textBoxA.Text);
				double b = Convert.ToDouble(textBoxB.Text);
				double c = Convert.ToDouble(textBoxC.Text);
				double d = b * b - 4 * a * c;
				textBoxDiskriminant.Text = d.ToString();
				try {
					double x1 = (-b + Math.Sqrt(d)) / (2.0 * a);
					double x2 = (-b - Math.Sqrt(d)) / (2.0 * a);
					if (Double.IsNaN(x1) || Double.IsInfinity(x1) || Double.IsNaN(x2) || Double.IsInfinity(x2)) {
						throw new Exception();
					} else {
						textBoxX1.Text = x1.ToString("0.00");
						textBoxX2.Text = x2.ToString("0.00");
					}
				} catch (Exception) {
					textBoxX1.Text = "Нет решения";
					textBoxX2.Text = "Нет решения";
				}
			} catch (Exception) {
				textBoxA.Text = "???";
				textBoxB.Text = "???";
				textBoxC.Text = "???";
				textBoxDiskriminant.Text = "";
				textBoxX1.Text = "???";
				textBoxX2.Text = "???";
			}
		}
	}
}
