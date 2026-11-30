namespace Big_CrossZero
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            radioButton_1vs1.Checked = true;
            numericUpDown_M_ValueChanged(null, null);
            numericUpDown_M_ValueChanged(null, null);
        }

        private void pictureBox_place_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);
        }

        private void numericUpDown_N_ValueChanged(object sender, EventArgs e)
        {
            //если поле изменилось, исправляем максимальную длину победной линии
            decimal val = Math.Min(numericUpDown_N.Value, numericUpDown_M.Value);
            if (val < numericUpDown_lenWinLine.Value)
            {
                numericUpDown_lenWinLine.Value = numericUpDown_lenWinLine.Minimum;
            }
            numericUpDown_lenWinLine.Maximum = val;
            //перерисовываем поле
            pictureBox_place.Invalidate();
        }

        private void numericUpDown_M_ValueChanged(object sender, EventArgs e)
        {
            //если поле изменилось, исправляем максимальную длину победной линии
            decimal val = Math.Min(numericUpDown_N.Value, numericUpDown_M.Value);
            if (val < numericUpDown_lenWinLine.Value)
            {
                numericUpDown_lenWinLine.Value = numericUpDown_lenWinLine.Minimum;
            }
            numericUpDown_lenWinLine.Maximum = val;
            //перерисовываем поле
            pictureBox_place.Invalidate();
        }

        private void button_start_Click(object sender, EventArgs e)
        {
            //замораживаем счетчики изменения параметров во время игры
            numericUpDown_N.Enabled = false;
            numericUpDown_M.Enabled = false;
            numericUpDown_lenWinLine.Enabled = false;
            //замораживаем выбор соперника
            radioButton_1vs1.Enabled = false;
            radioButton_vsBot.Enabled = false;
        }

        private void button_reset_Click(object sender, EventArgs e)
        {
            //размораживаем счетчики изменения параметров во время игры
            numericUpDown_N.Enabled = true;
            numericUpDown_M.Enabled = true;
            numericUpDown_lenWinLine.Enabled = true;
            //размораживаем выбор соперника
            radioButton_1vs1.Enabled = true;
            radioButton_vsBot.Enabled = true;
        }
    }
}
