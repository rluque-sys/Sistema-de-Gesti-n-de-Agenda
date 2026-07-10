using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Npgsql;

namespace APLICACION_SW
{
    public partial class LOGIN : Form
    {
        public LOGIN()
        {
            InitializeComponent();
        }

        private void LOGIN_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close(); //esto es para salir
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Acceso();
        }
        private void Acceso()
        {
            NpgsqlConnection conexion = new NpgsqlConnection();
            string cadena = "select usuario, acceso from usuario where usuario='" + usuario.Text + "' and acceso = '" + acceso.Text + "'";
         
            conexion.ConnectionString = "Username=postgres;Password=1234;Host=localhost;Port=5432;Database= agenda";
            conexion.Open();

            // Ejecutar la consulta
            NpgsqlCommand comando = new NpgsqlCommand(cadena, conexion);
            NpgsqlDataReader lector = comando.ExecuteReader();

            if (lector.Read())
            {
                MessageBox.Show("BIENVENIDO");
                //ingreso al menu
                MENU FMENU = new MENU();
                FMENU.ShowDialog();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Usuario o contraseña incorrectos.");
            }

            conexion.Close();





        }

        private void usuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
