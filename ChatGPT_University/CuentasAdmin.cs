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
    public partial class CuentasAdmin: MaterialForm
    {
		int accion;
		string query = "";
		SqlConnection cn;
		SqlDataAdapter da;
		SqlDataReader dr;
		public CuentasAdmin()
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
			txtNombre.Text = "";
			txtContra.Text = "";
			txtPropietario.Text = "";
			txtRango.Text = "";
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
			query = "SELECT * FROM CUENTAS WHERE id_Cuenta = @id";
			AceptarOCancelar();
		}

		private void btnAgregar_Click(object sender, EventArgs e)
		{
			accion = 2;
			query = "INSERT INTO CUENTAS (NombreCuenta, Contra, NombrePropietario, Rango)" +
				"VALUES (@Nombre, @Contra, @Propi, @Rango)";
			AceptarOCancelar();
		}

		private void btnActualizar_Click(object sender, EventArgs e)
		{
			accion = 3;
			query = "UPDATE CUENTAS SET NombreCuenta = @Nombre, Contra = @Contra, NombrePropietario = @Propi, Rango = @Rango WHERE id_Cuenta = @id";
			AceptarOCancelar();
		}

		private void btnBorrar_Click(object sender, EventArgs e)
		{
			accion = 4;
			query = "DELETE FROM CUENTAS WHERE id_Cuenta = @id";
			AceptarOCancelar();
		}

		private void btnLimpiar_Click(object sender, EventArgs e)
		{
			Limpiar();
		}

		private void btnCancelar_Click(object sender, EventArgs e)
		{
			Reset();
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
							txtNombre.Text = dr["NombreCuenta"].ToString();
							txtContra.Text = dr["Contra"].ToString();
							txtPropietario.Text = dr["NombrePropietario"].ToString();
							txtRango.Text = dr["Rango"].ToString();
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
						insert.Parameters.AddWithValue("@Contra", txtContra.Text);
						insert.Parameters.AddWithValue("@Propi", txtPropietario.Text);
						insert.Parameters.AddWithValue("@Rango", int.Parse(txtRango.Text));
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
						update.Parameters.AddWithValue("@Contra", txtContra.Text);
						update.Parameters.AddWithValue("@Propi", txtPropietario.Text);
						update.Parameters.AddWithValue("@Rango", int.Parse(txtRango.Text));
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
	}
}
