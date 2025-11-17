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
    public partial class Biblioteca: MaterialForm
	{
		public string identidad;
		int accion;
		string query = "";
		SqlConnection cn;
		SqlDataAdapter da;
		SqlDataReader dr;
		int Identificador = 0;
		public Biblioteca(string ide, int id)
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
			identidad = ide;
			Conexion con = new Conexion();
			cn = con.Get_Conexion();
			Identificador = id;
		}

		private void btnVolver_Click(object sender, EventArgs e)
		{
			if (this.identidad == "alu")
			{
				Estudiante estudiante = new Estudiante(Identificador);
				estudiante.Show();
				this.Hide();
			}
			else if (this.identidad == "doc")
			{
				Docentes docentes = new Docentes(Identificador);
				docentes.Show();
				this.Hide();
			}
		}

		private void btnBuscarLibro_Click(object sender, EventArgs e)
		{
			query = "SELECT * FROM LIBROS WHERE NombreLibro ='"+ txtNombreLibro.Text +"'";
			try
			{
				cn.Open();
				da = new SqlDataAdapter(query, cn);
				DataTable dt = new DataTable();
				da.Fill(dt);
				if (dt.Rows.Count > 0)
				{
					dgvLibros.DataSource = dt;
				}
				else
				{
					MessageBox.Show("No hemos encontrado un libro con ese nombre");
				}
				cn.Close();
				
			}
			catch (SqlException ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}
	}
}
