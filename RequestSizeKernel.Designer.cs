namespace Big_CrossZero
{
    partial class RequestSizeKernel
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            numericUpDown_sizeKernel = new NumericUpDown();
            button_enter = new Button();
            ((System.ComponentModel.ISupportInitialize)numericUpDown_sizeKernel).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 13.8F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(197, 26);
            label1.TabIndex = 0;
            label1.Text = "Размер ядра CNN: ";
            // 
            // numericUpDown_sizeKernel
            // 
            numericUpDown_sizeKernel.Font = new Font("Times New Roman", 13.8F);
            numericUpDown_sizeKernel.Location = new Point(215, 7);
            numericUpDown_sizeKernel.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            numericUpDown_sizeKernel.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDown_sizeKernel.Name = "numericUpDown_sizeKernel";
            numericUpDown_sizeKernel.Size = new Size(97, 34);
            numericUpDown_sizeKernel.TabIndex = 1;
            numericUpDown_sizeKernel.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // button_enter
            // 
            button_enter.Font = new Font("Times New Roman", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button_enter.Location = new Point(12, 47);
            button_enter.Name = "button_enter";
            button_enter.Size = new Size(300, 104);
            button_enter.TabIndex = 2;
            button_enter.Text = "Газззз";
            button_enter.UseVisualStyleBackColor = true;
            button_enter.Click += button_enter_Click;
            // 
            // RequestSizeKernel
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(323, 160);
            Controls.Add(button_enter);
            Controls.Add(numericUpDown_sizeKernel);
            Controls.Add(label1);
            Name = "RequestSizeKernel";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Запрос размера ядра сети";
            ((System.ComponentModel.ISupportInitialize)numericUpDown_sizeKernel).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private NumericUpDown numericUpDown_sizeKernel;
        private Button button_enter;
    }
}