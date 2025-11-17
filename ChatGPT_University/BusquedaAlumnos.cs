using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatGPT_University
{
    public partial class BusquedaAlumnos: MaterialForm
    {
		string query = "";
		SqlConnection cn;
		SqlDataAdapter da;
		SqlDataReader dr;
		int IdDocente = 0;
        public BusquedaAlumnos(int id)
        {
            InitializeComponent();
			//Colores del framework
			var materialSkinManager = MaterialSkinManager.Instance;
			materialSkinManager.AddFormToManage(this);
			materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
			materialSkinManager.ColorScheme = new ColorScheme(
			Primary.Green800, Primary.Green900, Primary.Green700, Accent.LightGreen200, TextShade.WHITE);
			foreach (Control c in this.Controls)
			{
				c.Font = new Font("Roboto", 14);
			}
			IdDocente = id;
			Conexion con = new Conexion();
			cn = con.Get_Conexion();
		}

		private void btnVolver_Click(object sender, EventArgs e)
		{
			Docentes docentes = new Docentes(IdDocente);
			docentes.Show();
			this.Hide();
		}

		private void btnBuscar_Click(object sender, EventArgs e)
		{
			try
			{
				cn.Open();
				query = "SELECT * FROM ALUMNOS WHERE id_Alumno = @id";
				SqlCommand select = new SqlCommand(query, cn);
				select.Parameters.AddWithValue("@id", int.Parse(txtCodigoAlu.Text));
				dr = select.ExecuteReader();
				if (dr.Read())
				{
					lblNombre.Text = dr["NombreAlumno"].ToString();
					lblTelefono.Text = dr["NumeroCelular"].ToString();
					lblEdad.Text = dr["Edad"].ToString();

				}
				else
				{
					MessageBox.Show("No se encontro el registro");
				}
				cn.Close();
				cn.Open();
				query = "SELECT id_Alumno, id_Materias, Calificacion FROM CALIFICACIONES WHERE id_Alumno =" + txtCodigoAlu.Text;
				da = new SqlDataAdapter(query, cn);
				DataTable dt = new DataTable();
				da.Fill(dt);
				if (dt.Rows.Count > 0)
				{
					dgvNotas.DataSource = dt;
				}
				else
				{
					MessageBox.Show("No hemos encontrado Notas que le correspondan a usted");
				}
				cn.Close();
			}
			catch(SqlException ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}

		}

		private void btnLimpiar_Click(object sender, EventArgs e)
		{
			lblEdad.Text = "Edad";
			lblNombre.Text = "Nombre";
			lblTelefono.Text = "xxxx-xxxx";
			dgvNotas.Rows.Clear();
			dgvNotas.Columns.Clear();
		}
	}
}
