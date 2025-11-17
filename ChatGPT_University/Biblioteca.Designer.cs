namespace ChatGPT_University
{
	partial class Biblioteca
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.label2 = new System.Windows.Forms.Label();
			this.dgvLibros = new System.Windows.Forms.DataGridView();
			this.txtNombreLibro = new MaterialSkin.Controls.MaterialTextBox();
			this.btnBuscarLibro = new MaterialSkin.Controls.MaterialButton();
			this.btnVolver = new MaterialSkin.Controls.MaterialButton();
			((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).BeginInit();
			this.SuspendLayout();
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(10, 75);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(176, 25);
			this.label2.TabIndex = 1;
			this.label2.Text = "Nombre del Libro";
			// 
			// dgvLibros
			// 
			this.dgvLibros.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvLibros.Location = new System.Drawing.Point(15, 186);
			this.dgvLibros.Name = "dgvLibros";
			this.dgvLibros.Size = new System.Drawing.Size(453, 213);
			this.dgvLibros.TabIndex = 4;
			// 
			// txtNombreLibro
			// 
			this.txtNombreLibro.AnimateReadOnly = false;
			this.txtNombreLibro.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.txtNombreLibro.Depth = 0;
			this.txtNombreLibro.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
			this.txtNombreLibro.LeadingIcon = null;
			this.txtNombreLibro.Location = new System.Drawing.Point(15, 112);
			this.txtNombreLibro.MaxLength = 50;
			this.txtNombreLibro.MouseState = MaterialSkin.MouseState.OUT;
			this.txtNombreLibro.Multiline = false;
			this.txtNombreLibro.Name = "txtNombreLibro";
			this.txtNombreLibro.Size = new System.Drawing.Size(285, 50);
			this.txtNombreLibro.TabIndex = 7;
			this.txtNombreLibro.Text = "";
			this.txtNombreLibro.TrailingIcon = null;
			// 
			// btnBuscarLibro
			// 
			this.btnBuscarLibro.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.btnBuscarLibro.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
			this.btnBuscarLibro.Depth = 0;
			this.btnBuscarLibro.HighEmphasis = true;
			this.btnBuscarLibro.Icon = null;
			this.btnBuscarLibro.Location = new System.Drawing.Point(307, 112);
			this.btnBuscarLibro.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
			this.btnBuscarLibro.MouseState = MaterialSkin.MouseState.HOVER;
			this.btnBuscarLibro.Name = "btnBuscarLibro";
			this.btnBuscarLibro.NoAccentTextColor = System.Drawing.Color.Empty;
			this.btnBuscarLibro.Size = new System.Drawing.Size(77, 36);
			this.btnBuscarLibro.TabIndex = 8;
			this.btnBuscarLibro.Text = "Buscar";
			this.btnBuscarLibro.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
			this.btnBuscarLibro.UseAccentColor = false;
			this.btnBuscarLibro.UseVisualStyleBackColor = true;
			this.btnBuscarLibro.Click += new System.EventHandler(this.btnBuscarLibro_Click);
			// 
			// btnVolver
			// 
			this.btnVolver.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.btnVolver.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
			this.btnVolver.Depth = 0;
			this.btnVolver.HighEmphasis = true;
			this.btnVolver.Icon = null;
			this.btnVolver.Location = new System.Drawing.Point(392, 112);
			this.btnVolver.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
			this.btnVolver.MouseState = MaterialSkin.MouseState.HOVER;
			this.btnVolver.Name = "btnVolver";
			this.btnVolver.NoAccentTextColor = System.Drawing.Color.Empty;
			this.btnVolver.Size = new System.Drawing.Size(76, 36);
			this.btnVolver.TabIndex = 9;
			this.btnVolver.Text = "Volver";
			this.btnVolver.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
			this.btnVolver.UseAccentColor = false;
			this.btnVolver.UseVisualStyleBackColor = true;
			this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
			// 
			// Biblioteca
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.SeaGreen;
			this.ClientSize = new System.Drawing.Size(483, 415);
			this.Controls.Add(this.btnVolver);
			this.Controls.Add(this.btnBuscarLibro);
			this.Controls.Add(this.txtNombreLibro);
			this.Controls.Add(this.dgvLibros);
			this.Controls.Add(this.label2);
			this.Name = "Biblioteca";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Biblioteca";
			((System.ComponentModel.ISupportInitialize)(this.dgvLibros)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.DataGridView dgvLibros;
		private MaterialSkin.Controls.MaterialTextBox txtNombreLibro;
		private MaterialSkin.Controls.MaterialButton btnBuscarLibro;
		private MaterialSkin.Controls.MaterialButton btnVolver;
	}
}