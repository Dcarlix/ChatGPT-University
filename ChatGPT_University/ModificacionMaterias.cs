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
    public partial class ModificacionMaterias: MaterialForm
    {
		int IdDocente;
		string query = "";
		string materia = "";
		SqlConnection cn;
		SqlDataAdapter da;
		SqlDataReader dr;
		public ModificacionMaterias(int idDocente)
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
			IdDocente = idDocente;
			Conexion con = new Conexion();
			cn = con.Get_Conexion();
			CargarMateria();
		}
		private void CargarMateria()
		{
			try
			{
				cn.Open();
				query = "SELECT id_MateriaImpartida FROM DOCENTES WHERE id_Docente = " + IdDocente;
				SqlCommand select = new SqlCommand(query, cn);
				dr = select.ExecuteReader();
				if (dr.Read())
				{
					materia = dr["id_MateriaImpartida"].ToString();
				}
				else
				{
					MessageBox.Show("No se encontro su materia");
				}
				cn.Close();
				cn.Open();
				query = "SELECT Descripcion FROM MATERIAS WHERE id_Materia = " +  materia;
				select = new SqlCommand(query, cn);
				dr = select.ExecuteReader();
				if (dr.Read())
				{
					txtDescripcion.Text = dr["Descripcion"].ToString();
				}
				else
				{
					MessageBox.Show("No se pudo obtener la informacion de su materia");
				}
				cn.Close();
			}catch(SqlException ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}

		private void btnVolver_Click(object sender, EventArgs e)
		{
			Docentes docentes = new Docentes(IdDocente);
			docentes.Show();
			this.Hide();
		}

		private void btnActualizar_Click(object sender, EventArgs e)
		{
			try
			{
				cn.Open();
				DialogResult result = MessageBox.Show("¿Desea Modificar la descripcion de esta materia?",
													  "Confirmar Modificacion",
													  MessageBoxButtons.YesNo,
													  MessageBoxIcon.Question);
				if (result == DialogResult.Yes)
				{
					query = "UPDATE MATERIAS SET Descripcion = @desc WHERE id_Materia = @id";
					SqlCommand update = new SqlCommand(query, cn);
					update.Parameters.AddWithValue("@desc", txtDescripcion.Text);
					update.Parameters.AddWithValue("@id", int.Parse(materia));
					int filaAfectada = update.ExecuteNonQuery();
					if (filaAfectada > 0)
					{
						MessageBox.Show("Materia Actualizada correctamente.");
					}
					else
					{
						MessageBox.Show("No se pudo Actualizar la Materia");
					}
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
			txtDescripcion.Text = "";
		}
	}
}
