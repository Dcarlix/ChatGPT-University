namespace ChatGPT_University
{
	partial class Form1
	{
		/// <summary>
		/// Variable del diseñador necesaria.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Limpiar los recursos que se estén usando.
		/// </summary>
		/// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Código generado por el Diseñador de Windows Forms

		/// <summary>
		/// Método necesario para admitir el Diseñador. No se puede modificar
		/// el contenido de este método con el editor de código.
		/// </summary>
		private void InitializeComponent()
		{
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			this.label2 = new System.Windows.Forms.Label();
			this.label3 = new System.Windows.Forms.Label();
			this.lnkRegistrarse = new System.Windows.Forms.Label();
			this.txtCorreo = new MaterialSkin.Controls.MaterialTextBox();
			this.txtClave = new MaterialSkin.Controls.MaterialTextBox();
			this.btnSalir = new MaterialSkin.Controls.MaterialButton();
			this.btnIngresar = new MaterialSkin.Controls.MaterialButton();
			this.btnVerContraseña = new MaterialSkin.Controls.MaterialButton();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// pictureBox1
			// 
			this.pictureBox1.BackColor = System.Drawing.Color.White;
			this.pictureBox1.Image = global::ChatGPT_University.Properties.Resources.ChatGPT_Image_13_may_2025__21_02_47;
			this.pictureBox1.Location = new System.Drawing.Point(126, 67);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(206, 190);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
			this.pictureBox1.TabIndex = 0;
			this.pictureBox1.TabStop = false;
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.Location = new System.Drawing.Point(39, 289);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(68, 24);
			this.label2.TabIndex = 2;
			this.label2.Text = "Correo";
			// 
			// label3
			// 
			this.label3.AutoSize = true;
			this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label3.Location = new System.Drawing.Point(39, 344);
			this.label3.Name = "label3";
			this.label3.Size = new System.Drawing.Size(57, 24);
			this.label3.TabIndex = 3;
			this.label3.Text = "Clave";
			// 
			// lnkRegistrarse
			// 
			this.lnkRegistrarse.AutoSize = true;
			this.lnkRegistrarse.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Italic | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lnkRegistrarse.ForeColor = System.Drawing.Color.Navy;
			this.lnkRegistrarse.Location = new System.Drawing.Point(174, 404);
			this.lnkRegistrarse.Name = "lnkRegistrarse";
			this.lnkRegistrarse.Size = new System.Drawing.Size(122, 25);
			this.lnkRegistrarse.TabIndex = 8;
			this.lnkRegistrarse.Text = "Registrarse";
			this.lnkRegistrarse.Click += new System.EventHandler(this.lnkRegistrarse_Click);
			// 
			// txtCorreo
			// 
			this.txtCorreo.AnimateReadOnly = false;
			this.txtCorreo.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.txtCorreo.Depth = 0;
			this.txtCorreo.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
			this.txtCorreo.LeadingIcon = null;
			this.txtCorreo.Location = new System.Drawing.Point(113, 276);
			this.txtCorreo.MaxLength = 50;
			this.txtCorreo.MouseState = MaterialSkin.MouseState.OUT;
			this.txtCorreo.Multiline = false;
			this.txtCorreo.Name = "txtCorreo";
			this.txtCorreo.Size = new System.Drawing.Size(297, 50);
			this.txtCorreo.TabIndex = 10;
			this.txtCorreo.Text = "";
			this.txtCorreo.TrailingIcon = null;
			// 
			// txtClave
			// 
			this.txtClave.AnimateReadOnly = false;
			this.txtClave.BorderStyle = System.Windows.Forms.BorderStyle.None;
			this.txtClave.Depth = 0;
			this.txtClave.Font = new System.Drawing.Font("Roboto", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
			this.txtClave.LeadingIcon = null;
			this.txtClave.Location = new System.Drawing.Point(113, 332);
			this.txtClave.MaxLength = 50;
			this.txtClave.MouseState = MaterialSkin.MouseState.OUT;
			this.txtClave.Multiline = false;
			this.txtClave.Name = "txtClave";
			this.txtClave.Password = true;
			this.txtClave.Size = new System.Drawing.Size(219, 50);
			this.txtClave.TabIndex = 11;
			this.txtClave.Text = "";
			this.txtClave.TrailingIcon = null;
			// 
			// btnSalir
			// 
			this.btnSalir.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.btnSalir.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
			this.btnSalir.Depth = 0;
			this.btnSalir.HighEmphasis = true;
			this.btnSalir.Icon = null;
			this.btnSalir.Location = new System.Drawing.Point(383, 401);
			this.btnSalir.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
			this.btnSalir.MouseState = MaterialSkin.MouseState.HOVER;
			this.btnSalir.Name = "btnSalir";
			this.btnSalir.NoAccentTextColor = System.Drawing.Color.Empty;
			this.btnSalir.Size = new System.Drawing.Size(64, 36);
			this.btnSalir.TabIndex = 12;
			this.btnSalir.Text = "Salir";
			this.btnSalir.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
			this.btnSalir.UseAccentColor = false;
			this.btnSalir.UseVisualStyleBackColor = true;
			this.btnSalir.Click += new System.EventHandler(this.btnSalir_Click);
			// 
			// btnIngresar
			// 
			this.btnIngresar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.btnIngresar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
			this.btnIngresar.Depth = 0;
			this.btnIngresar.HighEmphasis = true;
			this.btnIngresar.Icon = null;
			this.btnIngresar.Location = new System.Drawing.Point(7, 401);
			this.btnIngresar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
			this.btnIngresar.MouseState = MaterialSkin.MouseState.HOVER;
			this.btnIngresar.Name = "btnIngresar";
			this.btnIngresar.NoAccentTextColor = System.Drawing.Color.Empty;
			this.btnIngresar.Size = new System.Drawing.Size(91, 36);
			this.btnIngresar.TabIndex = 13;
			this.btnIngresar.Text = "Ingresar";
			this.btnIngresar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
			this.btnIngresar.UseAccentColor = false;
			this.btnIngresar.UseVisualStyleBackColor = true;
			this.btnIngresar.Click += new System.EventHandler(this.btnIngresar_Click);
			// 
			// btnVerContraseña
			// 
			this.btnVerContraseña.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.btnVerContraseña.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
			this.btnVerContraseña.Depth = 0;
			this.btnVerContraseña.HighEmphasis = true;
			this.btnVerContraseña.Icon = null;
			this.btnVerContraseña.Location = new System.Drawing.Point(339, 335);
			this.btnVerContraseña.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
			this.btnVerContraseña.MouseState = MaterialSkin.MouseState.HOVER;
			this.btnVerContraseña.Name = "btnVerContraseña";
			this.btnVerContraseña.NoAccentTextColor = System.Drawing.Color.Empty;
			this.btnVerContraseña.Size = new System.Drawing.Size(64, 36);
			this.btnVerContraseña.TabIndex = 14;
			this.btnVerContraseña.Text = "Ver";
			this.btnVerContraseña.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
			this.btnVerContraseña.UseAccentColor = false;
			this.btnVerContraseña.UseVisualStyleBackColor = true;
			this.btnVerContraseña.Click += new System.EventHandler(this.btnVerContraseña_Click_1);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.SeaGreen;
			this.ClientSize = new System.Drawing.Size(454, 446);
			this.Controls.Add(this.btnVerContraseña);
			this.Controls.Add(this.btnIngresar);
			this.Controls.Add(this.btnSalir);
			this.Controls.Add(this.txtClave);
			this.Controls.Add(this.txtCorreo);
			this.Controls.Add(this.lnkRegistrarse);
			this.Controls.Add(this.label3);
			this.Controls.Add(this.label2);
			this.Controls.Add(this.pictureBox1);
			this.Name = "Form1";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Login";
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion

		private System.Windows.Forms.PictureBox pictureBox1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label lnkRegistrarse;
		private MaterialSkin.Controls.MaterialTextBox txtCorreo;
		private MaterialSkin.Controls.MaterialTextBox txtClave;
		private MaterialSkin.Controls.MaterialButton btnSalir;
		private MaterialSkin.Controls.MaterialButton btnIngresar;
		private MaterialSkin.Controls.MaterialButton btnVerContraseña;
	}
}

