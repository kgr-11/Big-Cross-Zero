using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Big_CrossZero
{

    public class CNN
    {
        Convolutional_Layer[] layers;//свёрточные слои CNN
        public CNN(List<KeyValuePair<int, int>> scelet,int SizeKernel)//в scelet кол-во ядер в каждом слое и их глубина
        {
            layers=new Convolutional_Layer[scelet.Count];
            for (int i = 0; i < scelet.Count; i++)
                layers[i] = new Convolutional_Layer(scelet[i].Key, SizeKernel, scelet[i].Value);//задаем кол-во ядер в слое+ размер ядер+глубину ядер
        }
        public double[][,] Forward(double[][,]input)
        {
            //прогоняем данные через слои
            var data = input;
            for (int i = 0; i < layers.Length; i++)
            {
                data = layers[i].GetListMap(data);
            }
            return data;
        }
    }
}
