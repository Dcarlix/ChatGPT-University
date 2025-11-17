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
    public partial class Matriculas: MaterialForm
    {
		int IdEstudiante;
		SqlConnection cn;
		string connectionString;
		public Matriculas(int estudiante)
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
			connectionString = con.Get_Conexion_String();
			cn = new SqlConnection(connectionString);
			CargarMaterias();
			CargarMatriculas();
		}

		private void btnVolver_Click(object sender, EventArgs e)
		{
			Estudiante estudiante = new Estudiante(IdEstudiante);
			estudiante.Show();
			this.Hide();
		}
		private void CargarMaterias()
		{
			try
			{
				cn.Open();
				string query = "SELECT id_Materia, NombreMateria FROM MATERIAS";
				SqlCommand cmd = new SqlCommand(query, cn);
				SqlDataAdapter da = new SqlDataAdapter(cmd);
				DataTable dt = new DataTable();
				da.Fill(dt);

				cbMaterias.DataSource = dt;
				cbMaterias.DisplayMember = "NombreMateria";
				cbMaterias.ValueMember = "id_Materia";

				cn.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar materias: " + ex.Message);
			}
		}

		private void CargarMatriculas()
		{
			try
			{
				cn.Open();
				string query = @"SELECT M.id_Matriculas, M.NombreMateria
							 FROM MATRICULAS M
							 WHERE M.id_Alumno = @id";
				SqlCommand cmd = new SqlCommand(query, cn);
				cmd.Parameters.AddWithValue("@id", IdEstudiante);

				SqlDataAdapter da = new SqlDataAdapter(cmd);
				DataTable dt = new DataTable();
				da.Fill(dt);

				dgvMaterias.DataSource = dt;
				cn.Close();
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar matrículas: " + ex.Message);
			}
		}

		private void btnMatricularse_Click(object sender, EventArgs e)
		{
			try
			{
				if (cbMaterias.SelectedValue == null)
				{
					MessageBox.Show("Seleccione una materia válida.");
					return;
				}

				int idMateria = Convert.ToInt32(cbMaterias.SelectedValue);
				string nombreMateria = cbMaterias.Text;

				cn.Open();

				// Evitar duplicados
				string verificar = "SELECT COUNT(*) FROM MATRICULAS WHERE id_Alumno = @idAlumno AND id_Materia = @idMateria";
				SqlCommand checkCmd = new SqlCommand(verificar, cn);
				checkCmd.Parameters.AddWithValue("@idAlumno", IdEstudiante);
				checkCmd.Parameters.AddWithValue("@idMateria", idMateria);
				int existe = (int)checkCmd.ExecuteScalar();

				if (existe > 0)
				{
					MessageBox.Show("Ya está matriculado en esta materia.");
					cn.Close();
					return;
				}

				string query = "INSERT INTO MATRICULAS (id_Alumno, id_Materia, NombreMateria) VALUES (@Alumno, @Materia, @Nombre)";
				SqlCommand cmd = new SqlCommand(query, cn);
				cmd.Parameters.AddWithValue("@Alumno", IdEstudiante);
				cmd.Parameters.AddWithValue("@Materia", idMateria);
				cmd.Parameters.AddWithValue("@Nombre", nombreMateria);

				int filas = cmd.ExecuteNonQuery();
				cn.Close();

				if (filas > 0)
				{
					MessageBox.Show("Matrícula registrada exitosamente.");
					CargarMatriculas(); // refrescar tabla
				}
				else
				{
					MessageBox.Show("No se pudo registrar la matrícula.");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al matricularse: " + ex.Message);
				cn.Close();
			}
		}
	}
}
