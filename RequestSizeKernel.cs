using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Big_CrossZero
{
    public partial class RequestSizeKernel : Form
    {
        public int SizeKernel;
        public RequestSizeKernel()
        {
            InitializeComponent();
            SizeKernel = 3;//если даже будет закрыта форма не через кнопку, то размер будет по умолчанию
        }
        private void button_enter_Click(object sender, EventArgs e)
        {
            SizeKernel = (int)numericUpDown_sizeKernel.Value;
            Close();
        }
    }
}
