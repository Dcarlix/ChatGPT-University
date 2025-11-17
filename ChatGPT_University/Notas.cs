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
using System.Windows.Forms.VisualStyles;

namespace ChatGPT_University
{
    public partial class Notas: MaterialForm
    {
		int Alumno = 0;
		SqlConnection cn;
		SqlDataAdapter da;
		public Notas(int alumno)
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
			Conexion con = new Conexion();
			cn = con.Get_Conexion();
			Alumno = alumno;
			CargarNotas();
		}
		public void CargarNotas()
		{
			try
			{
				cn.Open();
				string query = "SELECT * FROM CALIFICACIONES WHERE id_Alumno =" + Alumno;
				da = new SqlDataAdapter(query, cn);
				DataTable dt = new DataTable();
				da.Fill(dt);
				if (dt.Rows.Count > 0)
				{
					dtgNotasAlumno.DataSource = dt;
				}
				else
				{
					MessageBox.Show("No hay notas nuevas para ti");
				}
				query = "SELECT NombreAlumno FROM ALUMNOS WHERE id_Alumno = " + Alumno;
				da = new SqlDataAdapter(query, cn);
				object resultado = da.SelectCommand.ExecuteScalar();
				if (resultado != null)
				{
					lblNombre.Text = Convert.ToString(resultado);
				}
				else
				{
					lblNombre.Text = "No hay nadie :(";
				}
				cn.Close();

			}
			catch (SqlException ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}

		private void btnRegresar_Click(object sender, EventArgs e)
		{
			Estudiante estudiante = new Estudiante(Alumno);
			estudiante.Show();
			this.Hide();
		}
	}
}
