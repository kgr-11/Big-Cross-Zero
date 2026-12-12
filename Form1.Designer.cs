namespace Big_CrossZero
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
            groupBox1 = new GroupBox();
            pictureBox_place = new PictureBox();
            groupBox2 = new GroupBox();
            numericUpDown_lenWinLine = new NumericUpDown();
            label3 = new Label();
            numericUpDown_M = new NumericUpDown();
            label2 = new Label();
            numericUpDown_N = new NumericUpDown();
            label1 = new Label();
            groupBox3 = new GroupBox();
            button_reset = new Button();
            button_start = new Button();
            groupBox4 = new GroupBox();
            radioButton_vsBot = new RadioButton();
            radioButton_1vs1 = new RadioButton();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox_place).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_lenWinLine).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_M).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_N).BeginInit();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(pictureBox_place);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1012, 935);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Игровое поле";
            // 
            // pictureBox_place
            // 
            pictureBox_place.Location = new Point(6, 26);
            pictureBox_place.Name = "pictureBox_place";
            pictureBox_place.Size = new Size(1000, 900);
            pictureBox_place.TabIndex = 0;
            pictureBox_place.TabStop = false;
            pictureBox_place.Paint += pictureBox_place_Paint;
            pictureBox_place.MouseClick += pictureBox_place_MouseClick;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(numericUpDown_lenWinLine);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(numericUpDown_M);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(numericUpDown_N);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(1030, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(447, 135);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Параметры игры";
            // 
            // numericUpDown_lenWinLine
            // 
            numericUpDown_lenWinLine.Font = new Font("Times New Roman", 13.8F);
            numericUpDown_lenWinLine.Location = new Point(271, 88);
            numericUpDown_lenWinLine.Maximum = new decimal(new int[] { 4000, 0, 0, 0 });
            numericUpDown_lenWinLine.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            numericUpDown_lenWinLine.Name = "numericUpDown_lenWinLine";
            numericUpDown_lenWinLine.Size = new Size(163, 34);
            numericUpDown_lenWinLine.TabIndex = 9;
            numericUpDown_lenWinLine.TextAlign = HorizontalAlignment.Center;
            numericUpDown_lenWinLine.UpDownAlign = LeftRightAlignment.Left;
            numericUpDown_lenWinLine.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 13.8F);
            label3.Location = new Point(15, 90);
            label3.Name = "label3";
            label3.Size = new Size(250, 26);
            label3.TabIndex = 8;
            label3.Text = "Длина победной линии: ";
            // 
            // numericUpDown_M
            // 
            numericUpDown_M.Font = new Font("Times New Roman", 13.8F);
            numericUpDown_M.Location = new Point(322, 35);
            numericUpDown_M.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDown_M.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            numericUpDown_M.Name = "numericUpDown_M";
            numericUpDown_M.Size = new Size(112, 34);
            numericUpDown_M.TabIndex = 7;
            numericUpDown_M.TextAlign = HorizontalAlignment.Center;
            numericUpDown_M.Value = new decimal(new int[] { 10, 0, 0, 0 });
            numericUpDown_M.ValueChanged += numericUpDown_M_ValueChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 13.8F);
            label2.Location = new Point(278, 37);
            label2.Name = "label2";
            label2.Size = new Size(38, 26);
            label2.TabIndex = 6;
            label2.Text = "✖";
            // 
            // numericUpDown_N
            // 
            numericUpDown_N.Font = new Font("Times New Roman", 13.8F);
            numericUpDown_N.Location = new Point(160, 35);
            numericUpDown_N.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericUpDown_N.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            numericUpDown_N.Name = "numericUpDown_N";
            numericUpDown_N.Size = new Size(112, 34);
            numericUpDown_N.TabIndex = 5;
            numericUpDown_N.TextAlign = HorizontalAlignment.Center;
            numericUpDown_N.UpDownAlign = LeftRightAlignment.Left;
            numericUpDown_N.Value = new decimal(new int[] { 10, 0, 0, 0 });
            numericUpDown_N.ValueChanged += numericUpDown_N_ValueChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 13.8F);
            label1.Location = new Point(15, 37);
            label1.Name = "label1";
            label1.Size = new Size(139, 26);
            label1.TabIndex = 4;
            label1.Text = "Размер поля:";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(button_reset);
            groupBox3.Controls.Add(button_start);
            groupBox3.Location = new Point(1030, 284);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(447, 307);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Элементы управления";
            // 
            // button_reset
            // 
            button_reset.Font = new Font("Times New Roman", 13.8F);
            button_reset.Location = new Point(6, 170);
            button_reset.Name = "button_reset";
            button_reset.Size = new Size(435, 129);
            button_reset.TabIndex = 1;
            button_reset.Text = "Сброс";
            button_reset.UseVisualStyleBackColor = true;
            button_reset.Click += button_reset_Click;
            // 
            // button_start
            // 
            button_start.Font = new Font("Times New Roman", 13.8F);
            button_start.Location = new Point(6, 35);
            button_start.Name = "button_start";
            button_start.Size = new Size(435, 129);
            button_start.TabIndex = 0;
            button_start.Text = "Начать игру";
            button_start.UseVisualStyleBackColor = true;
            button_start.Click += button_start_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(radioButton_vsBot);
            groupBox4.Controls.Add(radioButton_1vs1);
            groupBox4.Location = new Point(1030, 153);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(447, 125);
            groupBox4.TabIndex = 4;
            groupBox4.TabStop = false;
            groupBox4.Text = "Режим игры";
            // 
            // radioButton_vsBot
            // 
            radioButton_vsBot.AutoSize = true;
            radioButton_vsBot.Font = new Font("Times New Roman", 13.8F);
            radioButton_vsBot.Location = new Point(15, 83);
            radioButton_vsBot.Name = "radioButton_vsBot";
            radioButton_vsBot.Size = new Size(226, 30);
            radioButton_vsBot.TabIndex = 1;
            radioButton_vsBot.TabStop = true;
            radioButton_vsBot.Text = "против компьютера";
            radioButton_vsBot.UseVisualStyleBackColor = true;
            // 
            // radioButton_1vs1
            // 
            radioButton_1vs1.AutoSize = true;
            radioButton_1vs1.Font = new Font("Times New Roman", 13.8F);
            radioButton_1vs1.Location = new Point(15, 38);
            radioButton_1vs1.Name = "radioButton_1vs1";
            radioButton_1vs1.Size = new Size(89, 30);
            radioButton_1vs1.TabIndex = 0;
            radioButton_1vs1.TabStop = true;
            radioButton_1vs1.Text = "1 на 1";
            radioButton_1vs1.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1491, 954);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Большие крестики-нолики";
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox_place).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_lenWinLine).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_M).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_N).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private PictureBox pictureBox_place;
        private GroupBox groupBox2;
        private Label label3;
        private NumericUpDown numericUpDown_M;
        private Label label2;
        private NumericUpDown numericUpDown_N;
        private Label label1;
        private NumericUpDown numericUpDown_lenWinLine;
        private GroupBox groupBox3;
        private Button button_start;
        private GroupBox groupBox4;
        private RadioButton radioButton_vsBot;
        private RadioButton radioButton_1vs1;
        private Button button_reset;
    }
}
