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
        public Convolutional_Layer(int CountKenrel, int SizeKernel, int depthChannel)
        { 
            kernels = new Kernel[CountKenrel];
            for (int i = 0; i < CountKenrel; i++)
                kernels[i] = new Kernel(SizeKernel, depthChannel);
        }
        public double[][,] GetListMap(double[][,] multi_input_channel)
        {
            double[][,]ListMap=new double[kernels.Length][,];
            //прогоняю входные данные по каждому ядру, каждое ядро дает карту - записываю её
            for (int i = 0; i < kernels.Length; i++)
            {
                double[,] Map = kernels[i].SearchExitCard(multi_input_channel);
                ListMap[i]= Map;
            }
            return ListMap;
        }
    }
}
