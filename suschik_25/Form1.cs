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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static Model1 DB = new Model1();

        List<TableMotorcycles> Motorcycles = DB.TableMotorcycles.ToList();
        int AccIter = 0;

        private void Loading()
        {
            userControl11.Fill(Motorcycles[AccIter]);
            userControl12.Fill(Motorcycles[AccIter + 1]);
        }

        private void Loading(bool Incr)
        {
            if (Incr && Motorcycles.Count > AccIter + 2)
                AccIter++;
            else if (!Incr && 0 <= AccIter - 1)
                AccIter--;
            else
                return;

            Loading();
        }

        private List<TableMotorcycles> SearchByModel(string Model)
        {
            List<TableMotorcycles> newMotorcycles = new List<TableMotorcycles>();

            for (int i = 0; i < Motorcycles.Count - 1; i++)
            {
                string curModel = Motorcycles[i].Model;

                if (curModel != null && curModel.ToLower().Contains(Model.ToLower()))
                {
                    newMotorcycles.Add(Motorcycles[i]);
                }
            }

            return newMotorcycles;
        }

        private void ResetList()
        {
            Motorcycles = DB.TableMotorcycles.ToList();
        }

        private void ApplyModelFilter(string Model)
        {
            Motorcycles = SearchByModel(Model);
            if (Motorcycles.Count > 0)
            {
                AccIter = 0;
                Loading();
            }
            else
            {
                textBox1.Text = "";
                MessageBox.Show("Ничего не найдено", "Результат поиска", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetList();
                AccIter = 0;
                Loading();
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Loading();
        }

        private void buttonPrev_Click(object sender, EventArgs e)
        {
            Loading(false);
        }

        private void buttonNext_Click(object sender, EventArgs e)
        {
            Loading(true);
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                ResetList();
                AccIter = 0;
                Loading();
            }
            else
            {
                ApplyModelFilter(textBox1.Text);
            }
        }
    }
}
