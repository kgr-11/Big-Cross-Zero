using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Big_CrossZero
{
    public class Service
    {
        int[,] game_place;
        int lenWinLine;
        Element current_step;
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
        public void Start(int lenWinLine)
        {
            this.lenWinLine = lenWinLine;
            current_step = Element.Cross;
        }
        public void ResetGamePlace(int N, int M, int widthControll, int heigthControll)
        {
            current_step = Element.None;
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
            DrawRepository.DrawElement(g, game_place, i_window_start, i_window_finish, j_window_start, j_window_finish, widthControll, heightControll);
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


        public bool MakeMove(Point cursor,int width, int height,out string result_game)
        {
            // по курсору определяем клетку куда был сделан ход
            DetectionCell(cursor,width,height, out int index_i, out int index_j);
            // проверяем не занята ли клетка
            if (game_place[index_i, index_j] != 0)
            {
                result_game = "";
                return false;
            }
            else 
            {
                //делаем ход
                game_place[index_i, index_j] = current_step == Element.Cross ? 1 : -1;
                //проверка конца игры
                var winner = CheckWinner(out bool res_game);
                if (res_game)
                {
                    result_game = winner == Element.Cross ? "КРЕСТИКИ" : "НОЛИКИ";
                    return true;
                }
                else
                {
                    //переход хода
                    current_step= current_step == Element.Cross ? Element.Zero :Element.Cross;
                    result_game = "";
                    return false;
                }
            }
            // если нет, то делаем ход + проверка конца игры и возвращение соответствующего результат
            // если занята, то просто возвращаем false
        }
        void DetectionCell(Point cursor,int width, int height, out int index_i, out int index_j)
        {
            index_i = -1;
            index_j = -1;
            int N = i_window_finish + 1 - i_window_start;
            int M = j_window_finish + 1 - j_window_start;
            if (N *DrawRepository.lenBorder < height)
                height = N * DrawRepository.lenBorder;
            if (M * DrawRepository.lenBorder < width)
                width = M * DrawRepository.lenBorder;
            for (int i = i_window_start; i <=i_window_finish; i++)
            {
                for (int j = j_window_start; j <= j_window_finish; j++)
                {
                    //координаты текущей клетки
                    PointF leftTop = new PointF((float)width / M * j, (float)height / N * i);
                    PointF rightBottom = new PointF((float)width / M * (j + 1), (float)height / N * (i + 1));

                    if (cursor.X >= leftTop.X && cursor.X <= rightBottom.X)
                        index_j = j;
                    if (cursor.Y >= leftTop.Y && cursor.Y <= rightBottom.Y)
                        index_i = i;
                    if (index_i != -1 && index_j != -1)
                        return;
                }
            }
        
        }
        //функция проверки победителя
        Element CheckWinner(out bool IsFinish)
        {
            bool flag = false;
            //проверка строк
            for (int i = 0; i < game_place.GetLength(0); i++)
            {
                //идем по элементам строки
                for (int j = 0; j < game_place.GetLength(1); j++)
                {
                    int count = 1;
                    if (game_place[i,j]==0)
                        flag = true;
                    if (game_place[i, j] == 0)
                        continue;
                    for (int k = j + 1; k < game_place.GetLength(1); k++)
                    {
                        if (game_place[i, j] == game_place[i, k])
                            count++;
                        if (game_place[i, j] != game_place[i, k] || count == lenWinLine)
                            break;
                    }
                    if (count == lenWinLine)
                    { 
                        IsFinish = true;
                        return game_place[i, j] == 1 ?Element.Cross:Element.Zero;
                    }
                }
            }
            //проверка столбцов
            for (int j = 0; j < game_place.GetLength(1); j++)
            {
                for (int i = 0; i < game_place.GetLength(0); i++)
                {
                    int count = 1;
                    if (game_place[i, j] == 0)
                        continue;
                    for (int k = i + 1; k < game_place.GetLength(0); k++)
                    {
                        if (game_place[i, j] == game_place[k,j])
                            count++;
                        if (game_place[i, j] != game_place[k, j] || count == lenWinLine)
                            break;
                    }
                    if (count == lenWinLine)
                    {
                        IsFinish = true;
                        return game_place[i, j] == 1 ? Element.Cross : Element.Zero;
                    }
                }
            }
            
            //идем по верхней строке
            for (int j = 0; j < game_place.GetLength(1); j++)
            {
                //проверка главных диагоналей
                int index_i = 0, index_j=j;
                //идем по главной диагонали квадрата
                while (index_i< game_place.GetLength(0) && index_j< game_place.GetLength(1))
                {
                    if (game_place[index_i, index_j] == 0)
                        goto metka;
                    int count = 1;
                    int tmp_i = index_i + 1;
                    int tmp_j=index_j + 1;
                    while (tmp_i < game_place.GetLength(0) && tmp_j < game_place.GetLength(1))
                    {
                        if (game_place[tmp_i,tmp_j ] == game_place[index_i, index_j])
                            count++;
                        if (game_place[tmp_i, tmp_j] != game_place[index_i, index_j] || count == lenWinLine)
                            break;
                        tmp_i++;
                        tmp_j++;
                    }
                    if (count == lenWinLine)
                    {
                        IsFinish = true;
                        return game_place[index_i, index_j] == 1 ? Element.Cross : Element.Zero;
                    }
                metka:
                    index_i++;
                    index_j++;
                }
                //проверка побочных диагоналей
                index_i = 0;
                index_j = j;
                //идем по побочной диагонали квадрата
                while (index_j>=0&&index_i< game_place.GetLength(0))
                {
                    if (game_place[index_i, index_j] == 0)
                        goto metka;
                    int count = 1;
                    int tmp_i = index_i + 1;
                    int tmp_j = index_j - 1;
                    while (tmp_j >= 0 && tmp_i < game_place.GetLength(0))
                    {
                        if (game_place[tmp_i, tmp_j] == game_place[index_i, index_j])
                            count++;
                        if (game_place[tmp_i, tmp_j] != game_place[index_i, index_j] || count == lenWinLine)
                            break;
                        tmp_i++;
                        tmp_j--;
                    }
                    if (count == lenWinLine)
                    {
                        IsFinish = true;
                        return game_place[index_i, index_j] == 1 ? Element.Cross : Element.Zero;
                    }
                metka:
                    index_i++;
                    index_j--;
                }
            }
            //идем по левому столбцу
            for (int i = 0; i < game_place.GetLength(0); i++)
            {
                //проверка главных диагоналей
                int index_i = i, index_j = 0;
                //идем по главной диагонали квадрата
                while (index_i < game_place.GetLength(0) && index_j < game_place.GetLength(1))
                {
                    if (game_place[index_i, index_j] == 0)
                        goto metka;
                    int count = 1;
                    int tmp_i = index_i + 1;
                    int tmp_j = index_j + 1;
                    while (tmp_i < game_place.GetLength(0) && tmp_j < game_place.GetLength(1))
                    {
                        if (game_place[tmp_i, tmp_j] == 0)
                            break;
                        if (game_place[tmp_i, tmp_j] == game_place[index_i, index_j])
                            count++;
                        if (game_place[tmp_i, tmp_j] != game_place[index_i, index_j] || count == lenWinLine)
                            break;
                        tmp_i++;
                        tmp_j++;
                    }
                    if (count == lenWinLine)
                    {
                        IsFinish = true;
                        return game_place[index_i, index_j] == 1 ? Element.Cross : Element.Zero;
                    }
                metka:
                    index_i++;
                    index_j++;
                }

                //проверка побочных диагоналей
                index_i = i;
                index_j = game_place.GetLength(1)-1;
                //идем по побочной диагонали квадрата
                while (index_j >= 0 && index_i < game_place.GetLength(0))
                {
                    if (game_place[index_i, index_j] == 0)
                        goto metka;
                    int count = 1;
                    int tmp_i = index_i + 1;
                    int tmp_j = index_j - 1;
                    while (tmp_j >= 0 && tmp_i < game_place.GetLength(0))
                    {
                        if (game_place[tmp_i, tmp_j] == 0)
                            break;
                        if (game_place[tmp_i, tmp_j] == game_place[index_i, index_j])
                            count++;
                        if (game_place[tmp_i, tmp_j] != game_place[index_i, index_j] || count == lenWinLine)
                            break;
                        tmp_i++;
                        tmp_j--;
                    }
                    if (count == lenWinLine)
                    {
                        IsFinish = true;
                        return game_place[index_i, index_j] == 1 ? Element.Cross : Element.Zero;
                    }
                metka:
                    index_i++;
                    index_j--;
                }
            }


            if (flag)//еще есть пустые клетки -> продолжаем играть
            {
                IsFinish = false;
                return Element.None;
            }
            else
            {
                IsFinish = true;
                return Element.None;
            }
        }
    }
}
