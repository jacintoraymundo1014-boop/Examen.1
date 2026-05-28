using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen._1
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            byte nt1 = byte.Parse(TextNota1.Text);
            byte nt2 = byte.Parse(TextNota2.Text);
            byte nt3 = byte.Parse(TextNota3.Text);
            byte nt4 = byte.Parse(TextNota4.Text); 
            float Promedio = ((nt1 +nt2 +nt3 +nt4) /4);
            MessageBox.Show("El Resultado es " + Promedio);
        }
    }
}
