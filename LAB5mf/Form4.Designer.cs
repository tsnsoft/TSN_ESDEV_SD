namespace LAB5mf
{
	partial class Form4
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Button button4_Back;
		private System.Windows.Forms.Button button4_Next;
		private System.Windows.Forms.DataGridView dataGridView1;
		private System.Windows.Forms.Label label_Info;
		private System.Windows.Forms.PictureBox pictureBox1;
		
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form4));
			this.button4_Back = new System.Windows.Forms.Button();
			this.button4_Next = new System.Windows.Forms.Button();
			this.dataGridView1 = new System.Windows.Forms.DataGridView();
			this.label_Info = new System.Windows.Forms.Label();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// button4_Back
			// 
			this.button4_Back.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.button4_Back.Location = new System.Drawing.Point(12, 270);
			this.button4_Back.Name = "button4_Back";
			this.button4_Back.Size = new System.Drawing.Size(96, 40);
			this.button4_Back.TabIndex = 0;
			this.button4_Back.Text = "Назад";
			this.button4_Back.UseVisualStyleBackColor = true;
			this.button4_Back.Click += new System.EventHandler(this.Button4_BackClick);
			// 
			// button4_Next
			// 
			this.button4_Next.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.button4_Next.Location = new System.Drawing.Point(356, 270);
			this.button4_Next.Name = "button4_Next";
			this.button4_Next.Size = new System.Drawing.Size(96, 40);
			this.button4_Next.TabIndex = 1;
			this.button4_Next.Text = "Далее";
			this.button4_Next.UseVisualStyleBackColor = true;
			this.button4_Next.Click += new System.EventHandler(this.Button4_NextClick);
			// 
			// dataGridView1
			// 
			this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dataGridView1.Location = new System.Drawing.Point(12, 12);
			this.dataGridView1.Name = "dataGridView1";
			this.dataGridView1.ReadOnly = true;
			this.dataGridView1.Size = new System.Drawing.Size(440, 221);
			this.dataGridView1.TabIndex = 2;
			this.dataGridView1.Click += new System.EventHandler(this.DataGridView1Click);
			// 
			// label_Info
			// 
			this.label_Info.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
			this.label_Info.Location = new System.Drawing.Point(12, 236);
			this.label_Info.Name = "label_Info";
			this.label_Info.Size = new System.Drawing.Size(440, 31);
			this.label_Info.TabIndex = 3;
			// 
			// pictureBox1
			// 
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.Location = new System.Drawing.Point(211, 269);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(41, 40);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 4;
			this.pictureBox1.TabStop = false;
			// 
			// Form4
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(464, 321);
			this.Controls.Add(this.pictureBox1);
			this.Controls.Add(this.label_Info);
			this.Controls.Add(this.dataGridView1);
			this.Controls.Add(this.button4_Next);
			this.Controls.Add(this.button4_Back);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.MaximizeBox = false;
			this.MaximumSize = new System.Drawing.Size(480, 360);
			this.MinimumSize = new System.Drawing.Size(480, 360);
			this.Name = "Form4";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Окно 4";
			this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form4FormClosing);
			this.Load += new System.EventHandler(this.Form4Load);
			((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);

		}
	}
}
