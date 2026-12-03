namespace HashFunctionForm
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            checkBox1 = new CheckBox();
            checkBox2 = new CheckBox();
            checkBox3 = new CheckBox();
            checkBox4 = new CheckBox();
            checkBox5 = new CheckBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(312, 24);
            label1.TabIndex = 0;
            label1.Text = "Вхідний текст / Шлях до файлу:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            label2.Location = new Point(12, 121);
            label2.Name = "label2";
            label2.Size = new Size(172, 24);
            label2.TabIndex = 1;
            label2.Text = "Початковий хеш:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            label3.Location = new Point(277, 335);
            label3.Name = "label3";
            label3.Size = new Size(246, 24);
            label3.TabIndex = 2;
            label3.Text = "Очікування виконання...";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            label4.Location = new Point(421, 121);
            label4.Name = "label4";
            label4.Size = new Size(167, 24);
            label4.TabIndex = 3;
            label4.Text = "Отриманий хеш:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            label5.Location = new Point(12, 195);
            label5.Name = "label5";
            label5.Size = new Size(130, 24);
            label5.TabIndex = 4;
            label5.Text = "Розмір хешу:";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            textBox1.Location = new Point(12, 36);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(776, 32);
            textBox1.TabIndex = 5;
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            textBox2.Location = new Point(12, 151);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(367, 32);
            textBox2.TabIndex = 6;
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            textBox3.Location = new Point(421, 151);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(367, 32);
            textBox3.TabIndex = 7;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("Times New Roman", 12F);
            checkBox1.Location = new Point(148, 196);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(67, 23);
            checkBox1.TabIndex = 8;
            checkBox1.Text = "2 біти";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            checkBox2.AutoSize = true;
            checkBox2.Font = new Font("Times New Roman", 12F);
            checkBox2.Location = new Point(242, 196);
            checkBox2.Name = "checkBox2";
            checkBox2.Size = new Size(67, 23);
            checkBox2.TabIndex = 9;
            checkBox2.Text = "4 біти";
            checkBox2.UseVisualStyleBackColor = true;
            // 
            // checkBox3
            // 
            checkBox3.AutoSize = true;
            checkBox3.Font = new Font("Times New Roman", 12F);
            checkBox3.Location = new Point(337, 196);
            checkBox3.Name = "checkBox3";
            checkBox3.Size = new Size(69, 23);
            checkBox3.TabIndex = 10;
            checkBox3.Text = "8 бітів";
            checkBox3.UseVisualStyleBackColor = true;
            // 
            // checkBox4
            // 
            checkBox4.AutoSize = true;
            checkBox4.Font = new Font("Times New Roman", 12F);
            checkBox4.Location = new Point(12, 222);
            checkBox4.Name = "checkBox4";
            checkBox4.Size = new Size(140, 23);
            checkBox4.TabIndex = 11;
            checkBox4.Text = "Робота з файлом";
            checkBox4.UseVisualStyleBackColor = true;
            // 
            // checkBox5
            // 
            checkBox5.AutoSize = true;
            checkBox5.Font = new Font("Times New Roman", 12F);
            checkBox5.Location = new Point(675, 222);
            checkBox5.Name = "checkBox5";
            checkBox5.Size = new Size(113, 23);
            checkBox5.TabIndex = 12;
            checkBox5.Text = "\tПошук колізії";
            checkBox5.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            button1.Location = new Point(12, 397);
            button1.Name = "button1";
            button1.Size = new Size(776, 41);
            button1.TabIndex = 13;
            button1.Text = "Виконати";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            button2.Location = new Point(12, 74);
            button2.Name = "button2";
            button2.Size = new Size(776, 34);
            button2.TabIndex = 14;
            button2.Text = "Обрати файл";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Font = new Font("Times New Roman", 15.75F, FontStyle.Bold);
            button3.Location = new Point(262, 274);
            button3.Name = "button3";
            button3.Size = new Size(276, 31);
            button3.TabIndex = 15;
            button3.Text = "Перевірити цілісність";
            button3.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(checkBox5);
            Controls.Add(checkBox4);
            Controls.Add(checkBox3);
            Controls.Add(checkBox2);
            Controls.Add(checkBox1);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private CheckBox checkBox1;
        private CheckBox checkBox2;
        private CheckBox checkBox3;
        private CheckBox checkBox4;
        private CheckBox checkBox5;
        private Button button1;
        private Button button2;
        private Button button3;
    }
}
