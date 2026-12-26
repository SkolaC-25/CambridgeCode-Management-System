namespace CambridgeCode.Forms
{
    partial class FrmPrebacivanje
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
            this.lblNaslov = new System.Windows.Forms.Label();
            this.lblPodnaslov = new System.Windows.Forms.Label();
            this.pnlPravila = new System.Windows.Forms.Panel();
            this.lblPravila = new System.Windows.Forms.Label();
            this.lblNivoi = new System.Windows.Forms.Label();
            this.lblNapomena = new System.Windows.Forms.Label();
            this.pnlRezultati = new System.Windows.Forms.Panel();
            this.lblSpisak = new System.Windows.Forms.Label();
            this.lblBroj = new System.Windows.Forms.Label();
            this.btnOsvezi = new System.Windows.Forms.Button();
            this.btnObradi = new System.Windows.Forms.Button();
            this.dgvPlan = new System.Windows.Forms.DataGridView();
            this.pnlPravila.SuspendLayout();
            this.pnlRezultati.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlan)).BeginInit();
            this.SuspendLayout();
            // 
            // lblNaslov
            // 
            this.lblNaslov.AutoSize = true;
            this.lblNaslov.BackColor = System.Drawing.Color.Transparent;
            this.lblNaslov.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNaslov.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(40)))), ((int)(((byte)(63)))));
            this.lblNaslov.Location = new System.Drawing.Point(24, 16);
            this.lblNaslov.Margin = new System.Windows.Forms.Padding(0);
            this.lblNaslov.Name = "lblNaslov";
            this.lblNaslov.Size = new System.Drawing.Size(389, 45);
            this.lblNaslov.TabIndex = 0;
            this.lblNaslov.Text = "Prebacivanje na niži kurs";
            // 
            // lblPodnaslov
            // 
            this.lblPodnaslov.AutoSize = true;
            this.lblPodnaslov.BackColor = System.Drawing.Color.Transparent;
            this.lblPodnaslov.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPodnaslov.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(82)))), ((int)(((byte)(100)))), ((int)(((byte)(122)))));
            this.lblPodnaslov.Location = new System.Drawing.Point(25, 59);
            this.lblPodnaslov.Margin = new System.Windows.Forms.Padding(0);
            this.lblPodnaslov.Name = "lblPodnaslov";
            this.lblPodnaslov.Size = new System.Drawing.Size(307, 21);
            this.lblPodnaslov.TabIndex = 1;
            this.lblPodnaslov.Text = "Obrada polaznika sa nedovoljnom ocenom";
            // 
            // pnlPravila
            // 
            this.pnlPravila.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlPravila.Controls.Add(this.lblNapomena);
            this.pnlPravila.Controls.Add(this.lblNivoi);
            this.pnlPravila.Controls.Add(this.lblPravila);
            this.pnlPravila.Location = new System.Drawing.Point(24, 100);
            this.pnlPravila.Name = "pnlPravila";
            this.pnlPravila.Size = new System.Drawing.Size(882, 86);
            this.pnlPravila.TabIndex = 2;
            // 
            // lblPravila
            // 
            this.lblPravila.AutoSize = true;
            this.lblPravila.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPravila.Location = new System.Drawing.Point(16, 10);
            this.lblPravila.Name = "lblPravila";
            this.lblPravila.Size = new System.Drawing.Size(190, 25);
            this.lblPravila.TabIndex = 0;
            this.lblPravila.Text = "Pravila prebacivanja";
            // 
            // lblNivoi
            // 
            this.lblNivoi.AutoSize = true;
            this.lblNivoi.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNivoi.Location = new System.Drawing.Point(16, 42);
            this.lblNivoi.Name = "lblNivoi";
            this.lblNivoi.Size = new System.Drawing.Size(142, 20);
            this.lblNivoi.TabIndex = 1;
            this.lblNivoi.Text = "1 > 2 > 3 > 4 > ispis";
            // 
            // lblNapomena
            // 
            this.lblNapomena.AutoSize = true;
            this.lblNapomena.Font = new System.Drawing.Font("Segoe UI Semilight", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNapomena.Location = new System.Drawing.Point(16, 63);
            this.lblNapomena.Name = "lblNapomena";
            this.lblNapomena.Size = new System.Drawing.Size(375, 17);
            this.lblNapomena.TabIndex = 2;
            this.lblNapomena.Text = "Ako polaznik već pohađa niži kurs, oba upisa ostaju nepromenjena";
            // 
            // pnlRezultati
            // 
            this.pnlRezultati.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pnlRezultati.Controls.Add(this.dgvPlan);
            this.pnlRezultati.Controls.Add(this.btnObradi);
            this.pnlRezultati.Controls.Add(this.btnOsvezi);
            this.pnlRezultati.Controls.Add(this.lblBroj);
            this.pnlRezultati.Controls.Add(this.lblSpisak);
            this.pnlRezultati.Location = new System.Drawing.Point(24, 202);
            this.pnlRezultati.Name = "pnlRezultati";
            this.pnlRezultati.Size = new System.Drawing.Size(882, 400);
            this.pnlRezultati.TabIndex = 3;
            // 
            // lblSpisak
            // 
            this.lblSpisak.AutoSize = true;
            this.lblSpisak.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSpisak.Location = new System.Drawing.Point(16, 10);
            this.lblSpisak.Name = "lblSpisak";
            this.lblSpisak.Size = new System.Drawing.Size(296, 25);
            this.lblSpisak.TabIndex = 0;
            this.lblSpisak.Text = "Plan obrade - upisi sa ocenom 1";
            // 
            // lblBroj
            // 
            this.lblBroj.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblBroj.AutoSize = true;
            this.lblBroj.Font = new System.Drawing.Font("Segoe UI Semilight", 9.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBroj.Location = new System.Drawing.Point(16, 310);
            this.lblBroj.Name = "lblBroj";
            this.lblBroj.Size = new System.Drawing.Size(281, 17);
            this.lblBroj.TabIndex = 1;
            this.lblBroj.Text = "Za prebacivanje: 0 | Za ispis: 0 | Za preskakanje: 0";
            // 
            // btnOsvezi
            // 
            this.btnOsvezi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOsvezi.BackColor = System.Drawing.Color.Gainsboro;
            this.btnOsvezi.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnOsvezi.Location = new System.Drawing.Point(16, 350);
            this.btnOsvezi.Name = "btnOsvezi";
            this.btnOsvezi.Size = new System.Drawing.Size(170, 36);
            this.btnOsvezi.TabIndex = 2;
            this.btnOsvezi.Text = "Osveži plan";
            this.btnOsvezi.UseVisualStyleBackColor = false;
            this.btnOsvezi.Click += new System.EventHandler(this.btnOsvezi_Click);
            // 
            // btnObradi
            // 
            this.btnObradi.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnObradi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(235)))));
            this.btnObradi.Enabled = false;
            this.btnObradi.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnObradi.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.btnObradi.Location = new System.Drawing.Point(590, 350);
            this.btnObradi.Name = "btnObradi";
            this.btnObradi.Size = new System.Drawing.Size(276, 36);
            this.btnObradi.TabIndex = 3;
            this.btnObradi.Text = "Obradi sve iz plana";
            this.btnObradi.UseVisualStyleBackColor = false;
            this.btnObradi.Click += new System.EventHandler(this.btnObradi_Click);
            // 
            // dgvPlan
            // 
            this.dgvPlan.AllowUserToAddRows = false;
            this.dgvPlan.AllowUserToDeleteRows = false;
            this.dgvPlan.AllowUserToResizeColumns = false;
            this.dgvPlan.AllowUserToResizeRows = false;
            this.dgvPlan.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvPlan.BackgroundColor = System.Drawing.SystemColors.Control;
            this.dgvPlan.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvPlan.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvPlan.ColumnHeadersHeight = 36;
            this.dgvPlan.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.dgvPlan.EnableHeadersVisualStyles = false;
            this.dgvPlan.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(230)))), ((int)(((byte)(248)))));
            this.dgvPlan.Location = new System.Drawing.Point(16, 48);
            this.dgvPlan.MultiSelect = false;
            this.dgvPlan.Name = "dgvPlan";
            this.dgvPlan.ReadOnly = true;
            this.dgvPlan.RowHeadersVisible = false;
            this.dgvPlan.RowTemplate.Height = 34;
            this.dgvPlan.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvPlan.Size = new System.Drawing.Size(850, 248);
            this.dgvPlan.TabIndex = 4;
            // 
            // FrmPrebacivanje
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(930, 626);
            this.ControlBox = false;
            this.Controls.Add(this.pnlRezultati);
            this.Controls.Add(this.pnlPravila);
            this.Controls.Add(this.lblPodnaslov);
            this.Controls.Add(this.lblNaslov);
            this.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmPrebacivanje";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "FrmPrebacivanje";
            this.pnlPravila.ResumeLayout(false);
            this.pnlPravila.PerformLayout();
            this.pnlRezultati.ResumeLayout(false);
            this.pnlRezultati.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPlan)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNaslov;
        private System.Windows.Forms.Label lblPodnaslov;
        private System.Windows.Forms.Panel pnlPravila;
        private System.Windows.Forms.Label lblNivoi;
        private System.Windows.Forms.Label lblPravila;
        private System.Windows.Forms.Label lblNapomena;
        private System.Windows.Forms.Panel pnlRezultati;
        private System.Windows.Forms.Button btnOsvezi;
        private System.Windows.Forms.Label lblBroj;
        private System.Windows.Forms.Label lblSpisak;
        private System.Windows.Forms.Button btnObradi;
        private System.Windows.Forms.DataGridView dgvPlan;
    }
}