using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proyecto_Ejemplo1_Monolitico_Apli
{
    public partial class Form1 : Form
    {
        string conexion = "Server=(localdb)\\MSSQLLocalDB; Database=bd_estudiante; Trusted_Connection=True;";
        public Form1()
        {
            InitializeComponent();
        }
        // Método para cargar datos
        public void CargarDatos()
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();

                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Estudiante", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();

                string query = "INSERT INTO Estudiante(nombre, edad) VALUES(@Nombre, @Edad)";
                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@Edad", Convert.ToInt32(txtEdad.Text));

                cmd.ExecuteNonQuery();

                MessageBox.Show("Registro insertado correctamente");

                CargarDatos();
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
