using System;
using System.CodeDom.Compiler;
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
    public partial class USUARIO : Form
    {
        public USUARIO()
        {
            InitializeComponent();
        }
        //conexion global a la base de datos;
        NpgsqlConnection con = new NpgsqlConnection("Server=localhost;User Id = postgres;Password=1234;Database= agenda");

        private void USUARIO_Load(object sender, EventArgs e)
        {
            actualizarUsuario();
            //muestra la informacion acrual de la tabla usuario
        }
        private void actualizarUsuario()
        {
            try
            {
                //cuando se conecta al sevidor
                NpgsqlDataAdapter da = new NpgsqlDataAdapter("select * from usuario", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                //ahora cargamos en el data grid
                this.DgUsuario.DataSource = dt;
            }
            catch (InvalidCastException ex)
            {//cuando no se conecta al sevidor
                throw ex;
            }


        }

        private void DgUsuario_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.DgUsuario.Rows[e.RowIndex];
                txtCodigo.Text = row.Cells["codigo"].Value.ToString();
                txtUsuario.Text = row.Cells["usuario"].Value.ToString();
                txtAcceso.Text = row.Cells["acceso"].Value.ToString();

            }
        }



        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtAcceso_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //realizamos la codificacion del metodo insertar
            try
            {
                //cuando cumple con el metodo 
                string consulta = "insert into usuario values('" + txtCodigo.Text + "','" + txtUsuario.Text + "','" + txtAcceso.Text + "')";
                NpgsqlCommand cmd = new NpgsqlCommand(consulta, con);
                con.Open(); //abrir consulta
                cmd.ExecuteNonQuery();//ejecutar ahora la consulta
                con.Close();//cerrrar la conexion
                MessageBox.Show("registro guardado correctamente en la tabla usuario");//colocaremos un mensaje en una caja de texto y luego mostraremos
                actualizarUsuario();//esto solo actualiza los registros en tiempo
            }
            catch (InvalidCastException ex)
            {
                throw ex;

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                //Consulta SQL para actualizar el registro
                string consulta = "update usuario set " + " usuario ='" + txtUsuario.Text + "' , acceso='" + txtAcceso.Text + "' "+" where codigo= '" + txtCodigo.Text + "'";
                
                NpgsqlCommand cmd = new NpgsqlCommand(consulta, con);
                con.Open();// Abrir conexión
                cmd.ExecuteNonQuery(); //Ejecutar la consulta
                con.Close();// Cerrar conexión
                MessageBox.Show("Registro actualizado correctamente en la tabla usuario");
                actualizarUsuario();// Refrescar la vista

            }
            catch (InvalidCastException ex)
            {
                throw ex;
            }



        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                //para eliminar
                string consulta = "delete from usuario where codigo = '" + txtCodigo.Text + "'";
                NpgsqlCommand cmd = new NpgsqlCommand(consulta, con);
                con.Open(); // Abrir conexión
                cmd.ExecuteNonQuery(); // Ejecutar la consulta
                con.Close(); // Cerrar conexión
                MessageBox.Show("Registro eliminado correctamente de la tabla usuario");
                actualizarUsuario(); // Refrescar la vista
            }
            catch (InvalidCastException ex)
            {
                //en caso de no cumplir o tener error
                throw ex;
            }

            


        }

        private void button4_Click(object sender, EventArgs e)
        {
           

            try
            {
                // Usar parámetros para evitar SQL injection
                string query = "SELECT codigo, usuario AS nombre, acceso FROM usuario " +
                               "WHERE usuario ILIKE @busqueda OR acceso ILIKE @busqueda " +
                               "ORDER BY usuario";

                using (NpgsqlCommand cmd = new NpgsqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@busqueda", $"%{txtBuscar.Text}%");

                    NpgsqlDataAdapter buscar = new NpgsqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    buscar.Fill(dt);

                    DgUsuario.DataSource = dt;

                    // Opcional: Renombrar columnas para el DataGridView
                    if (DgUsuario.Columns.Count > 0)
                    {
                        DgUsuario.Columns["codigo"].HeaderText = "Código";
                        DgUsuario.Columns["nombre"].HeaderText = "Usuario";
                        DgUsuario.Columns["acceso"].HeaderText = "Acceso";
                    }
                }
            }
            catch (Exception ex) // Capturar todas las excepciones, no solo InvalidCastException
            {
                MessageBox.Show($"Error al buscar usuarios: {ex.Message}", "Error",
                               MessageBoxButtons.OK, MessageBoxIcon.Error);
                // Opcional: Loggear el error
                // Logger.LogError(ex);
            }


        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            
        }
    }
        }


             












 
            


  
          

           
    





    
    

   

