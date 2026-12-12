using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Big_CrossZero
{
    public static class DrawRepository
    {
        public const int lenBorder = 80;//в px

        public static void DrawGrid(Graphics graphic, int index_i_start, int index_i_finish, int index_j_start, int index_j_finish, int widthControll, int heightControll)
        {
            using (Pen penGrid = new Pen(Color.Black, 4f))
            {
                int finish_y = (index_i_finish - index_i_start) * lenBorder<heightControll ? (index_i_finish - index_i_start) * lenBorder : heightControll;
                //рисуем вертикальные линии
                for (int j = index_j_start; j <= index_j_finish;j++)
                {
                    graphic.DrawLine(penGrid, (j - index_j_start) * lenBorder, 0, (j - index_j_start) * lenBorder, finish_y);
                }
                int finish_x = (index_j_finish - index_j_start) * lenBorder < widthControll ? (index_j_finish - index_j_start) * lenBorder : widthControll;
                //рисуем горизонтальные линии
                for (int i = index_i_start; i <= index_i_finish; i++)
                {
                    graphic.DrawLine(penGrid, 0,(i-index_i_start)*lenBorder,finish_x, (i - index_i_start) * lenBorder);
                }
            }
        }
        public static void DrawElement(Graphics g, int[,] game_place, int index_i_start, int index_i_finish, int index_j_start, int index_j_finish, int widthControll, int heightControll)
        {
            int N = index_i_finish + 1 - index_i_start;
            int M = index_j_finish + 1 - index_j_start;
            if(N*lenBorder<heightControll)
                heightControll=N*lenBorder;
            if (M * lenBorder < widthControll)
                widthControll = M * lenBorder;
            using (Pen penCross = new Pen(Color.FromArgb(255, 255, 0, 0), 4.0f))
            using (Pen penZero = new Pen(Color.FromArgb(255, 0, 0, 255), 4.0f))
            {
                for (int i = index_i_start; i <= index_i_finish; i++)
                {
                    for (int j = index_j_start; j <= index_j_finish; j++)
                    {
                        if (game_place[i, j] == 0)
                            continue;
                        int shift = 8;
                        //координаты текущей клетки
                        PointF leftTop = new PointF((float)widthControll / M *j, (float)heightControll / N * i);

                        PointF rightTop = new PointF((float)widthControll/M*(j+1), (float)heightControll / N * i);

                        PointF leftBottom = new PointF((float)widthControll / M * j, (float)heightControll / N * (i+1));


                        PointF rightBottom = new PointF((float)widthControll / M * (j + 1), (float)heightControll / N * (i+1));

                        switch (game_place[i, j])
                        {
                            case -1:
                                {
                                    //рисует нолик
                                    g.DrawEllipse(penZero, leftTop.X + shift, leftTop.Y + shift, (lenBorder - 2 * shift),
                                        (lenBorder - 2 * shift));
                                }
                                ; break;
                            case 1:
                                {
                                    //рисует крестик
                                    g.DrawLine(penCross, leftTop.X + shift, leftTop.Y + shift, rightBottom.X - shift, rightBottom.Y - shift);
                                    g.DrawLine(penCross, rightTop.X - shift, rightTop.Y + shift, leftBottom.X + shift, leftBottom.Y - shift);
                                }
                                ; break;
                        }

                    }
                }
            }
        }

    }
}
