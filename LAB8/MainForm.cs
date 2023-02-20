using System;
using System.Windows.Forms;

namespace LAB8
{
    public partial class MainForm : Form
    {
        public const string FILE_NAME = "Settings.ini"; // Имя файла настроек

        public MainForm()
        {
            InitializeComponent();
        }

        // Запись данных из компонент в ini-файл при закрытии формы
        void MainFormFormClosing(object sender, FormClosingEventArgs e)
        {
            if (checkBox2.Checked)
            {
                new IniFile(FILE_NAME).DeleteFile();
            }
            else
            {
                IniFile MyIni = new IniFile(FILE_NAME);
                MyIni.WriteKey("Text", textBox1.Text, "textBox1");
                MyIni.WriteKey("Checked", checkBox1.Checked.ToString(), "checkBox1");
                MyIni.WriteKey("Length", richTextBox1.Lines.Length.ToString(), "richTextBox1");
                for (int i = 0; i < richTextBox1.Lines.Length; i++)
                {
                    MyIni.WriteKey("Lines_" + i.ToString(), richTextBox1.Lines[i], "richTextBox1");
                }
            }
        }

        // Чтение и восстановление данных из ini-файла при загрузке формы
        void MainFormLoad(object sender, EventArgs e)
        {
            Console.WriteLine("Этот язык подобен Java");
            var MyIni = new IniFile(FILE_NAME);
            if (MyIni.KeyExists("Text", "textBox1"))
            {
                textBox1.Text = MyIni.ReadKey("Text", "textBox1");
            }
            if (MyIni.KeyExists("Checked", "checkBox1"))
            {
                try
                {
                    checkBox1.Checked = Convert.ToBoolean(MyIni.ReadKey("Checked", "checkBox1"));
                }
                catch (Exception) { }
            }
            if (MyIni.KeyExists("Length", "richTextBox1"))
            {
                try
                {
                    int count = Convert.ToInt32(MyIni.ReadKey("Length", "richTextBox1"));
                    richTextBox1.Clear();
                    for (int i = 0; i < count; i++)
                    {
                        richTextBox1.AppendText(MyIni.ReadKey("Lines_" + i.ToString(), "richTextBox1"));
                        if (i < count - 1)
                        {
                            richTextBox1.AppendText(Environment.NewLine);
                        }
                    }
                }
                catch (Exception) { }
            }
        }
    }
}
