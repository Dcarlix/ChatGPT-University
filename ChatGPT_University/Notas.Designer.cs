namespace ChatGPT_University
{
	partial class Notas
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
			this.lblNombre = new System.Windows.Forms.Label();
			this.dtgNotasAlumno = new System.Windows.Forms.DataGridView();
			this.btnRegresar = new MaterialSkin.Controls.MaterialButton();
			((System.ComponentModel.ISupportInitialize)(this.dtgNotasAlumno)).BeginInit();
			this.SuspendLayout();
			// 
			// label2
			// 
			this.label2.AutoSize = true;
			this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
			this.label2.Location = new System.Drawing.Point(7, 75);
			this.label2.Name = "label2";
			this.label2.Size = new System.Drawing.Size(93, 25);
			this.label2.TabIndex = 1;
			this.label2.Text = "Nombre:";
			// 
			// lblNombre
			// 
			this.lblNombre.AutoSize = true;
			this.lblNombre.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNombre.Location = new System.Drawing.Point(7, 112);
			this.lblNombre.Name = "lblNombre";
			this.lblNombre.Size = new System.Drawing.Size(51, 20);
			this.lblNombre.TabIndex = 2;
			this.lblNombre.Text = "label3";
			// 
			// dtgNotasAlumno
			// 
			this.dtgNotasAlumno.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dtgNotasAlumno.Location = new System.Drawing.Point(12, 152);
			this.dtgNotasAlumno.Name = "dtgNotasAlumno";
			this.dtgNotasAlumno.Size = new System.Drawing.Size(351, 187);
			this.dtgNotasAlumno.TabIndex = 3;
			// 
			// btnRegresar
			// 
			this.btnRegresar.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.btnRegresar.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
			this.btnRegresar.Depth = 0;
			this.btnRegresar.HighEmphasis = true;
			this.btnRegresar.Icon = null;
			this.btnRegresar.Location = new System.Drawing.Point(269, 72);
			this.btnRegresar.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
			this.btnRegresar.MouseState = MaterialSkin.MouseState.HOVER;
			this.btnRegresar.Name = "btnRegresar";
			this.btnRegresar.NoAccentTextColor = System.Drawing.Color.Empty;
			this.btnRegresar.Size = new System.Drawing.Size(94, 36);
			this.btnRegresar.TabIndex = 6;
			this.btnRegresar.Text = "Regresar";
			this.btnRegresar.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
			this.btnRegresar.UseAccentColor = false;
			this.btnRegresar.UseVisualStyleBackColor = true;
			this.btnRegresar.Click += new System.EventHandler(this.btnRegresar_Click);
			// 
			// Notas
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.SeaGreen;
			this.ClientSize = new System.Drawing.Size(379, 358);
			this.Controls.Add(this.btnRegresar);
			this.Controls.Add(this.dtgNotasAlumno);
			this.Controls.Add(this.lblNombre);
			this.Controls.Add(this.label2);
			this.Name = "Notas";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Notas";
			((System.ComponentModel.ISupportInitialize)(this.dtgNotasAlumno)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.Label lblNombre;
		private System.Windows.Forms.DataGridView dtgNotasAlumno;
		private MaterialSkin.Controls.MaterialButton btnRegresar;
	}
}