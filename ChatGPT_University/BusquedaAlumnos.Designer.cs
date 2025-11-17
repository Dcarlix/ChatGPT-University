namespace ChatGPT_University
{
	partial class BusquedaAlumnos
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
			this.dgvNotas = new System.Windows.Forms.DataGridView();
			this.groupBox1 = new System.Windows.Forms.GroupBox();
			this.lblTelefono = new System.Windows.Forms.Label();
			this.lblEdad = new System.Windows.Forms.Label();
			this.lblNombre = new System.Windows.Forms.Label();
			this.label7 = new System.Windows.Forms.Label();
			this.label5 = new System.Windows.Forms.Label();
			this.label4 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.txtCodigoAlu = new MaterialSkin.Controls.MaterialTextBox();
			this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
			this.btnBuscar = new MaterialSkin.Controls.MaterialButton();
			this.btnVolver = new MaterialSkin.Controls.MaterialButton();
			((System.ComponentModel.ISupportInitialize)(this.dgvNotas)).BeginInit();
			this.groupBox1.SuspendLayout();
			this.SuspendLayout();
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(18, 93);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(142, 24);
			this.label2.TabIndex = 1;
			this.label2.Text = "Codigo Alumno";
			// 
			// dgvNotas
			// 
			this.dgvNotas.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvNotas.Location = new System.Drawing.Point(19, 129);
			this.dgvNotas.Name = "dgvNotas";
			this.dgvNotas.Size = new System.Drawing.Size(395, 145);
			this.dgvNotas.TabIndex = 7;
			// 
			// groupBox1
			// 
			this.groupBox1.Controls.Add(this.lblTelefono);
			this.groupBox1.Controls.Add(this.lblEdad);
			this.groupBox1.Controls.Add(this.lblNombre);
			this.groupBox1.Controls.Add(this.label7);
			this.groupBox1.Controls.Add(this.label5);
			this.groupBox1.Controls.Add(this.label4);
			this.groupBox1.Controls.Add(this.label3);
			this.groupBox1.Controls.Add(this.dgvNotas);
			this.groupBox1.Location = new System.Drawing.Point(22, 203);
			this.groupBox1.Name = "groupBox1";
			this.groupBox1.Size = new System.Drawing.Size(437, 293);
			this.groupBox1.TabIndex = 8;
			this.groupBox1.TabStop = false;
			this.groupBox1.Text = "Datos del Alumno";
			// 
			// lblTelefono
			// 
			this.lblTelefono.AutoSize = true;
			this.lblTelefono.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTelefono.Location = new System.Drawing.Point(283, 66);
			this.lblTelefono.Name = "lblTelefono";
			this.lblTelefono.Size = new System.Drawing.Size(60, 20);
			this.lblTelefono.TabIndex = 17;
			this.lblTelefono.Text = "label12";
			// 
			// lblEdad
			// 
			this.lblEdad.AutoSize = true;
			this.lblEdad.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblEdad.Location = new System.Drawing.Point(101, 66);
			this.lblEdad.Name = "lblEdad";
			this.lblEdad.Size = new System.Drawing.Size(51, 20);
			this.lblEdad.TabIndex = 14;
			this.lblEdad.Text = "label9";
			// 
			// lblNombre
			// 
			this.lblNombre.AutoSize = true;
			this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNombre.Location = new System.Drawing.Point(101, 29);
			this.lblNombre.Name = "lblNombre";
			this.lblNombre.Size = new System.Drawing.Size(51, 20);
			this.lblNombre.TabIndex = 13;
			this.lblNombre.Text = "label8";
			// 
			// label7
			// 
			this.label7.AutoSize = true;
			this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label7.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.label7.Location = new System.Drawing.Point(192, 66);
			this.label7.Name = "label7";
			this.label7.Size = new System.Drawing.Size(85, 24);
			this.label7.TabIndex = 12;
			this.label7.Text = "Telefono";
			// 
			// label5
			// 
			this.label5.AutoSize = true;
			this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.label5.Location = new System.Drawing.Point(184, 102);
			this.label5.Name = "label5";
			this.label5.Size = new System.Drawing.Size(58, 24);
			this.label5.TabIndex = 10;
			this.label5.Text = "Notas";
			// 
			// label4
			// 
			this.label4.AutoSize = true;
			this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.label4.Location = new System.Drawing.Point(16, 66);
			this.label4.Name = "label4";
			this.label4.Size = new System.Drawing.Size(55, 24);
			this.label4.TabIndex = 9;
			this.label4.Text = "Edad";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.label3.Location = new System.Drawing.Point(16, 29);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(79, 24);
			this.label3.TabIndex = 8;
			this.label3.Text = "Nombre";
			// 
			// txtCodigoAlu
			// 
			this.txtCodigoAlu.AnimateReadOnly = false;
			this.txtCodigoAlu.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.txtCodigoAlu.Depth = 0;
			this.txtCodigoAlu.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
			this.txtCodigoAlu.LeadingIcon = null;
			this.txtCodigoAlu.Location = new System.Drawing.Point(175, 80);
			this.txtCodigoAlu.MaxLength = 50;
			this.txtCodigoAlu.MouseState = MaterialSkin.MouseState.OUT;
			this.txtCodigoAlu.Multiline = false;
			this.txtCodigoAlu.Name = "txtCodigoAlu";
			this.txtCodigoAlu.Size = new System.Drawing.Size(112, 50);
			this.txtCodigoAlu.TabIndex = 9;
			this.txtCodigoAlu.Text = "";
			this.txtCodigoAlu.TrailingIcon = null;
			// 
			// btnLimpiar
			// 
			this.btnLimpiar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.btnLimpiar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
			this.btnLimpiar.Depth = 0;
			this.btnLimpiar.HighEmphasis = true;
			this.btnLimpiar.Icon = null;
			this.btnLimpiar.Location = new System.Drawing.Point(311, 89);
			this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
			this.btnLimpiar.MouseState = MaterialSkin.MouseState.HOVER;
			this.btnLimpiar.Name = "btnLimpiar";
			this.btnLimpiar.NoAccentTextColor = System.Drawing.Color.Empty;
			this.btnLimpiar.Size = new System.Drawing.Size(64, 36);
			this.btnLimpiar.TabIndex = 10;
			this.btnLimpiar.Text = "X";
			this.btnLimpiar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
			this.btnLimpiar.UseAccentColor = false;
			this.btnLimpiar.UseVisualStyleBackColor = true;
			this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
			// 
			// btnBuscar
			// 
			this.btnBuscar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.btnBuscar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
			this.btnBuscar.Depth = 0;
			this.btnBuscar.HighEmphasis = true;
			this.btnBuscar.Icon = null;
			this.btnBuscar.Location = new System.Drawing.Point(22, 147);
			this.btnBuscar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
			this.btnBuscar.MouseState = MaterialSkin.MouseState.HOVER;
			this.btnBuscar.Name = "btnBuscar";
			this.btnBuscar.NoAccentTextColor = System.Drawing.Color.Empty;
			this.btnBuscar.Size = new System.Drawing.Size(77, 36);
			this.btnBuscar.TabIndex = 11;
			this.btnBuscar.Text = "Buscar";
			this.btnBuscar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
			this.btnBuscar.UseAccentColor = false;
			this.btnBuscar.UseVisualStyleBackColor = true;
			this.btnBuscar.Click += new System.EventHandler(this.btnBuscar_Click);
			// 
			// btnVolver
			// 
			this.btnVolver.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.btnVolver.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
			this.btnVolver.Depth = 0;
			this.btnVolver.HighEmphasis = true;
			this.btnVolver.Icon = null;
			this.btnVolver.Location = new System.Drawing.Point(114, 147);
			this.btnVolver.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
			this.btnVolver.MouseState = MaterialSkin.MouseState.HOVER;
			this.btnVolver.Name = "btnVolver";
			this.btnVolver.NoAccentTextColor = System.Drawing.Color.Empty;
			this.btnVolver.Size = new System.Drawing.Size(76, 36);
			this.btnVolver.TabIndex = 12;
			this.btnVolver.Text = "Volver";
			this.btnVolver.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
			this.btnVolver.UseAccentColor = false;
			this.btnVolver.UseVisualStyleBackColor = true;
			this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
			// 
			// BusquedaAlumnos
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.SeaGreen;
			this.ClientSize = new System.Drawing.Size(483, 516);
			this.Controls.Add(this.btnVolver);
			this.Controls.Add(this.btnBuscar);
			this.Controls.Add(this.btnLimpiar);
			this.Controls.Add(this.txtCodigoAlu);
			this.Controls.Add(this.groupBox1);
			this.Controls.Add(this.label2);
			this.Name = "BusquedaAlumnos";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Busqueda de Alumnos";
			((System.ComponentModel.ISupportInitialize)(this.dgvNotas)).EndInit();
			this.groupBox1.ResumeLayout(false);
			this.groupBox1.PerformLayout();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.DataGridView dgvNotas;
		private System.Windows.Forms.GroupBox groupBox1;
		private System.Windows.Forms.Label lblTelefono;
		private System.Windows.Forms.Label lblEdad;
		private System.Windows.Forms.Label lblNombre;
		private System.Windows.Forms.Label label7;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.Label label3;
		private MaterialSkin.Controls.MaterialTextBox txtCodigoAlu;
		private MaterialSkin.Controls.MaterialButton btnLimpiar;
		private MaterialSkin.Controls.MaterialButton btnBuscar;
		private MaterialSkin.Controls.MaterialButton btnVolver;
	}
}