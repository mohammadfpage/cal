namespace cal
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
            textBox1 = new TextBox();
            button21 = new Button();
            button22 = new Button();
            button23 = new Button();
            button24 = new Button();
            button25 = new Button();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            button7 = new Button();
            button8 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            button12 = new Button();
            button13 = new Button();
            button14 = new Button();
            button15 = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Consolas", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.Location = new Point(1, 12);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(540, 94);
            textBox1.TabIndex = 0;
            textBox1.Text = "0";
            textBox1.TextAlign = HorizontalAlignment.Center;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // button21
            // 
            button21.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button21.Location = new Point(426, 416);
            button21.Name = "button21";
            button21.Size = new Size(102, 87);
            button21.TabIndex = 25;
            button21.Text = "DEL";
            button21.UseVisualStyleBackColor = true;
            button21.Click += button21_Click;
            // 
            // button22
            // 
            button22.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button22.Location = new Point(316, 416);
            button22.Name = "button22";
            button22.Size = new Size(102, 87);
            button22.TabIndex = 24;
            button22.Text = "/";
            button22.UseVisualStyleBackColor = true;
            button22.Click += button22_Click;
            // 
            // button23
            // 
            button23.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button23.Location = new Point(215, 416);
            button23.Name = "button23";
            button23.Size = new Size(102, 87);
            button23.TabIndex = 23;
            button23.Text = "=";
            button23.UseVisualStyleBackColor = true;
            button23.Click += button23_Click;
            // 
            // button24
            // 
            button24.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button24.Location = new Point(114, 416);
            button24.Name = "button24";
            button24.Size = new Size(102, 87);
            button24.TabIndex = 22;
            button24.Text = ".";
            button24.UseVisualStyleBackColor = true;
            button24.Click += button24_Click;
            // 
            // button25
            // 
            button25.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button25.Location = new Point(13, 416);
            button25.Name = "button25";
            button25.Size = new Size(102, 87);
            button25.TabIndex = 21;
            button25.Text = "0";
            button25.UseVisualStyleBackColor = true;
            button25.Click += Numbers;
            // 
            // button1
            // 
            button1.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button1.Location = new Point(426, 323);
            button1.Name = "button1";
            button1.Size = new Size(102, 87);
            button1.TabIndex = 30;
            button1.Text = "%";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button2.Location = new Point(316, 323);
            button2.Name = "button2";
            button2.Size = new Size(102, 87);
            button2.TabIndex = 29;
            button2.Text = "*";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click_1;
            // 
            // button3
            // 
            button3.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button3.Location = new Point(215, 323);
            button3.Name = "button3";
            button3.Size = new Size(102, 87);
            button3.TabIndex = 28;
            button3.Text = "3";
            button3.UseVisualStyleBackColor = true;
            button3.Click += Numbers;
            // 
            // button4
            // 
            button4.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button4.Location = new Point(114, 323);
            button4.Name = "button4";
            button4.Size = new Size(102, 87);
            button4.TabIndex = 27;
            button4.Text = "2";
            button4.UseVisualStyleBackColor = true;
            button4.Click += Numbers;
            // 
            // button5
            // 
            button5.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button5.Location = new Point(13, 323);
            button5.Name = "button5";
            button5.Size = new Size(102, 87);
            button5.TabIndex = 26;
            button5.Text = "1";
            button5.UseVisualStyleBackColor = true;
            button5.Click += Numbers;
            // 
            // button6
            // 
            button6.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button6.Location = new Point(426, 230);
            button6.Name = "button6";
            button6.Size = new Size(102, 87);
            button6.TabIndex = 35;
            button6.Text = "CE";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // button7
            // 
            button7.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button7.Location = new Point(316, 230);
            button7.Name = "button7";
            button7.Size = new Size(102, 87);
            button7.TabIndex = 34;
            button7.Text = "-";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // button8
            // 
            button8.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button8.Location = new Point(215, 230);
            button8.Name = "button8";
            button8.Size = new Size(102, 87);
            button8.TabIndex = 33;
            button8.Text = "6";
            button8.UseVisualStyleBackColor = true;
            button8.Click += Numbers;
            // 
            // button9
            // 
            button9.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button9.Location = new Point(114, 230);
            button9.Name = "button9";
            button9.Size = new Size(102, 87);
            button9.TabIndex = 32;
            button9.Text = "5";
            button9.UseVisualStyleBackColor = true;
            button9.Click += Numbers;
            // 
            // button10
            // 
            button10.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button10.Location = new Point(13, 230);
            button10.Name = "button10";
            button10.Size = new Size(102, 87);
            button10.TabIndex = 31;
            button10.Text = "4";
            button10.UseVisualStyleBackColor = true;
            button10.Click += Numbers;
            // 
            // button11
            // 
            button11.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button11.Location = new Point(426, 137);
            button11.Name = "button11";
            button11.Size = new Size(102, 87);
            button11.TabIndex = 40;
            button11.Text = "C";
            button11.UseVisualStyleBackColor = true;
            button11.Click += button11_Click;
            // 
            // button12
            // 
            button12.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button12.Location = new Point(316, 137);
            button12.Name = "button12";
            button12.Size = new Size(102, 87);
            button12.TabIndex = 39;
            button12.Text = "+";
            button12.UseVisualStyleBackColor = true;
            button12.Click += button12_Click;
            // 
            // button13
            // 
            button13.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button13.Location = new Point(215, 137);
            button13.Name = "button13";
            button13.Size = new Size(102, 87);
            button13.TabIndex = 38;
            button13.Text = "9";
            button13.UseVisualStyleBackColor = true;
            button13.Click += Numbers;
            // 
            // button14
            // 
            button14.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button14.Location = new Point(114, 137);
            button14.Name = "button14";
            button14.Size = new Size(102, 87);
            button14.TabIndex = 37;
            button14.Text = "8";
            button14.UseVisualStyleBackColor = true;
            button14.Click += Numbers;
            // 
            // button15
            // 
            button15.Font = new Font("Consolas", 13.8F, FontStyle.Bold);
            button15.Location = new Point(13, 137);
            button15.Name = "button15";
            button15.Size = new Size(102, 87);
            button15.TabIndex = 36;
            button15.Text = "7";
            button15.UseVisualStyleBackColor = true;
            button15.Click += Numbers;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(244, 114);
            label1.Name = "label1";
            label1.Size = new Size(50, 20);
            label1.TabIndex = 41;
            label1.Text = "label1";
            label1.Visible = false;
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(537, 507);
            Controls.Add(label1);
            Controls.Add(button11);
            Controls.Add(button12);
            Controls.Add(button13);
            Controls.Add(button14);
            Controls.Add(button15);
            Controls.Add(button6);
            Controls.Add(button7);
            Controls.Add(button8);
            Controls.Add(button9);
            Controls.Add(button10);
            Controls.Add(button1);
            Controls.Add(button2);
            Controls.Add(button3);
            Controls.Add(button4);
            Controls.Add(button5);
            Controls.Add(button21);
            Controls.Add(button22);
            Controls.Add(button23);
            Controls.Add(button24);
            Controls.Add(button25);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private Button button21;
        private Button button22;
        private Button button23;
        private Button button24;
        private Button button25;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Button button5;
        private Button button6;
        private Button button7;
        private Button button8;
        private Button button9;
        private Button button10;
        private Button button11;
        private Button button12;
        private Button button13;
        private Button button14;
        private Button button15;
        private Label label1;
    }
}
