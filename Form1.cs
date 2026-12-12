using System.Windows.Forms;

namespace Big_CrossZero
{
    public partial class Form1 : Form
    {
        Service service;
        bool IsFinishGame;
        bool IsLearningNetwork;
        public Form1()
        {
            InitializeComponent();
            service = new Service((int)numericUpDown_N.Value, (int)numericUpDown_M.Value, pictureBox_place.Width, pictureBox_place.Height);
            radioButton_1vs1.Checked = true;
            numericUpDown_M_ValueChanged(null, null);
            numericUpDown_M_ValueChanged(null, null);
            //обработчики клавиш для движения по полю
            this.KeyPreview = true;//чтобы контроллы не перехватили управление
            this.KeyDown += Form1_KeyDown;
            IsFinishGame = true;
            button_reset.Enabled = false;
            IsLearningNetwork = false;
        }

        private void pictureBox_place_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            service.DrawGrid(g, pictureBox_place.Width, pictureBox_place.Height);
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
            //изменяем поле
            service.ResetGamePlace((int)numericUpDown_N.Value, (int)numericUpDown_M.Value, pictureBox_place.Width, pictureBox_place.Height);
            //перерисовываем поле
            pictureBox_place.Invalidate();

            //из-за этой кнопки, клавиши перестают реагировать
            this.ActiveControl = null;//снять фокус с кнопки
            this.Focus();//возвращаем фокус форме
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
            //изменяем поле
            service.ResetGamePlace((int)numericUpDown_N.Value, (int)numericUpDown_M.Value, pictureBox_place.Width, pictureBox_place.Height);
            //перерисовываем поле
            pictureBox_place.Invalidate();

            //из-за этой кнопки, клавиши перестают реагировать
            this.ActiveControl = null;//снять фокус с кнопки
            this.Focus();//возвращаем фокус форме
        }

        private void button_start_Click(object sender, EventArgs e)
        {
            if (radioButton_vsBot.Checked&&!IsLearningNetwork)
            { 
                RequestSizeKernel form=new RequestSizeKernel();
                form.ShowDialog();
                int SizeKernel=form.SizeKernel;
                form.Dispose();
                IsLearningNetwork = true;
            }
            service.Start((int)numericUpDown_lenWinLine.Value);//говорим сервисы, что начало игры -> установка текущего хода для крестиков
            IsFinishGame=false;
            //замораживаем счетчики изменения параметров во время игры
            numericUpDown_N.Enabled = false;
            numericUpDown_M.Enabled = false;
            numericUpDown_lenWinLine.Enabled = false;
            //замораживаем выбор соперника
            radioButton_1vs1.Enabled = false;
            radioButton_vsBot.Enabled = false;
            button_start.Enabled = false;
            button_reset.Enabled = true;
            //из-за этой кнопки, клавиши перестают реагировать
            this.ActiveControl = null;//снять фокус с кнопки
            this.Focus();//возвращаем фокус форме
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
            button_start.Enabled = true;
            button_reset.Enabled = false;
            service.ResetGamePlace((int)numericUpDown_N.Value, (int)numericUpDown_M.Value, pictureBox_place.Width, pictureBox_place.Height);
            pictureBox_place.Invalidate();

            //из-за этой кнопки, клавиши перестают реагировать
            this.ActiveControl = null;//снять фокус с кнопки
            this.Focus();//возвращаем фокус форме
        }

        //обработчик события клавиш для движения по игровому полю
        private void Form1_KeyDown(object? sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Left:
                    {
                        if (service.MoveLeft(pictureBox_place.Width, pictureBox_place.Height))
                            pictureBox_place.Invalidate();
                        e.Handled = true;//чтобы до контролла, который в фокусе ничего не дошло
                    }
                ; break;
                case Keys.Right:
                    {
                        if (service.MoveRight(pictureBox_place.Width, pictureBox_place.Height))
                            pictureBox_place.Invalidate();
                        e.Handled = true;//чтобы до контролла, который в фокусе ничего не дошло
                    }
                ; break;
                case Keys.Up:
                    {
                        if (service.MoveUp(pictureBox_place.Width, pictureBox_place.Height))
                            pictureBox_place.Invalidate();
                        e.Handled = true;//чтобы до контролла, который в фокусе ничего не дошло
                    }
                ; break;
                case Keys.Down:
                    {
                        if (service.MoveDown(pictureBox_place.Width, pictureBox_place.Height))
                            pictureBox_place.Invalidate();
                        e.Handled = true;//чтобы до контролла, который в фокусе ничего не дошло
                    }
                ; break;

            }
        }


        // обработчик нажатия на игровое поле - он же возможность делать ходы
        private void pictureBox_place_MouseClick(object sender, MouseEventArgs e)
        {
            if (IsFinishGame)
                return;
            // 1. считываем координаты курсора

            bool result = service.MakeMove(e.Location,pictureBox_place.Width,pictureBox_place.Height, out string result_game);
            if (result)
            {
                IsFinishGame = true;
                MessageBox.Show("Игра закончена!\nПобедили " + result_game, "Внимание!", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            pictureBox_place.Invalidate();
            // 2. отдаем функции: она делает ход в соответсвии чей сейчас ход+ проверяет конец игры + переход хода
            // 3. если функция вернула true игра закончена - побелил тот, чей сейчас ход
        }
        //надо сделать:
        // 2. определение индексов курсора
    }
}
