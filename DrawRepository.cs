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

        


        //функция расчета координат по пережанным индексам элемента
        private static Point CulculationPoint(int i, int j)
        {
            // j- координата x
            // i- координата y
            return new Point(j * lenBorder, i * lenBorder);
        }

    }
}
