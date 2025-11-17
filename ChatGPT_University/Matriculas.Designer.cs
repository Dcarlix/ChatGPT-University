namespace ChatGPT_University
{
	partial class Matriculas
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
			this.dgvMaterias = new System.Windows.Forms.DataGridView();
			this.btnMatricularse = new MaterialSkin.Controls.MaterialButton();
			this.cbMaterias = new MaterialSkin.Controls.MaterialComboBox();
			this.btnVolver = new MaterialSkin.Controls.MaterialButton();
			((System.ComponentModel.ISupportInitialize)(this.dgvMaterias)).BeginInit();
			this.SuspendLayout();
			// 
			// dgvMaterias
			// 
			this.dgvMaterias.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvMaterias.Location = new System.Drawing.Point(23, 133);
			this.dgvMaterias.Name = "dgvMaterias";
			this.dgvMaterias.Size = new System.Drawing.Size(360, 207);
			this.dgvMaterias.TabIndex = 3;
			// 
			// btnMatricularse
			// 
			this.btnMatricularse.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.btnMatricularse.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
			this.btnMatricularse.Depth = 0;
			this.btnMatricularse.HighEmphasis = true;
			this.btnMatricularse.Icon = null;
			this.btnMatricularse.Location = new System.Drawing.Point(23, 84);
			this.btnMatricularse.Margin = new System.Windows.Forms.Padding(4, 6, 4, 6);
			this.btnMatricularse.MouseState = MaterialSkin.MouseState.HOVER;
			this.btnMatricularse.Name = "btnMatricularse";
			this.btnMatricularse.NoAccentTextColor = System.Drawing.Color.Empty;
			this.btnMatricularse.Size = new System.Drawing.Size(130, 36);
			this.btnMatricularse.TabIndex = 6;
			this.btnMatricularse.Text = "Matricularse";
			this.btnMatricularse.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
			this.btnMatricularse.UseAccentColor = false;
			this.btnMatricularse.UseVisualStyleBackColor = true;
			this.btnMatricularse.Click += new System.EventHandler(this.btnMatricularse_Click);
			// 
			// cbMaterias
			// 
			this.cbMaterias.AutoResize = false;
			this.cbMaterias.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
			this.cbMaterias.Depth = 0;
			this.cbMaterias.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
			this.cbMaterias.DropDownHeight = 174;
			this.cbMaterias.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbMaterias.DropDownWidth = 121;
			this.cbMaterias.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
			this.cbMaterias.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
			this.cbMaterias.FormattingEnabled = true;
			this.cbMaterias.IntegralHeight = false;
			this.cbMaterias.ItemHeight = 43;
			this.cbMaterias.Location = new System.Drawing.Point(183, 78);
			this.cbMaterias.MaxDropDownItems = 4;
			this.cbMaterias.MouseState = MaterialSkin.MouseState.OUT;
			this.cbMaterias.Name = "cbMaterias";
			this.cbMaterias.Size = new System.Drawing.Size(200, 49);
			this.cbMaterias.StartIndex = 0;
			this.cbMaterias.TabIndex = 7;
			// 
			// btnVolver
			// 
			this.btnVolver.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
			this.btnVolver.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
			this.btnVolver.Depth = 0;
			this.btnVolver.HighEmphasis = true;
			this.btnVolver.Icon = null;
			this.btnVolver.Location = new System.Drawing.Point(23, 349);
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
			// Matriculas
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.SeaGreen;
			this.ClientSize = new System.Drawing.Size(412, 399);
			this.Controls.Add(this.btnVolver);
			this.Controls.Add(this.cbMaterias);
			this.Controls.Add(this.btnMatricularse);
			this.Controls.Add(this.dgvMaterias);
			this.Name = "Matriculas";
			this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
			this.Text = "Matriculas";
			((System.ComponentModel.ISupportInitialize)(this.dgvMaterias)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion
		private System.Windows.Forms.DataGridView dgvMaterias;
		private MaterialSkin.Controls.MaterialButton btnMatricularse;
		private MaterialSkin.Controls.MaterialComboBox cbMaterias;
		private MaterialSkin.Controls.MaterialButton btnVolver;
	}
}