using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace atividade_notas_dos_alunos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void boxcalcular_Click(object sender, EventArgs e)
        {
            double nota1 = double.Parse(this.boxnota1.Text);
            double nota2 = double.Parse(this.boxnota2.Text);
            double nota3 = double.Parse(this.boxnota3.Text);

            double somageral = (nota1 + nota2 + nota3);

            double mediageral = (somageral / 3);

            if(mediageral >= 6)
            {
                this.resultado.Text = " aprovado ";
                this.visualmedia.Text = "" + mediageral;
            }
            else if((mediageral >= 3) && (mediageral < 6))
            {
                this.resultado.Text = " recuperação ";
                this.visualmedia.Text = "" + mediageral;
            }
            else if(mediageral < 3)
            {
                this.resultado.Text = " reprovado ";
                this.resultado.Text = "" + mediageral;
            }
        }

        
    }
}
