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
    public partial class Docentes: MaterialForm
    {
		string identidad = "doc";
		int IdDocente = 0;
		string query = "";
		SqlConnection cn;
		SqlDataAdapter da;
		SqlDataReader dr;
		public Docentes(int id)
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
			CargarMaestro();
		}
		private void CargarMaestro()
		{
			try
			{
				query = "SELECT * FROM DOCENTES WHERE id_Docente = @id";
				cn.Open();
				SqlCommand select = new SqlCommand(query, cn);
				select.Parameters.AddWithValue("@id", IdDocente);
				dr = select.ExecuteReader();
				if (dr.Read())
				{
					lblNombre.Text = dr["NombreDocente"].ToString();
					lblCorreo.Text = dr["CorreoElectronico"].ToString();
					lblTelefono.Text = dr["NumeroCelular"].ToString();
					lblEdad.Text = dr["Edad"].ToString();
					lblMateriaImpartida.Text = dr["id_MateriaImpartida"].ToString();
					lblFechaNacimento.Text = Convert.ToString(dr["FechaNacimiento"]);
				}
				else
				{
					MessageBox.Show("No se encontro el registro");
				}
				cn.Close();
			}
			catch(SqlException ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}

		private void btnIngresarNota_Click(object sender, EventArgs e)
		{
			NotasDocente notasDocente = new NotasDocente(IdDocente);
			Navegar(notasDocente);
		}

		private void btnModificar_Click(object sender, EventArgs e)
		{
			ModificacionMaterias modificacionMaterias = new ModificacionMaterias(IdDocente);
			Navegar(modificacionMaterias);
		}

		private void btnBuscarAlu_Click(object sender, EventArgs e)
		{
			BusquedaAlumnos busquedaAlumnos = new BusquedaAlumnos(IdDocente);
			Navegar(busquedaAlumnos);
		}

		private void btnVolver_Click(object sender, EventArgs e)
		{
			Form1 inicio = new Form1();
			Navegar(inicio);
		}

		private void btnBiblioteca_Click(object sender, EventArgs e)
		{
			Biblioteca biblioteca = new Biblioteca(identidad, IdDocente);
			Navegar(biblioteca);
		}

		void Navegar(Form form)
		{
			form.Show();
			this.Hide();
		}
	}
}
