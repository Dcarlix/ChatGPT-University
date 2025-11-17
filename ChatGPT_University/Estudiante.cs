using MaterialSkin;
using MaterialSkin.Controls;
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

namespace ChatGPT_University
{
    public partial class Estudiante: MaterialForm
    {
		string identidad = "alu";
		int IdEstudiante = 0;
		string query = "";
		SqlConnection cn;
		SqlDataAdapter da;
		SqlDataReader dr;
		public Estudiante(int estudiante)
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
			IdEstudiante = estudiante;
			Conexion con = new Conexion();
			cn = con.Get_Conexion();
			CargarEstudiante();
		}
		private void CargarEstudiante()
		{
			try
			{
				query = "SELECT * FROM ALUMNOS WHERE id_Alumno = @id";
				cn.Open();
				SqlCommand select = new SqlCommand(query, cn);
				select.Parameters.AddWithValue("@id", IdEstudiante);
				dr = select.ExecuteReader();
				if (dr.Read())
				{
					lblNombre.Text = dr["NombreAlumno"].ToString();
					lblCorreo.Text = dr["CorreoElectronico"].ToString();
					lblTelefono.Text = dr["NumeroCelular"].ToString();
					lblEdad.Text = dr["Edad"].ToString();
					DateTime fecha = Convert.ToDateTime(dr["FechaNacimiento"]);
					lblFechaNacimento.Text = fecha.ToString("dd/MM/yyyy");
				}
				else
				{
					MessageBox.Show("No se encontro el registro");
				}
				cn.Close();
				cn.Open();
				query = "SELECT id_Materia, NombreMateria FROM MATRICULAS WHERE id_Alumno =" + IdEstudiante;
				da = new SqlDataAdapter(query, cn);
				DataTable dt = new DataTable();
				da.Fill(dt);
				if (dt.Rows.Count > 0)
				{
					dgvMaterias.DataSource = dt;
				}
				else
				{
					MessageBox.Show("No hemos encontrado Materias que le correspondan a usted");
				}
				cn.Close();
			}
			catch(SqlException ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}

		private void btnBiblioteca_Click(object sender, EventArgs e)
		{
			Biblioteca biblioteca = new Biblioteca(identidad, IdEstudiante);
			Navegar(biblioteca);
		}

		private void btnActualizar_Click(object sender, EventArgs e)
		{
			Registrarse registrarse = new Registrarse(2, IdEstudiante);
			Navegar(registrarse);
		}

		private void btnMatricularse_Click(object sender, EventArgs e)
		{
			Matriculas matriculas = new Matriculas(IdEstudiante);
			Navegar(matriculas);
		}

		private void btnNotas_Click(object sender, EventArgs e)
		{
			Notas notas = new Notas(IdEstudiante);
			Navegar(notas);
		}

		private void btnVolver_Click(object sender, EventArgs e)
		{
			Form1 inicio = new Form1();
			Navegar(inicio);
		}

		void Navegar(Form form)
		{
			form.Show();
			this.Hide();
		}
	}
}
