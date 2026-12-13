using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Big_CrossZero
{
    public class Kernel
    {
        double[][,] mas_kernel;//массив матриц
        int SizeKernel;
        double bias;//смещение всей карты на это число
        public Kernel(int SizeKernel,int depthChannel) 
        {
            this.SizeKernel = SizeKernel;
            mas_kernel = new double[depthChannel][,];
            for (int k = 0; k < depthChannel; k++)
            {
                double[,]weight=new double[SizeKernel, SizeKernel];
                for (int i = 0; i < SizeKernel; i++)
                    for (int j = 0; j < SizeKernel; j++)
                        weight[i, j] = (Random.Shared.NextDouble() * 2 - 1) / 10;//генерируем веса в диапазоне [-0.1,0.1]
                mas_kernel[k]= weight;
            }
            bias = 0;
        }

        // функция получения итоговой карты по всем каналам
        public double[,] SearchExitCard(double[][,] multi_input_channel)
        {
            int H_out = (multi_input_channel[0].GetLength(0) - SizeKernel) + 1;
            int W_out = (multi_input_channel[0].GetLength(1) - SizeKernel) + 1;
            double[,] Map = new double[H_out, W_out];//выходная итоговая карта
            //проходимся по каналам
            for (int k = 0; k < mas_kernel.Length; k++)
            {
                var tmpMap = SearchExitCardForOneChannel(multi_input_channel[k], mas_kernel[k]);//находим карту для 1 канала
                //прибавляем результат k - канала к выходной карте
                for (int i = 0; i < tmpMap.GetLength(0); i++)
                    for (int j = 0; j < tmpMap.GetLength(1); j++)
                        Map[i, j] += tmpMap[i, j];
            }
            //смещаем всю карту на порог
            for (int i = 0; i < Map.GetLength(0); i++)
            {
                for (int j = 0; j < Map.GetLength(1); j++)
                {
                    Map[i, j] += bias;
                }
            }
            return Map;
        }
        //поиск выходной карты для 1 канала
        double[,] SearchExitCardForOneChannel(double[,] input_channel, double[,]kernel)
        {
            int H_out = (input_channel.GetLength(0) - SizeKernel)  + 1;
            int W_out = (input_channel.GetLength(1) - SizeKernel)  + 1;
            double[,]ExitMap=new double[H_out,W_out];//выходная карта
            //функция считающая свертку двух матриц одинакового размера
            Func<double[,], double[,], double> convolution = delegate (double[,] kernel, double[,] data)
            {
                double res = 0;
                for (int i = 0; i < kernel.GetLength(0); i++)
                {
                    for (int j = 0; j < kernel.GetLength(1); j++)
                    {
                        res += kernel[i, j] * data[i, j];
                    }
                }
                return res;
            };
            int index_row = 0;
            //скользим по данным
            for (int i = 0;i<= input_channel.GetLength(0) - SizeKernel; i+=1)
            {
                int index_col = 0;
                for (int j = 0;j<=input_channel.GetLength(1)-SizeKernel; j += 1)
                {
                    //вытаскиваем данные из окна в матрицу
                    double[,] window_data = new double[SizeKernel, SizeKernel];//окно данных
                    for (int ii = 0; ii <SizeKernel; ii++)
                    {
                        for (int jj = 0; jj <SizeKernel; jj++)
                        {
                            window_data[ii, jj] =input_channel[i+ii, j+jj];
                        }
                    }
                    ExitMap[index_row, index_col] = convolution(kernel, window_data);//находим свертку
                    index_col++;
                }
                index_row++;
            }
            return ExitMap;
        }
        public void Backward(double[][,] input, double[,] grad_out, double[][,] grad_input, double learningRate)
        {
            // Обновление bias - смещения
            double biasGrad = 0;
            for (int i = 0; i < grad_out.GetLength(0); i++)
                for (int j = 0; j< grad_out.GetLength(1); j++)
                    biasGrad += grad_out[i, j];
            bias -= learningRate * biasGrad;

            //сохранение старых весов
            double[][,] copy_mas_kernel = new double[mas_kernel.Length][,];
            for (int k = 0; k < mas_kernel.Length; k++)
            {
                double[,] mtx_copy = new double[mas_kernel[k].GetLength(0),mas_kernel[k].GetLength(1)];
                for (int i = 0; i < mas_kernel[k].GetLength(0); i++)
                {
                    for (int j = 0; j < mas_kernel[k].GetLength(1); j++)
                    {
                        mtx_copy[i,j]=mas_kernel[k][i,j];
                    }
                }
                copy_mas_kernel[k] = mtx_copy;
            }

            // 2. Обновление весов и сборка градиента входа
            // Проходим по позициям выхода
            for (int i = 0; i < grad_out.GetLength(0); i++)
            {
                for (int j = 0; j < grad_out.GetLength(1); j++)
                {
                    double gradOutValue = grad_out[i, j];
                    if (gradOutValue == 0) continue; //если градиент 0, ничего не делаем

                    // Проходим по глубине и размерам ядра
                    for (int k = 0; k < mas_kernel.Length; k++)
                    {
                        for (int u = 0; u < mas_kernel[k].GetLength(0); u++)
                        {
                            for (int v = 0; v < mas_kernel[k].GetLength(1); v++)
                            {
                                // Входное значение, на которое смотрел этот вес
                                double inputValue = input[k][i + u, j + v];

                                // Градиент для веса 
                                double weightGrad = gradOutValue * inputValue;
                                mas_kernel[k][u,v] -= learningRate * weightGrad;

                                // Градиент для входа 
                                grad_input[k][i + u, j + v] += gradOutValue * copy_mas_kernel[k][u, v];
                            }
                        }
                    }
                }
            }
        }
        

    }
}
