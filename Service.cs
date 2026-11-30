using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Big_CrossZero
{
    public class Service
    {
        int[,] game_place;

        //индексы отображаемого окна
        int i_window_start;
        int j_window_start;
        int i_window_finish;
        int j_window_finish;

        //на сколько процентов сдвигаем окно в движении с помощью клавиш
        int percentageShiftWindow = 50;
        public Service(int N, int M,int widthControll,int heigthControll) 
        {
            ResetGamePlace(N,M,widthControll, heigthControll);
        }
        public void ResetGamePlace(int N, int M, int widthControll, int heigthControll)
        { 
            game_place = new int[N, M];
            //инициализируем отображаемые индексы
            i_window_start = 0;
            j_window_start = 0;
            i_window_finish = heigthControll / DrawRepository.lenBorder+1;
            if (i_window_finish >= N)
                i_window_finish = N-1;
            j_window_finish = widthControll / DrawRepository.lenBorder+1;
            if (j_window_finish >= M)
                j_window_finish = M-1;
        }

        public void DrawGrid(Graphics g,int widthControll, int heightControll)
        {
            //+1 т.к. столбов в заборе на 1 больше,чем пролетов, пролетов = finish-start
            DrawRepository.DrawGrid(g, i_window_start, i_window_finish+1, j_window_start, j_window_finish+1, widthControll,heightControll);
        }

        //функции движения для клавиш
        public bool MoveLeft(int widthControll, int heightControll)
        {
            return ShiftWindow(widthControll, heightControll, Orientations.Left);
        }
        public bool MoveRight(int widthControll, int heightControll)
        {

            return ShiftWindow(widthControll, heightControll, Orientations.Right);
        }
        public bool MoveUp(int widthControll, int heightControll)
        {
            return ShiftWindow(widthControll, heightControll, Orientations.Top);
        }
        public bool MoveDown(int widthControll, int heightControll)
        {
            return ShiftWindow(widthControll, heightControll, Orientations.Bottom);
        }

        //функция скользящего окна вывода
        //Изменяет две пару индексов: (i_start,i_finish), (j_start, j_finish)
        //принимает размеры выводимой области и направление окна
        private bool ShiftWindow(int widthControll, int heigthControll, Orientations orientation)
        {
            int lenBorder = DrawRepository.lenBorder;
            int N = game_place.GetLength(0);
            int M=game_place.GetLength(1);
            //проверяем, нужно ли вообще двигать окно
            //возможно окно большего размера, чем сам лабиринт
            if (N < (float)heigthControll / lenBorder && M < (float)widthControll / lenBorder)
                return false;//тогда говорим, что окно можно не двигать
            else if ((orientation == Orientations.Left || orientation == Orientations.Right)
                && M < (float)widthControll / lenBorder)//если сдвигаем индекс,а ячеек меньше чем может быть на диспеее, то тоже не сдвигаем
                return false;
            else if ((orientation == Orientations.Top || orientation == Orientations.Bottom)
                && N < (float)heigthControll / lenBorder)
                return false;

            //сколько ячеек помещается строку
            int countColOnDiplay = (widthControll / lenBorder); //чтобы выводилось чуть больше чем есть
            int countRowOnDisplay = (heigthControll / lenBorder); //чтобы выводилось чуть больше чем есть

            //насколько мы сдвигаемся
            int ShiftOnCol = (int)(countColOnDiplay * ((double)percentageShiftWindow / 100.0));
            int ShiftOnRow = (int)(countRowOnDisplay * ((double)percentageShiftWindow / 100.0));

            switch (orientation)
            {
                case Orientations.Right: 
                    {
                        //проверки, чтобы не выйти за пределы
                        if (j_window_finish + ShiftOnCol >= M)
                        {
                            j_window_finish = M - 1;
                            j_window_start = j_window_finish - countColOnDiplay + 2;
                            // +2, +1 оказалось малочтобы был небольшой отспут от края контролла
                        }
                        else
                        {
                            j_window_finish += ShiftOnCol;
                            //j_window_start = j_window_finish - countColOnDiplay - 1;
                            j_window_start = j_window_finish - countColOnDiplay;
                            // -1 один чтобы сетка как будто продолжалась 
                        }
                    }
                    ;break;
                case Orientations.Left:
                    {
                        if (j_window_start - ShiftOnCol < 0)//стартовый индекс не должен стать отрицательным
                            j_window_start = 0;
                        else
                            j_window_start -= ShiftOnCol;
                        j_window_finish = j_window_start + countColOnDiplay + 1;//финишный индекс зависит от стартого
                        // +1 один чтобы сетка как будто продолжалась 
                    }
                    ; break;
                case Orientations.Top:
                    {
                        //проверки, чтобы не выйти за пределы
                        if (i_window_start - ShiftOnRow < 0)//стартовый индекс не должен стать отрицательным
                            i_window_start = 0;
                        else
                            i_window_start -= ShiftOnRow;
                        i_window_finish = i_window_start + countRowOnDisplay + 1;//финишный индекс зависит от стартого
                        //+1 чтобы лабиринт не обрывался, ведь снизу еще что-то есть
                    }
                    ; break;
                case Orientations.Bottom:
                    {
                        if (i_window_finish + ShiftOnRow >= N)//финишный индекс не должен стать по индекс больше последнего эл-та
                        {
                            i_window_finish = N - 1;
                            i_window_start = i_window_finish - countRowOnDisplay + 1;//стартовый зависит от финишного
                                                                                     //чтобы последняя ячейка отобразилась +1 
                                                                                     //чтобы был небольшой отспут от края контролла
                        }
                        else
                        {
                            i_window_finish += ShiftOnRow;
                            i_window_start = i_window_finish - countRowOnDisplay - 1;//стартовый зависит от финишного
                                                                                     //-1 чтобы сетка не обрывалась, ведь дальше еще есть ячейки
                        }
                    }
                    ; break;

            }
            return true;
        }
    }
}
