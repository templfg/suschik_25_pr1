using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using suschik_25.ModelDB;

namespace suschik_25
{
    public partial class UserControl1 : UserControl
    {
        public UserControl1()
        {
            InitializeComponent();
        }

        public void Fill(TableMotorcycles motorcycles)
        {
            labelID.Text = motorcycles.id.ToString();
            labelModel.Text = motorcycles.Model;
            labelMark.Text = motorcycles.Mark;
            labelPrice.Text = motorcycles.Price.ToString();
            labelHorsePower.Text = motorcycles.HorsePower.ToString();
            labelRunout.Text = motorcycles.Runout.ToString();
            pictureBox1.Image = Image.FromFile($@"Pictures\{motorcycles.Photopath}");
        }
    }
}
