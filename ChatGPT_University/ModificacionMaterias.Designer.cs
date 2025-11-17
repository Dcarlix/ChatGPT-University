namespace ChatGPT_University
{
	partial class ModificacionMaterias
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
			this.btnActualizar = new MaterialSkin.Controls.MaterialButton();
			this.btnVolver = new MaterialSkin.Controls.MaterialButton();
			this.btnLimpiar = new MaterialSkin.Controls.MaterialButton();
			this.txtDescripcion = new MaterialSkin.Controls.MaterialMultiLineTextBox2();
			this.SuspendLayout();
			// 
			// btnActualizar
			// 
			this.btnActualizar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.btnActualizar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
			this.btnActualizar.Depth = 0;
			this.btnActualizar.HighEmphasis = true;
			this.btnActualizar.Icon = null;
			this.btnActualizar.Location = new System.Drawing.Point(12, 281);
			this.btnActualizar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
			this.btnActualizar.MouseState = MaterialSkin.MouseState.HOVER;
			this.btnActualizar.Name = "btnActualizar";
			this.btnActualizar.NoAccentTextColor = System.Drawing.Color.Empty;
			this.btnActualizar.Size = new System.Drawing.Size(109, 36);
			this.btnActualizar.TabIndex = 7;
			this.btnActualizar.Text = "Actualizar";
			this.btnActualizar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
			this.btnActualizar.UseAccentColor = false;
			this.btnActualizar.UseVisualStyleBackColor = true;
			this.btnActualizar.Click += new System.EventHandler(this.btnActualizar_Click);
			// 
			// btnVolver
			// 
			this.btnVolver.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.btnVolver.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
			this.btnVolver.Depth = 0;
			this.btnVolver.HighEmphasis = true;
			this.btnVolver.Icon = null;
			this.btnVolver.Location = new System.Drawing.Point(149, 281);
			this.btnVolver.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
			this.btnVolver.MouseState = MaterialSkin.MouseState.HOVER;
			this.btnVolver.Name = "btnVolver";
			this.btnVolver.NoAccentTextColor = System.Drawing.Color.Empty;
			this.btnVolver.Size = new System.Drawing.Size(76, 36);
			this.btnVolver.TabIndex = 8;
			this.btnVolver.Text = "Volver";
			this.btnVolver.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
			this.btnVolver.UseAccentColor = false;
			this.btnVolver.UseVisualStyleBackColor = true;
			this.btnVolver.Click += new System.EventHandler(this.btnVolver_Click);
			// 
			// btnLimpiar
			// 
			this.btnLimpiar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.btnLimpiar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
			this.btnLimpiar.Depth = 0;
			this.btnLimpiar.HighEmphasis = true;
			this.btnLimpiar.Icon = null;
			this.btnLimpiar.Location = new System.Drawing.Point(375, 281);
			this.btnLimpiar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
			this.btnLimpiar.MouseState = MaterialSkin.MouseState.HOVER;
			this.btnLimpiar.Name = "btnLimpiar";
			this.btnLimpiar.NoAccentTextColor = System.Drawing.Color.Empty;
			this.btnLimpiar.Size = new System.Drawing.Size(64, 36);
			this.btnLimpiar.TabIndex = 9;
			this.btnLimpiar.Text = "X";
			this.btnLimpiar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
			this.btnLimpiar.UseAccentColor = false;
			this.btnLimpiar.UseVisualStyleBackColor = true;
			this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
			// 
			// txtDescripcion
			// 
			this.txtDescripcion.AnimateReadOnly = false;
			this.txtDescripcion.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
			this.txtDescripcion.CharacterCasing = System.Windows.Forms.CharacterCasing.Normal;
			this.txtDescripcion.Cursor = System.Windows.Forms.Cursors.IBeam;
			this.txtDescripcion.Depth = 0;
			this.txtDescripcion.HideSelection = true;
			this.txtDescripcion.Location = new System.Drawing.Point(12, 77);
			this.txtDescripcion.MaxLength = 32767;
			this.txtDescripcion.MouseState = MaterialSkin.MouseState.OUT;
			this.txtDescripcion.Name = "txtDescripcion";
			this.txtDescripcion.PasswordChar = '\0';
			this.txtDescripcion.ReadOnly = false;
			this.txtDescripcion.ScrollBars = System.Windows.Forms.ScrollBars.None;
			this.txtDescripcion.SelectedText = "";
			this.txtDescripcion.SelectionLength = 0;
			this.txtDescripcion.SelectionStart = 0;
			this.txtDescripcion.ShortcutsEnabled = true;
			this.txtDescripcion.Size = new System.Drawing.Size(427, 195);
			this.txtDescripcion.TabIndex = 10;
			this.txtDescripcion.TabStop = false;
			this.txtDescripcion.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
			this.txtDescripcion.UseSystemPasswordChar = false;
			// 
			// ModificacionMaterias
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.SeaGreen;
			this.ClientSize = new System.Drawing.Size(456, 334);
			this.Controls.Add(this.txtDescripcion);
			this.Controls.Add(this.btnLimpiar);
			this.Controls.Add(this.btnVolver);
			this.Controls.Add(this.btnActualizar);
			this.Name = "ModificacionMaterias";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Modificacion de Materia";
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion
		private MaterialSkin.Controls.MaterialButton btnActualizar;
		private MaterialSkin.Controls.MaterialButton btnVolver;
		private MaterialSkin.Controls.MaterialButton btnLimpiar;
		private MaterialSkin.Controls.MaterialMultiLineTextBox2 txtDescripcion;
	}
}