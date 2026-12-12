using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Big_CrossZero
{
    public class FullNetwork
    {
        CNN cnn_network;//свёрточная нейронная сеть
        Network network;//перцептрон
        public FullNetwork(List<KeyValuePair<int, int>> sceletForCNN, int SizeKernel, List<int> sceletForNetwork) 
        {
            cnn_network = new CNN(sceletForCNN, SizeKernel);
            network=new Network(sceletForNetwork);
        }


        //метод вытягивает сеть в строку
        List<double> Flatten(double[][,] data)
        {
            int size=data.Length*data[0].Length;
            List<double>newData = new List<double>(size);
            for (int k = 0; k < data.Length; k++)
            {
                for (int i = 0; i < data[k].GetLength(0); i++)
                {
                    for (int j = 0; j < data[k].GetLength(1); j++)
                    {
                        newData.Add(data[k][i, j]);
                    }
                }
            }
            return newData;
        }

        public List<double> Forward(double[][,] input)
        { 
            var Map=cnn_network.Forward(input);//делаем прямой проход по сверточной сети
            var input_in_network = Flatten(Map);//вытягиваем карту в вектор для перцептрона
            var result = network.Forward(input_in_network);
            return result;
        }

    }
}
