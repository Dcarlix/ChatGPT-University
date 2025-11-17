using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatGPT_University
{
    public partial class Registrarse: MaterialForm
    {
		int Estado;
		int IdEstudiante;
		string query = "";
		string conexionString;
		SqlConnection cn;
		SqlDataAdapter da;
		SqlDataReader dr;
		public Registrarse(int estado)
        {
			InitializeComponent();
			Cargar();
			Estado = estado;
        }
		public Registrarse(int estado, int id)
		{
			InitializeComponent();
			Cargar();
			CargarEstudiante();
			Estado = estado;
			IdEstudiante = id;
		}
		public void CargarEstudiante()
		{
			try
			{
				cn.Open();
				query = "SELECT NumeroCelular, FechaNacimiento, Edad FROM ALUMNOS WHERE id_Alumno = " + IdEstudiante;
				SqlCommand select = new SqlCommand(query, cn);
				dr = select.ExecuteReader();
				if (dr.Read())
				{;
					txtTelefono.Text = dr["NumeroCelular"].ToString();
					txtEdad.Text = dr["Edad"].ToString();
					dtpFechaNacimiento.Value = Convert.ToDateTime(dr["FechaNacimiento"]);
					string nombreCompleto = dr["NombreAlumno"].ToString();
					string[] nombres = nombreCompleto.Split(' ');

					txtNombre1.Text = nombres.Length > 0 ? nombres[0] : "";
					txtNombre2.Text = nombres.Length > 1 ? nombres[1] : "";
					txtApellido1.Text = nombres.Length > 2 ? nombres[2] : "";
					txtApellido2.Text = nombres.Length > 3 ? nombres[3] : "";
				}
				else
				{
					MessageBox.Show("Hubo un error intente de nuevo...");
				}
				cn.Close();
			}
			catch(SqlException ex)
			{
				MessageBox.Show("Error: " + ex.Message);
			}
		}
		public void Cargar()
		{
			var materialSkinManager = MaterialSkinManager.Instance;
			materialSkinManager.AddFormToManage(this);
			materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
			materialSkinManager.ColorScheme = new ColorScheme(
			Primary.Green800, Primary.Green900, Primary.Green700, Accent.LightGreen200, TextShade.WHITE);
			foreach (Control c in this.Controls)
			{
				c.Font = new Font("Roboto", 14);
			}
			this.StartPosition = FormStartPosition.CenterScreen;
			Conexion con = new Conexion();
			cn = con.Get_Conexion();
			conexionString = con.Get_Conexion_String();
		}

		private void btnVolver_Click(object sender, EventArgs e)
		{
			if (Estado == 1)
			{
				Form1 inicio = new Form1();
				inicio.Show();
				this.Hide();
			}
			else if (Estado == 2)
			{
				Estudiante estudiante = new Estudiante(IdEstudiante);
				estudiante.Show();
				this.Hide();
			}
		}

		private void btnRegistrar_Click(object sender, EventArgs e)
		{
			if (Estado == 1)
			{
				//registrar uno nuevo
				try
				{
					string NombreCompleto = txtNombre1.Text.Trim() + " " + txtNombre2.Text.Trim() + " " +
											 txtApellido1.Text.Trim() + " " + txtApellido2.Text.Trim();

					// generar correo
					Random rnd = new Random();
					int indent = rnd.Next(1000, 9999);
					string Correo = txtNombre1.Text.Trim() + txtApellido1.Text.Trim() + "_" + indent.ToString() + "@Clases";

					// generar contraseña
					int diferencial = rnd.Next(1234, 9999);
					string Contra = txtNombre1.Text.ToUpper() + "_" + diferencial.ToString() + "_" + DateTime.Now.Year.ToString();

					using (SqlConnection cn = new SqlConnection(conexionString))
					{
						cn.Open();

						// Insertar alumno
						string queryAlumno = @"INSERT INTO ALUMNOS 
                               (NombreAlumno, CorreoElectronico, NumeroCelular, FechaNacimiento, Edad)
                               VALUES (@Nombre, @Correo, @Numero, @Fecha, @Edad)";

						using (SqlCommand insert = new SqlCommand(queryAlumno, cn))
						{
							insert.Parameters.AddWithValue("@Nombre", NombreCompleto);
							insert.Parameters.AddWithValue("@Correo", Correo);
							insert.Parameters.AddWithValue("@Numero", int.Parse(txtTelefono.Text));
							insert.Parameters.AddWithValue("@Fecha", dtpFechaNacimiento.Value);
							insert.Parameters.AddWithValue("@Edad", int.Parse(txtEdad.Text));

							if (insert.ExecuteNonQuery() > 0)
							{
								MessageBox.Show("Registro ingresado correctamente.");
								MessageBox.Show($"Su Correo de usuario es: {Correo}\nY su contraseña es: {Contra}", NombreCompleto);
							}
							else
							{
								MessageBox.Show("No se pudo ingresar el registro.");
								return;
							}
						}

						// Obtener id del alumno
						string IdPropietario = "";
						using (SqlCommand select = new SqlCommand("SELECT id_Alumno FROM ALUMNOS WHERE CorreoElectronico = @Correo", cn))
						{
							select.Parameters.AddWithValue("@Correo", Correo);
							using (SqlDataReader dr = select.ExecuteReader())
							{
								if (dr.Read())
								{
									IdPropietario = dr["id_Alumno"].ToString();
								}
							}
						}

						// Insertar cuenta
						string queryCuenta = @"INSERT INTO CUENTAS (NombreCuenta, Contra, NombrePropietario, Rango)
                               VALUES (@Nombre, @Contra, @Propi, @Rango)";

						using (SqlCommand insertCuenta = new SqlCommand(queryCuenta, cn))
						{
							insertCuenta.Parameters.AddWithValue("@Nombre", Correo);
							insertCuenta.Parameters.AddWithValue("@Contra", Contra);
							insertCuenta.Parameters.AddWithValue("@Propi", NombreCompleto);
							insertCuenta.Parameters.AddWithValue("@Rango", 1);

							if (insertCuenta.ExecuteNonQuery() > 0)
								MessageBox.Show("Se registró su cuenta exitosamente.");
							else
								MessageBox.Show("No se pudo registrar su cuenta.");
						}
					}

					// Descargar credenciales
					DialogResult result = MessageBox.Show("¿Desea descargar sus credenciales?",
														  "Confirmar descarga",
														  MessageBoxButtons.YesNo,
														  MessageBoxIcon.Question);

					if (result == DialogResult.Yes)
					{
						SaveFileDialog guardar = new SaveFileDialog
						{
							Filter = "Archivo de texto (*.txt)|*.txt",
							Title = "Sus Credenciales",
							FileName = "Datos_" + NombreCompleto + ".txt"
						};

						if (guardar.ShowDialog() == DialogResult.OK)
						{
							using (StreamWriter sw = new StreamWriter(guardar.FileName))
							{
								sw.WriteLine("Nombre: " + NombreCompleto);
								sw.WriteLine("Correo: " + Correo);
								sw.WriteLine("Contraseña: " + Contra);
							}
						}
					}
				}
				catch (SqlException ex)
				{
					MessageBox.Show("Error de SQL: " + ex.Message);
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error inesperado: " + ex.Message);
				}

			}
			else if(Estado == 2)
			{
				//actualizar el actual
				try
				{
					cn.Open();
					string NombreCompleto = txtNombre1.Text.Trim() + " " + txtNombre2.Text.Trim() + " " + txtApellido1.Text.Trim() + " " + txtApellido2.Text.Trim();
					query = "UPDATE ALUMNOS SET NombreAlumno = @Nombre, NumeroCelular = @Numero, FechaNacimiento = @Fecha, Edad = @Edad WHERE id_Alumno = @id";
					SqlCommand update = new SqlCommand(query, cn);
					update.Parameters.AddWithValue("@Nombre", NombreCompleto);
					update.Parameters.AddWithValue("@Numero", int.Parse(txtTelefono.Text));
					update.Parameters.AddWithValue("@Fecha", dtpFechaNacimiento.Value);
					update.Parameters.AddWithValue("@Edad", int.Parse(txtEdad.Text));
					update.Parameters.AddWithValue("@id", IdEstudiante);
					int filaAfectada = update.ExecuteNonQuery();
					if (filaAfectada > 0)
					{
						MessageBox.Show("Sus Credenciales se matienen Igual \tSi desea Mas informacion contacte a un administrador","Registro Actualizado correctamente");
					}
					else
					{
						MessageBox.Show("No se pudo Actualizar el registro");
					}

					cn.Close();
				}
				catch(SqlException ex)
				{
					MessageBox.Show("Error: " + ex.Message);
				}
			}
		}

		private void btnCancelar_Click(object sender, EventArgs e)
		{
			if (Estado == 1)
			{
				txtApellido1.Text = "";
				txtApellido2.Text = "";
				txtNombre1.Text = "";
				txtNombre2.Text = "";
				txtEdad.Text = "";
				txtTelefono.Text = "";
				dtpFechaNacimiento.Value = DateTime.Now;
			}
			else if (Estado == 2)
			{
				Estudiante estudiante = new Estudiante(IdEstudiante);
				estudiante.Show();
				this.Hide();
			}
			
		}
	}
}
