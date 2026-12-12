using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Big_CrossZero
{
    public class Network
    {
        public int SizeNetwork//кол-во слоев в сети 
        {
            get { return layers.Length; }
        }

        Layer[] layers;//слои перцептрона
        double Eps;//шаг обучения
        public Network(List<int> scelet)
        {
            CreateNetwork(scelet);
            Eps = 0.3;
        }

        private void CreateNetwork(List<int> scelet)
        {
            layers = new Layer[scelet.Count() - 1];
            for (int i = 0; i < layers.Length; i++)
            {
                layers[i] = new Layer(scelet[i + 1], scelet[i]);
            }
        }

        // прямой проход
        public List<double> Forward(List<double> input)
        {
            //подали входный вектор данных, надо выдать выходной вектор данных
            List<double> result = input;
            for (int i = 0; i < layers.Length; i++)
            {
                //передаем слою входные данные для i-слоя, он выдает выходные данные, это входные данные для i+1 слоя
                result = layers[i].ActivateLayer(result);
            }
            return result;
        }

        //проход в обратном направлении - часть обучения
        private void Backward(List<double> d)
        {
            //обновление дельт для выходного слоя
            List<double> delta_top_level = layers[layers.Length - 1].SetDeltaOpenLayer(d, out double[,] W_top_level);
            //обновление дельт для остальных слоев
            for (int i = layers.Length - 2; i >= 0; i--)
            {
                delta_top_level = layers[i].SetDeltaCloseLayer(delta_top_level, W_top_level, out W_top_level);
            }
        }

        public void Learning_with_teacher(List<double> input, List<double> d, out double Err)
        {
            //делаем прямой обход
            List<double> outputData = Forward(input);

            //считаем ошибку
            Err = 0;
            for (int i = 0; i < d.Count(); i++)
            {
                Err += (outputData[i] - d[i]) * (outputData[i] - d[i]);
            }
            Err *= 0.5;

            //процесс обучения

            //делаем обратный обход
            Backward(d);

            //обновляем веса
            for (int i = 0; i < layers.Length; i++)
            {
                layers[i].UpdateWeight(Eps);//обновляем веса у слоев и пороговые уровни у нейронов слоя
            }
        }
    }
}
