using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Big_CrossZero
{
    public class Convolutional_Layer
    {
        Kernel[] kernels;//слой= набор ядер
        double[][,] copyInputLayer;//запоминаем вход слоя - нужен для обучения
        double[][,] copyOutputLayer;//запоминаем выход слоя - нужен для обучения
        public Convolutional_Layer(int CountKenrel, int SizeKernel, int depthChannel)
        { 
            kernels = new Kernel[CountKenrel];
            for (int i = 0; i < CountKenrel; i++)
                kernels[i] = new Kernel(SizeKernel, depthChannel);
        }
        public double[][,] GetListMap(double[][,] multi_input_channel)
        {
            //копирование входа слоя
            copyInputLayer = new double[multi_input_channel.Length][,];
            for (int k = 0; k < multi_input_channel.Length; k++)
            {
                double[,] copyBoard = new double[multi_input_channel[k].GetLength(0), multi_input_channel[k].GetLength(1)];
                for (int i = 0; i < multi_input_channel[k].GetLength(0); i++)
                {
                    for (int j = 0; j < multi_input_channel[k].GetLength(1); j++) 
                    {
                        copyBoard[i, j] = multi_input_channel[k][i, j];
                    }
                }
                copyInputLayer[k]= copyBoard;
            }

            //функция копирования
            Func<double[,], double[,]> copy = delegate (double[,] data)
            {
                double[,] copyData = new double[data.GetLength(0),data.GetLength(1)];
                for (int i = 0; i < data.GetLength(0); i++)
                {
                    for (int j = 0; j < data.GetLength(1); j++)
                    {
                        copyData[i,j]= data[i,j];
                    }
                }
                return copyData;
            };

            double[][,]ListMap=new double[kernels.Length][,];
            //копирование выхода слоя
            copyOutputLayer = new double[ListMap.Length][,];
            //прогоняю входные данные по каждому ядру, каждое ядро дает карту - записываю её
            for (int i = 0; i < kernels.Length; i++)
            {
                double[,] Map = kernels[i].SearchExitCard(multi_input_channel);
                //сразу копируем выходную карту с минусами
                copyOutputLayer[i] = copy(Map);
                //преобразуем карту
                ReLU(Map);
                ListMap[i]= Map;
            }
            
            return ListMap;
        }
        void ReLU(double[,] data)
        { 
            for(int i=0;i<data.GetLength(0);i++)
            {
                for (int j = 0; j < data.GetLength(1); j++)
                {
                    data[i, j] = Math.Max(0, data[i, j]);
                }
            }
        }
        //обратный проход - получаем карту градиета
        public double[][,] Backward(double[][,] grad_out, double learningRate)
        {
            // Создаем массив для градиента входа (такой же формы, как copyInputLayer)
            double[][,] grad_input = new double[copyInputLayer.Length][,];
            for (int k = 0; k < copyInputLayer.Length; k++)
                grad_input[k] = new double[copyInputLayer[k].GetLength(0), copyInputLayer[k].GetLength(1)];


            //Прогоняет grad_out через ReLU - цикл по ядрам
            for (int k = 0; k < copyOutputLayer.Length; k++)
            {
                for (int i = 0; i < copyOutputLayer[k].GetLength(0); i++)
                {
                    for (int j = 0; j < copyOutputLayer[k].GetLength(1); j++)
                    {
                        if (copyOutputLayer[k][i, j] <= 0)
                        {
                            grad_out[k][i, j] = 0;//обнуляем градиент
                        }
                    }
                }
                // 3. Отдаем очищенный градиент в ядро
                kernels[k].Backward(copyInputLayer, grad_out[k], grad_input, learningRate);
            }
            // 4. Возвращаем градиент для предыдущего слоя (или для Flatten)
            return grad_input;
        }
         
    }
}
