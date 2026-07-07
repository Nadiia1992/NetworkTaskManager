namespace WinForms_Server_TaskManager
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
            button1 = new Button();
            label1 = new Label();
            textBox1 = new TextBox();
            button2 = new Button();
            button3 = new Button();
            label2 = new Label();
            listBox1 = new ListBox();
            label3 = new Label();
            textBox2 = new TextBox();
            button4 = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.BackColor = SystemColors.ActiveCaption;
            button1.ImageAlign = ContentAlignment.BottomLeft;
            button1.Location = new Point(12, 12);
            button1.Name = "button1";
            button1.Size = new Size(205, 53);
            button1.TabIndex = 0;
            button1.Text = "З'єднання з сервером";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(239, 12);
            label1.Name = "label1";
            label1.Size = new Size(86, 20);
            label1.TabIndex = 1;
            label1.Text = "IP - адреса:";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(239, 35);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(184, 27);
            textBox1.TabIndex = 2;
            // 
            // button2
            // 
            button2.Location = new Point(12, 84);
            button2.Name = "button2";
            button2.Size = new Size(411, 31);
            button2.TabIndex = 3;
            button2.Text = "Отримати список процесів";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(12, 121);
            button3.Name = "button3";
            button3.Size = new Size(411, 28);
            button3.TabIndex = 5;
            button3.Text = "Завершити процес";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(150, 164);
            label2.Name = "label2";
            label2.Size = new Size(129, 20);
            label2.TabIndex = 6;
            label2.Text = "Активні процеси:";
            label2.Click += label2_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(12, 187);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(411, 264);
            listBox1.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 467);
            label3.Name = "label3";
            label3.Size = new Size(209, 20);
            label3.TabIndex = 8;
            label3.Text = "Шлях до програми (процес):";
            label3.Click += label3_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(12, 499);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(411, 27);
            textBox2.TabIndex = 9;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // button4
            // 
            button4.Location = new Point(12, 532);
            button4.Name = "button4";
            button4.Size = new Size(411, 29);
            button4.TabIndex = 10;
            button4.Text = "Створити новий процес";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(435, 573);
            Controls.Add(button4);
            Controls.Add(textBox2);
            Controls.Add(label3);
            Controls.Add(listBox1);
            Controls.Add(label2);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Controls.Add(button1);
            MaximizeBox = false;
            Name = "Form1";
            Text = "Мережевий диспетчер задач";
            FormClosed += Form1_FormClosed;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private TextBox textBox1;
        private Button button2;
        private Button button3;
        private Label label2;
        private ListBox listBox1;
        private Label label3;
        private TextBox textBox2;
        private Button button4;
    }
}
