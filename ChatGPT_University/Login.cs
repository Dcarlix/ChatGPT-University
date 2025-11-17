using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;


namespace ChatGPT_University
{
	public partial class Form1 : MaterialForm
	{
		private SqlConnection db_Conexion;
		string query = "";
		private SqlDataAdapter SqlDataAdapter;
		public Form1()
		{
			InitializeComponent();
			//Colores del framework
			var materialSkinManager = MaterialSkinManager.Instance;
			materialSkinManager.AddFormToManage(this);
			materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
			materialSkinManager.ColorScheme = new ColorScheme(
			Primary.Green800,Primary.Green900,Primary.Green700,Accent.LightGreen200,TextShade.WHITE);
			foreach (Control c in this.Controls)
			{
				c.Font = new Font("Roboto", 14);
			}

			this.StartPosition = FormStartPosition.CenterScreen;
			Conexion conn = new Conexion();
			db_Conexion = conn.Get_Conexion();
		}

		private void lnkRegistrarse_Click(object sender, EventArgs e)
		{
			Registrarse registro = new Registrarse(1);
			registro.Show();
			this.Hide();
		}

		private void btnVerContraseña_Click_1(object sender, EventArgs e)
		{
			if (txtClave.Password)
			{
				txtClave.Password = false;
			}
			else
			{
				txtClave.Password = true;
			}
		}

		private void btnIngresar_Click(object sender, EventArgs e)
		{
			try
			{
				string correo = txtCorreo.Text.Trim();
				string clave = txtClave.Text.Trim();

				using (SqlCommand cmd = new SqlCommand("SELECT Rango FROM CUENTAS WHERE NombreCuenta = @usuario AND Contra = @contra", db_Conexion))
				{
					cmd.Parameters.AddWithValue("@usuario", correo);
					cmd.Parameters.AddWithValue("@contra", clave);

					db_Conexion.Open();
					object resultado = cmd.ExecuteScalar();
					db_Conexion.Close();

					if (resultado != null)
					{
						int rango = Convert.ToInt32(resultado);
						switch (rango)
						{
							case 1:
								db_Conexion.Open();
								query = "SELECT id_Alumno FROM ALUMNOS WHERE CorreoElectronico = '" + txtCorreo.Text.Trim() + "'";
								SqlDataAdapter = new SqlDataAdapter(query, db_Conexion);
								object idAlumno = SqlDataAdapter.SelectCommand.ExecuteScalar();
								db_Conexion.Close();
								Estudiante estudiante = new Estudiante(Convert.ToInt32(idAlumno));
								estudiante.Show();
								this.Hide();
								break;
							case 2:
								db_Conexion.Open();
								query = "SELECT id_Docente FROM DOCENTES WHERE CorreoElectronico = @correo";
								SqlCommand cmdDoc = new SqlCommand(query, db_Conexion);
								cmdDoc.Parameters.AddWithValue("@correo", txtCorreo.Text.Trim());

								object idDocente = cmdDoc.ExecuteScalar();
								db_Conexion.Close();

								if (idDocente == null)
								{
									MessageBox.Show("No se encontró el docente con ese correo. Verifica que el correo esté correcto o que el docente esté registrado.");
									return;
								}

								Docentes docentes = new Docentes(Convert.ToInt32(idDocente));
								docentes.Show();
								this.Hide();
								break;
							case 3:
								Administrador administrador = new Administrador();
								administrador.Show();
								this.Hide();
								break;
							default:
								MessageBox.Show("Escriba una cuenta Valida");
								break;
						}
						MessageBox.Show("Login correcto, rango: " + rango);
					}
					else
					{
						MessageBox.Show("Usuario o contraseña incorrectos.");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}

		private void btnSalir_Click(object sender, EventArgs e)
		{
			Environment.Exit(0);
		}
	}
}
