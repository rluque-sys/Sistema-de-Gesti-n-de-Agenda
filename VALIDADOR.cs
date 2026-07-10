using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APLICACION_SW
{
    public partial class VALIDADOR : Form
    {
        public VALIDADOR()
        {
            InitializeComponent();
        }

        private void VALIDADOR_Load(object sender, EventArgs e)
        {

        }

        private void tbNUMERO_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void NumeroValidar(object sender, KeyPressEventArgs e)
        {
            //aplicando el metodo de codigo asqii
            if ((e.KeyChar >= 32 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255)) 
            {
                {
                    //MessageBox.Show("Ingrese solo números", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    //e.Handled = true;

                    e.Handled = true;
                    return;
                }
            }
        }

        private void TextoValidacion(object sender, KeyPressEventArgs e)
        {
            //validando texto en letras de abecedario mayusculas y minuscula
            if ((e.KeyChar >= 32 && e.KeyChar <= 64) || (e.KeyChar >= 91 && e.KeyChar <= 122) ||
                (e.KeyChar >= 123 && e.KeyChar <= 155))
            {
                //MessageBox.Show("Ingrese solo Texto", "Atención", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                e.Handled = true;
               
                return;
            }
            
               
            
        

    }
    }
}
