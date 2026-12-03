
using System;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace HashFunctionForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            label3.Text = "Очікування виконання...";

            checkBox3.Checked = true;

            textBox2.ReadOnly = true;
            textBox3.ReadOnly = true;

            button1.Click -= button1_Click;
            button2.Click -= button2_Click;
            button3.Click -= button3_Click;

            button1.Click += button1_Click;
            button2.Click += button2_Click;
            button3.Click += button3_Click;
        }

        private void button1_Click(object? sender, EventArgs e)
        {
            if (checkBox5.Checked == true)
            {
                FindCollision();
            }

            else
            {
                CalculateHash();
            }
        }

        private void button2_Click(object? sender, EventArgs e)
        {
            SelectFile();
        }

        private void button3_Click(object? sender, EventArgs e)
        {
            CheckIntegrity();
        }

        int GetHashSize()
        {
            int mode = 0;
            int size = 0;

            if (checkBox1.Checked == true)
            {
                mode++;
                size = 2;
            }

            if (checkBox2.Checked == true)
            {
                mode++;
                size = 4;
            }

            if (checkBox3.Checked == true)
            {
                mode++;
                size = 8;
            }

            if (mode != 1)
            {
                MessageBox.Show(
                    "Оберіть лише один розмір хешу.");

                return 0;
            }

            return size;
        }

        void SelectFile()
        {
            using (OpenFileDialog openFile = new OpenFileDialog())
            {
                openFile.Title = "Оберіть файл";

                openFile.Filter =
                    "Усі файли (*.*)|*.*|" +
                    "Документи Word (*.docx)|*.docx|" +
                    "Вихідний код (*.cs)|*.cs|" +
                    "Зображення (*.png;*.jpg)|*.png;*.jpg|" +
                    "Текстові файли (*.txt)|*.txt";

                openFile.CheckFileExists = true;

                if (openFile.ShowDialog() == DialogResult.OK)
                {
                    textBox1.Text = openFile.FileName;

                    checkBox4.Checked = true;

                    label3.Text = "Файл успішно обрано.";
                }
            }
        }

        byte[] GetData()
        {
            string text = textBox1.Text;

            if (string.IsNullOrWhiteSpace(text))
            {
                throw new ArgumentException(
                    "Введіть текст або оберіть файл.");
            }

            if (checkBox4.Checked == true)
            {
                if (File.Exists(text) == false)
                {
                    throw new FileNotFoundException(
                        "Обраний файл не знайдено.");
                }

                return File.ReadAllBytes(text);
            }

            return Encoding.UTF8.GetBytes(text);
        }

        int HashFunction(byte[] data, int size)
        {
            uint hash = 2166136261;

            unchecked
            {
                for (int i = 0; i < data.Length; i++)
                {
                    hash = hash ^ data[i];

                    hash = hash * 16777619;

                    hash = (hash << 5) | (hash >> 27);
                }

                hash = hash ^ (hash >> 16);

                hash = hash * 0x85EBCA6B;

                hash = hash ^ (hash >> 13);

                hash = hash * 0xC2B2AE35;

                hash = hash ^ (hash >> 16);
            }

            uint mask = (1u << size) - 1;

            return (int)(hash & mask);
        }

        string ConvertHash(int hash, int size)
        {
            return Convert.ToString(hash, 2)
                .PadLeft(size, '0');
        }

        void CalculateHash()
        {
            int size = GetHashSize();

            if (size == 0)
            {
                return;
            }

            try
            {
                byte[] data = GetData();

                int hash = HashFunction(data, size);

                textBox2.Text = ConvertHash(hash, size);

                textBox3.Clear();

                label3.Text = "Хеш успішно обчислено.";
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                label3.Text = "Помилка обчислення хешу.";
            }
        }

        void CheckIntegrity()
        {
            int size = GetHashSize();

            if (size == 0)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show(
                    "Спочатку обчисліть початковий хеш.");

                return;
            }

            if (textBox2.Text.Length != size)
            {
                MessageBox.Show(
                    "Оберіть початковий розмір хешу.");

                return;
            }

            try
            {
                byte[] data = GetData();

                int hash = HashFunction(data, size);

                textBox3.Text = ConvertHash(hash, size);

                if (textBox2.Text == textBox3.Text)
                {
                    label3.Text =
                        "Хеш-значення збігаються.";
                }

                else
                {
                    int difference = 0;

                    for (int i = 0; i < size; i++)
                    {
                        if (textBox2.Text[i] != textBox3.Text[i])
                        {
                            difference++;
                        }
                    }

                    double percent =
                        difference * 100.0 / size;

                    label3.Text =
                        "Цілісність порушено. Зміна: "
                        + percent.ToString("F2") + "%";
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                label3.Text = "Помилка перевірки.";
            }
        }

        void FindCollision()
        {
            int size = GetHashSize();

            if (size == 0)
            {
                return;
            }

            try
            {
                byte[] data = GetData();

                int originalHash = HashFunction(data, size);

                textBox2.Text =
                    ConvertHash(originalHash, size);

                string originalText =
                    "Навчальний приклад";

                for (int i = 0; i < 100000; i++)
                {
                    string candidate =
                        originalText + " " + i;

                    byte[] candidateData =
                        Encoding.UTF8.GetBytes(candidate);

                    if (Convert.ToBase64String(data) ==
                        Convert.ToBase64String(candidateData))
                    {
                        continue;
                    }

                    int newHash =
                        HashFunction(candidateData, size);

                    if (originalHash == newHash)
                    {
                        textBox3.Text =
                            ConvertHash(newHash, size);

                        label3.Text = "Колізію знайдено.";

                        MessageBox.Show(
                            "Знайдений текст: " + candidate +
                            "\nХеш: " + textBox3.Text +
                            "\nКількість спроб: " + (i + 1));

                        return;
                    }
                }

                label3.Text = "Колізію не знайдено.";
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

                label3.Text = "Помилка пошуку колізії.";
            }
        }
    }
}
