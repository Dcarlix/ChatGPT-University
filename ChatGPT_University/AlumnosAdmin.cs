using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatGPT_University
{
    public partial class AlumnosAdmin: MaterialForm
    {
		int accion;
		string query = "";
		SqlConnection cn;
		SqlDataAdapter da;
		SqlDataReader dr;

		public AlumnosAdmin()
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
		}
		public void Limpiar()
		{
			txtCodigo.Text = "";
			txtCorreo.Text = "";
			txtNombre.Text = "";
			txtEdad.Text = "";
			txtTelefono.Text = "";
			dtpFecha.Value = DateTime.Now;
		}
		public void Reset()
		{
			btnAceptar.Enabled = false;
			btnCancelar.Enabled = false;

			btnBuscar.Enabled = true;
			btnAgregar.Enabled = true;
			btnActualizar.Enabled = true;
			btnBorrar.Enabled = true;
		}
		public void AceptarOCancelar()
		{
			btnAceptar.Enabled = true;
			btnCancelar.Enabled = true;

			btnBuscar.Enabled = false;
			btnAgregar.Enabled = false;
			btnActualizar.Enabled = false;
			btnBorrar.Enabled = false;

		}

		private void btnVolver_Click(object sender, EventArgs e)
		{
			Administrador administrador = new Administrador();
			administrador.Show();
			this.Hide();
		}

		private void btnBuscar_Click(object sender, EventArgs e)
		{
			accion = 1;
			query = "SELECT * FROM ALUMNOS WHERE id_Alumno = @id";
			AceptarOCancelar();
		}

		private void btnAgregar_Click(object sender, EventArgs e)
		{
			accion = 2;
			query = "INSERT INTO ALUMNOS (NombreAlumno, CorreoElectronico, NumeroCelular, FechaNacimiento, Edad)" +
				"VALUES (@Nombre,@Correo,@Numero,@Fecha,@Edad)";
			AceptarOCancelar();
		}

		private void btnActualizar_Click(object sender, EventArgs e)
		{
			accion = 3;
			query = "UPDATE ALUMNOS SET NombreAlumno = @Nombre, CorreoElectronico = @Correo, NumeroCelular = @Numero, FechaNacimiento = @Fecha, Edad = @Edad WHERE id_Alumno = @id";
			AceptarOCancelar();
		}

		private void btnBorrar_Click(object sender, EventArgs e)
		{
			accion = 4;
			query = "DELETE FROM ALUMNOS WHERE id_Alumno = @id";
			AceptarOCancelar();
		}

		private void btnAceptar_Click(object sender, EventArgs e)
		{
			switch (accion)
			{
				case 1:
					try
					{
						cn.Open();
						SqlCommand select = new SqlCommand(query, cn);
						select.Parameters.AddWithValue("@id", int.Parse(txtCodigo.Text));
						dr = select.ExecuteReader();
						if (dr.Read())
						{
							txtNombre.Text = dr["NombreAlumno"].ToString();
							txtCorreo.Text = dr["CorreoElectronico"].ToString();
							txtTelefono.Text = dr["NumeroCelular"].ToString();
							txtEdad.Text = dr["Edad"].ToString();
							dtpFecha.Value = Convert.ToDateTime(dr["FechaNacimiento"]);
						}
						else
						{
							MessageBox.Show("No se encontro el registro");
						}
						cn.Close();
						Reset();
					}
					catch (SqlException ex)
					{
						MessageBox.Show("Error: " + ex.Message);
					}
					break;
				case 2:
					try
					{
						cn.Open();
						SqlCommand insert = new SqlCommand(query, cn);
						insert.Parameters.AddWithValue("@Nombre", txtNombre.Text);
						insert.Parameters.AddWithValue("@Correo", txtCorreo.Text);
						insert.Parameters.AddWithValue("@Numero", int.Parse(txtTelefono.Text));
						insert.Parameters.AddWithValue("@Fecha", dtpFecha.Value);
						insert.Parameters.AddWithValue("@Edad", int.Parse(txtEdad.Text));
						int filaAfectada = insert.ExecuteNonQuery();
						if (filaAfectada > 0)
						{
							MessageBox.Show("Registro Ingresado correctamente.");
						}
						else
						{
							MessageBox.Show("No se pudo Ingresar el registro");
						}
						cn.Close();
						Reset();
					}
					catch (SqlException ex)
					{
						MessageBox.Show("Error: " + ex.Message);
					}
					break;
				case 3:
					try
					{
						cn.Open();
						SqlCommand update = new SqlCommand(query, cn);
						update.Parameters.AddWithValue("@Nombre", txtNombre.Text);
						update.Parameters.AddWithValue("@Correo", txtCorreo.Text);
						update.Parameters.AddWithValue("@Numero", int.Parse(txtTelefono.Text));
						update.Parameters.AddWithValue("@Fecha", dtpFecha.Value);
						update.Parameters.AddWithValue("@Edad", int.Parse(txtEdad.Text));
						update.Parameters.AddWithValue("@id", int.Parse(txtCodigo.Text));
						int filaAfectada = update.ExecuteNonQuery();
						if (filaAfectada > 0)
						{
							MessageBox.Show("Registro Actualizado correctamente.");
						}
						else
						{
							MessageBox.Show("No se pudo Actualizar el registro");
						}
						cn.Close();
						Reset();
					}
					catch (SqlException ex)
					{
						MessageBox.Show("Error: " + ex.Message);
					}
					break;
				case 4:
					try
					{
						cn.Open();
						SqlCommand delete = new SqlCommand(query, cn);
						delete.Parameters.AddWithValue("@id", int.Parse(txtCodigo.Text));
						int filaAfectada = delete.ExecuteNonQuery();
						if (filaAfectada > 0)
						{
							MessageBox.Show("Registro Eliminado correctamente.");
						}
						else
						{
							MessageBox.Show("No se pudo Eliminado el registro");
						}
						cn.Close();
						Reset();
					}
					catch (SqlException ex)
					{
						MessageBox.Show("Error: " + ex.Message);
					}
					break;
				default:
					MessageBox.Show("Error :( ..... intente de nuevo");
					break;
			}
		}

		private void btnLimpiar_Click(object sender, EventArgs e)
		{
			Limpiar();
		}

		private void btnCancelar_Click(object sender, EventArgs e)
		{
			Reset();
		}
	}
}
