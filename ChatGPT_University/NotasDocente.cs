using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace ChatGPT_University
{
	public partial class NotasDocente : MaterialForm
	{
		private int IdDocente;
		private int idMateria;
		private string query;
		private int accion = 0;
		private SqlConnection cn;
		private SqlDataReader dr;

		public NotasDocente(int id)
		{
			InitializeComponent();

			// 🎨 Configuración de tema MaterialSkin
			var skin = MaterialSkinManager.Instance;
			skin.AddFormToManage(this);
			skin.Theme = MaterialSkinManager.Themes.LIGHT;
			skin.ColorScheme = new ColorScheme(
				Primary.Green800, Primary.Green900,
				Primary.Green700, Accent.LightGreen200, TextShade.WHITE);

			foreach (Control c in Controls)
				c.Font = new Font("Roboto", 14);

			IdDocente = id;
			cn = new Conexion().Get_Conexion();
			ObtenerMateriaDelDocente();

			// Estado inicial
			btnActualizar.Enabled = false;
			btnBorrar.Enabled = false;
			btnSubir.Enabled = false;
		}

		// 🔹 Obtiene la materia impartida por el docente
		private void ObtenerMateriaDelDocente()
		{
			try
			{
				using (SqlCommand cmd = new SqlCommand(
					"SELECT id_MateriaImpartida FROM DOCENTES WHERE id_Docente = @idDocente", cn))
				{
					cmd.Parameters.AddWithValue("@idDocente", IdDocente);
					cn.Open();
					object result = cmd.ExecuteScalar();
					if (result != null)
						idMateria = Convert.ToInt32(result);
					else
						MessageBox.Show("No se encontró la materia asignada a este docente.");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al obtener materia: " + ex.Message);
			}
			finally
			{
				if (cn.State == ConnectionState.Open)
					cn.Close();
			}
		}

		// 🔹 Buscar registros del alumno
		private void btnRegistrosBuscar_Click(object sender, EventArgs e)
		{
			btnBuscar.Enabled = true;

			try
			{
				DataTable dt = new DataTable();

				using (SqlCommand cmd = new SqlCommand(
					@"SELECT id_RegistroCalificacion, Calificacion 
				  FROM CALIFICACIONES
				  WHERE id_Alumno = @idAlumno AND id_Materias = @idMateria", cn))
				{
					cmd.Parameters.AddWithValue("@idAlumno", int.Parse(txtCodigoAlu.Text));
					cmd.Parameters.AddWithValue("@idMateria", idMateria);

					using (SqlDataAdapter da = new SqlDataAdapter(cmd))
						da.Fill(dt);
				}

				if (dt.Rows.Count > 0)
				{
					// ✅ El alumno tiene notas registradas
					cbRegistros.DataSource = dt;
					cbRegistros.DisplayMember = "Calificacion";
					cbRegistros.ValueMember = "id_RegistroCalificacion";

					MessageBox.Show("Se encontraron notas del alumno.");

					btnActualizar.Enabled = true;
					btnBorrar.Enabled = true;
					btnSubir.Enabled = false;

					MostrarGrupo(gbInformacion);
					accion = 1;
				}
				else
				{
					// ⚠️ No hay notas, preparar para subir nueva
					string nombreAlumno = ObtenerNombreAlumno(int.Parse(txtCodigoAlu.Text));
					string nombreMateria = ObtenerNombreMateria();

					if (nombreAlumno != null)
					{
						lblAlumnoS.Text = nombreAlumno;
						lblMateriaS.Text = nombreMateria;
						MessageBox.Show("El alumno no tiene notas registradas. Puedes ingresar una nueva.");

						btnSubir.Enabled = true;
						btnActualizar.Enabled = false;
						btnBorrar.Enabled = false;

						MostrarGrupo(gbSubir);
						accion = 2;
					}
					else
					{
						MessageBox.Show("No se encontró el alumno especificado.");
					}
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al buscar registros: " + ex.Message);
			}
		}

		// 🔹 Obtener nombre del alumno
		private string ObtenerNombreAlumno(int idAlumno)
		{
			try
			{
				using (SqlCommand cmd = new SqlCommand(
					"SELECT NombreAlumno FROM ALUMNOS WHERE id_Alumno = @idAlumno", cn))
				{
					cmd.Parameters.AddWithValue("@idAlumno", idAlumno);
					cn.Open();
					object result = cmd.ExecuteScalar();
					return result?.ToString();
				}
			}
			catch
			{
				return null;
			}
			finally
			{
				if (cn.State == ConnectionState.Open)
					cn.Close();
			}
		}

		// 🔹 Obtener nombre de la materia
		private string ObtenerNombreMateria()
		{
			try
			{
				using (SqlCommand cmd = new SqlCommand(
					"SELECT NombreMateria FROM MATERIAS WHERE id_Materias = @id", cn))
				{
					cmd.Parameters.AddWithValue("@id", idMateria);
					cn.Open();
					object result = cmd.ExecuteScalar();
					return result != null ? result.ToString() : "Materia desconocida";
				}
			}
			catch
			{
				return "Materia desconocida";
			}
			finally
			{
				if (cn.State == ConnectionState.Open)
					cn.Close();
			}
		}

		// 🔹 Cambiar el grupo visible
		private void MostrarGrupo(GroupBox grupo)
		{
			gbInformacion.Visible = false;
			gbActualizarDatos.Visible = false;
			gbBorrar.Visible = false;
			gbSubir.Visible = false;

			grupo.Visible = true;
			grupo.BringToFront();
			btnAceptar.Enabled = true;
			btnCancelar.Enabled = true;
		}

		// 🔹 Acciones del menú
		private void btnBuscar_Click(object sender, EventArgs e)
		{
			MostrarGrupo(gbInformacion);
			accion = 1;
		}

		private void btnSubir_Click(object sender, EventArgs e)
		{
			MostrarGrupo(gbSubir);
			accion = 2;
		}

		private void btnActualizar_Click(object sender, EventArgs e)
		{
			MostrarGrupo(gbActualizarDatos);
			accion = 3;
		}

		private void btnBorrar_Click(object sender, EventArgs e)
		{
			MostrarGrupo(gbBorrar);
			accion = 4;
		}

		private void btnLimpiar_Click(object sender, EventArgs e)
		{
			gbInformacion.Visible = false;
			gbActualizarDatos.Visible = false;
			gbBorrar.Visible = false;
			gbSubir.Visible = false;

			btnBuscar.Enabled = true;
			btnActualizar.Enabled = false;
			btnBorrar.Enabled = false;
			btnLimpiar.Enabled = false;
			btnSubir.Enabled = false;
		}

		// 🔹 Botón aceptar — ejecuta la acción activa
		private void btnAceptar_Click(object sender, EventArgs e)
		{
			try
			{
				switch (accion)
				{
					case 1:
						BuscarRegistro();
						break;
					case 2:
						InsertarNota();
						break;
					case 3:
						ActualizarNota();
						break;
					case 4:
						EliminarNota();
						break;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al ejecutar acción: " + ex.Message);
			}
		}

		// 🔹 Buscar nota específica
		private void BuscarRegistro()
		{
			using (SqlCommand cmd = new SqlCommand(
				@"SELECT c.id_RegistroCalificacion, a.NombreAlumno, c.Calificacion, m.NombreMateria
			  FROM CALIFICACIONES c
			  INNER JOIN ALUMNOS a ON a.id_Alumno = c.id_Alumno
			  INNER JOIN MATERIAS m ON m.id_Materia = c.id_Materias
			  WHERE c.id_RegistroCalificacion = @idRegistro AND c.id_Materias = @idMateria", cn))
			{
				cmd.Parameters.AddWithValue("@idRegistro", cbRegistros.SelectedValue);
				cmd.Parameters.AddWithValue("@idMateria", idMateria);

				cn.Open();
				dr = cmd.ExecuteReader();
				if (dr.Read())
				{
					lblRegistro.Text = dr["id_RegistroCalificacion"].ToString();
					lblAlumno.Text = dr["NombreAlumno"].ToString();
					lblNota.Text = dr["Calificacion"].ToString();
					lblMateria.Text = dr["NombreMateria"].ToString();

					lblAlumnoS.Text = dr["NombreAlumno"].ToString();
					lblMateriaS.Text = dr["NombreMateria"].ToString();
					lblRegistroA.Text = dr["id_RegistroCalificacion"].ToString();
					lblAlumnoA.Text = dr["NombreAlumno"].ToString();
					lblMateriaA.Text = dr["NombreMateria"].ToString();

					txtCodigoB.Text = dr["id_RegistroCalificacion"].ToString();
					lblAlumnoB.Text = dr["NombreAlumno"].ToString();
					lblNotaB.Text = dr["Calificacion"].ToString();
					lblMateriaB.Text = dr["NombreMateria"].ToString();

					btnActualizar.Enabled = true;
					btnBorrar.Enabled = true;
				}
				else
				{
					MessageBox.Show("No se encontró el registro seleccionado.");
					btnActualizar.Enabled = false;
					btnBorrar.Enabled = false;
				}
			}

			cn.Close();
		}

		// 🔹 Insertar nota
		private void InsertarNota()
		{
			using (SqlCommand cmd = new SqlCommand(
				@"INSERT INTO CALIFICACIONES (id_Alumno, id_Materias, Calificacion)
			  VALUES (@idAlumno, @idMateria, @calificacion)", cn))
			{
				cmd.Parameters.AddWithValue("@idAlumno", int.Parse(txtCodigoAlu.Text));
				cmd.Parameters.AddWithValue("@idMateria", idMateria);
				cmd.Parameters.AddWithValue("@calificacion", int.Parse(txtNotaS.Text));

				cn.Open();
				cmd.ExecuteNonQuery();
				MessageBox.Show("Nota agregada correctamente.");
				btnActualizar.Enabled = true;
				btnBorrar.Enabled = true;
				btnSubir.Enabled = false;
			}

			cn.Close();
		}

		// 🔹 Actualizar nota
		private void ActualizarNota()
		{
			using (SqlCommand cmd = new SqlCommand(
				@"UPDATE CALIFICACIONES SET Calificacion = @calificacion
			  WHERE id_RegistroCalificacion = @idRegistro AND id_Materias = @idMateria", cn))
			{
				cmd.Parameters.AddWithValue("@calificacion", int.Parse(txtNotaA.Text));
				cmd.Parameters.AddWithValue("@idRegistro", cbRegistros.SelectedValue);
				cmd.Parameters.AddWithValue("@idMateria", idMateria);

				cn.Open();
				cmd.ExecuteNonQuery();
				MessageBox.Show("Nota modificada correctamente.");
			}

			cn.Close();
		}

		// 🔹 Eliminar nota
		private void EliminarNota()
		{
			using (SqlCommand cmd = new SqlCommand(
				@"DELETE FROM CALIFICACIONES 
			  WHERE id_RegistroCalificacion = @idRegistro AND id_Materias = @idMateria", cn))
			{
				cmd.Parameters.AddWithValue("@idRegistro", cbRegistros.SelectedValue);
				cmd.Parameters.AddWithValue("@idMateria", idMateria);

				cn.Open();
				cmd.ExecuteNonQuery();
				MessageBox.Show("Nota eliminada correctamente.");
				btnActualizar.Enabled = false;
				btnBorrar.Enabled = false;
				btnSubir.Enabled = true;
			}

			cn.Close();
		}

		private void btnCancelar_Click(object sender, EventArgs e)
		{
			Docentes docentes = new Docentes(IdDocente);
			docentes.Show();
			this.Hide();
		}
		private void btnVolver_Click(object sender, EventArgs e)
		{
			Docentes docentes = new Docentes(IdDocente);
			docentes.Show();
			this.Hide();
		}
	}
}
