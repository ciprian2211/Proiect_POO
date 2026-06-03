using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proiect_POO
{
    public partial class Config : Form
    {
        public Config()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Configurare config = Configurare.getInstance();
            config.DimFont = Convert.ToInt32(comboBox1.Text);
            config.CuloareFundal = pictureBox1.BackColor;
            this.Close();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            ColorDialog cd = new ColorDialog();
            cd.ShowDialog();
            pictureBox1.BackColor = cd.Color;

        }

        private void Config_Load(object sender, EventArgs e)
        {
            Configurare config=Configurare.getInstance(); 
            comboBox1.Text=config.DimFont.ToString();
            pictureBox1.BackColor=config.CuloareFundal;
        }
    }
}
