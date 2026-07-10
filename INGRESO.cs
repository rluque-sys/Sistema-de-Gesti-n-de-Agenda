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
    public partial class INGRESO : Form
    {
        public INGRESO()
        {
            InitializeComponent();
        }

        private void INGRESO_Load(object sender, EventArgs e)
        {
               //programando en la pantalla de vienvenido****************  
            //al ingresar el formulario de bienvenida debe empezar el reloj
            this.TIEMPO.Start();

        }

        private void TIEMPO_Tick(object sender, EventArgs e)
        {
            //programando en reloj********************
            //aqui programo el tiempo que tarda el recorrido del ingreso
            this.pINGRESO.Increment(20);
            if(pINGRESO.Value == pINGRESO.Maximum)//comparando con su valor maximo de tiempo
            {
                this.TIEMPO.Stop();//DETENEMOS EL RELOJ
                LOGIN fLOGIN = new LOGIN(); //

                fLOGIN.Show();//MOSTRAMOS EL FORMULARIO LOGIN
                this.Hide();   //ESTAMOS OCULTADO EL FORMULARIO INGRESO

            }

        }
    }
}
