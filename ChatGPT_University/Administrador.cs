using MaterialSkin.Controls;
using MaterialSkin;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatGPT_University
{
    public partial class Administrador: MaterialForm
    {
        public Administrador()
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
		}
		void Navegar(Form form)
		{
			form.Show();
			this.Hide();
		}

		private void btnAlumnos_Click(object sender, EventArgs e)
		{
			AlumnosAdmin alumnosAdmin = new AlumnosAdmin();
			alumnosAdmin.Show();
			this.Hide();
		}

		private void btnDocentes_Click(object sender, EventArgs e)
		{
			DocentesAdmin docentesAdmin = new DocentesAdmin();
			Navegar(docentesAdmin);
		}

		private void btnNotas_Click(object sender, EventArgs e)
		{
			NotasAdmin notasAdmin = new NotasAdmin();
			Navegar(notasAdmin);
		}

		private void btnMaterias_Click(object sender, EventArgs e)
		{
			MateriasAdmin materiasAdmin = new MateriasAdmin();
			Navegar(materiasAdmin);
		}

		private void btnMatriculas_Click(object sender, EventArgs e)
		{
			MatriculasAdmin matriculasAdmin = new MatriculasAdmin();
			Navegar(matriculasAdmin);
		}

		private void btnLibros_Click(object sender, EventArgs e)
		{
			LibrosAdmin librosAdmin = new LibrosAdmin();
			Navegar(librosAdmin);
		}

		private void btnCuentas_Click(object sender, EventArgs e)
		{
			CuentasAdmin cuentasAdmin = new CuentasAdmin();
			Navegar(cuentasAdmin);
		}

		private void btnVolver_Click(object sender, EventArgs e)
		{
			Form1 inicio = new Form1();
			Navegar(inicio);
		}
	}
}
