namespace LAB7
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.TextBox textBox1;
		private System.Windows.Forms.TextBox textBox2;
		private System.Windows.Forms.TextBox textBox3;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Button button1;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this.textBox1 = new System.Windows.Forms.TextBox();
			this.textBox2 = new System.Windows.Forms.TextBox();
			this.textBox3 = new System.Windows.Forms.TextBox();
			this.label1 = new System.Windows.Forms.Label();
			this.button1 = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// textBox1
			// 
			this.textBox1.AllowDrop = true;
			this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.textBox1.Location = new System.Drawing.Point(24, 19);
			this.textBox1.Multiline = true;
			this.textBox1.Name = "textBox1";
			this.textBox1.Size = new System.Drawing.Size(125, 89);
			this.textBox1.TabIndex = 1;
			this.textBox1.Text = "Это \r\nкрутая технология \r\n\"Перетащи и кинь\" \r\nDrag & Drop";
			this.textBox1.DragDrop += new System.Windows.Forms.DragEventHandler(this.TextBox1DragDrop);
			this.textBox1.DragEnter += new System.Windows.Forms.DragEventHandler(this.TextBox1DragEnter);
			this.textBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TextBox1MouseDown);
			// 
			// textBox2
			// 
			this.textBox2.AllowDrop = true;
			this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.textBox2.Location = new System.Drawing.Point(229, 19);
			this.textBox2.Multiline = true;
			this.textBox2.Name = "textBox2";
			this.textBox2.Size = new System.Drawing.Size(318, 89);
			this.textBox2.TabIndex = 2;
			this.textBox2.DragDrop += new System.Windows.Forms.DragEventHandler(this.TextBox1DragDrop);
			this.textBox2.DragEnter += new System.Windows.Forms.DragEventHandler(this.TextBox1DragEnter);
			this.textBox2.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TextBox1MouseDown);
			// 
			// textBox3
			// 
			this.textBox3.AllowDrop = true;
			this.textBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.textBox3.Location = new System.Drawing.Point(24, 155);
			this.textBox3.Name = "textBox3";
			this.textBox3.Size = new System.Drawing.Size(523, 21);
			this.textBox3.TabIndex = 3;
			this.textBox3.DragDrop += new System.Windows.Forms.DragEventHandler(this.TextBox1DragDrop);
			this.textBox3.DragEnter += new System.Windows.Forms.DragEventHandler(this.TextBox1DragEnter);
			this.textBox3.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TextBox1MouseDown);
			// 
			// label1
			// 
			this.label1.AllowDrop = true;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(24, 125);
			this.label1.MinimumSize = new System.Drawing.Size(100, 18);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(523, 18);
			this.label1.TabIndex = 4;
			this.label1.Text = "C# - это круто !";
			this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
			this.label1.DragDrop += new System.Windows.Forms.DragEventHandler(this.TextBox1DragDrop);
			this.label1.DragEnter += new System.Windows.Forms.DragEventHandler(this.TextBox1DragEnter);
			this.label1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TextBox1MouseDown);
			// 
			// button1
			// 
			this.button1.AllowDrop = true;
			this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.button1.Location = new System.Drawing.Point(24, 195);
			this.button1.Name = "button1";
			this.button1.Size = new System.Drawing.Size(523, 37);
			this.button1.TabIndex = 0;
			this.button1.Text = "Выход";
			this.button1.UseVisualStyleBackColor = true;
			this.button1.Click += new System.EventHandler(this.Button1Click);
			this.button1.DragDrop += new System.Windows.Forms.DragEventHandler(this.TextBox1DragDrop);
			this.button1.DragEnter += new System.Windows.Forms.DragEventHandler(this.TextBox1DragEnter);
			this.button1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.TextBox1MouseDown);
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(578, 251);
			this.Controls.Add(this.button1);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.textBox3);
			this.Controls.Add(this.textBox2);
			this.Controls.Add(this.textBox1);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MaximumSize = new System.Drawing.Size(586, 277);
			this.MinimumSize = new System.Drawing.Size(586, 277);
			this.Name = "MainForm";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Технология Drag & Drop";
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
