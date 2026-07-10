using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.SqlServer.Server;
using ZXing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace APLICACION_SW
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void GENERAR_Click(object sender, EventArgs e)
        {
            if (ENTRADA.Text != "")
            {
                BarcodeWriter br = new BarcodeWriter();
                br.Format = BarcodeFormat.QR_CODE;
                Bitmap bm = new Bitmap(br.Write(ENTRADA.Text), 300, 300);

                pbGUARDAR.Image = bm;
            }


        }

        private void ABRIR_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            {
                ofd.Filter = "Image|*.png";
                ofd.InitialDirectory = @"C:\Users\Windows 10\Pictures\SW";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pbABRIR.Image = Image.FromFile(ofd.FileName);
                    
                }
                

            }

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void GUARDAR_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            {
                sfd.Filter = "Imagen png|*.png";
                sfd.InitialDirectory = @"C:\Users\Windows 10\Pictures\SW";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    pbGUARDAR.Image.Save(sfd.FileName);

                   

                }

            }

        }

        private void MOSTRAR_Click(object sender, EventArgs e)
        {
            BarcodeReader br = new BarcodeReader();
            string Text = br.Decode((Bitmap)pbABRIR.Image).ToString();
            RESULTADO.Text = Text;
        }

        private void pbABRIR_Click(object sender, EventArgs e)
        {

        }

      

        private void RESULTADO_TextChanged(object sender, EventArgs e)
        {

        }
    }
}