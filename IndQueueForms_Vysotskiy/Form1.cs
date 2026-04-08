using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace IndQueueForms_Vysotskiy
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string file = textBox1.Text.Trim();
            if (textBox1.Text == null)
            {
                MessageBox.Show("Введите имя файла");
                return;
            }
            if (!File.Exists(file))
            {
                MessageBox.Show("Файл не существует");
                return;
            }
            try
            {
                string read = File.ReadAllText(file);
                var words = read.Split(new[] { ' ', '\n', '\r', '\t', '.', ','}).Where(a => a.Length > 0);

                Queue<string> low = new Queue<string>();
                Queue<string> up = new Queue<string>();

                var z = words.Where(g => char.IsUpper(g[0]));
                var x = words.Where(g => char.IsLower(g[0]));

                foreach (var h in z)
                {
                    listBig.Items.Add(h);
                }
                foreach (var h in x)
                {
                    listSmall.Items.Add(h);
                }
                label2.Text = $"Файл {file} \nКол-во слов: {words.Count()}";
            }
            catch
            {
                MessageBox.Show("Ошибка");
            }
        }
    }
}
