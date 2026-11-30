namespace GestionAchats.Forms
{
    partial class FormTableauBord
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur Windows Form

        private void InitializeComponent()
        {
            this.pnlKpi1 = new System.Windows.Forms.Panel();
            this.lblKpi1 = new System.Windows.Forms.Label();
            this.lblKpi1Titre = new System.Windows.Forms.Label();
            this.pnlKpi2 = new System.Windows.Forms.Panel();
            this.lblKpi2 = new System.Windows.Forms.Label();
            this.lblKpi2Titre = new System.Windows.Forms.Label();
            this.pnlKpi3 = new System.Windows.Forms.Panel();
            this.lblKpi3 = new System.Windows.Forms.Label();
            this.lblKpi3Titre = new System.Windows.Forms.Label();
            this.pnlKpi4 = new System.Windows.Forms.Panel();
            this.lblKpi4 = new System.Windows.Forms.Label();
            this.lblKpi4Titre = new System.Windows.Forms.Label();
            this.pnlKpi5 = new System.Windows.Forms.Panel();
            this.lblKpi5 = new System.Windows.Forms.Label();
            this.lblKpi5Titre = new System.Windows.Forms.Label();
            this.pnlKpi6 = new System.Windows.Forms.Panel();
            this.lblKpi6 = new System.Windows.Forms.Label();
            this.lblKpi6Titre = new System.Windows.Forms.Label();
            this.pnlAlerte = new System.Windows.Forms.Panel();
            this.lblAlerte = new System.Windows.Forms.Label();
            this.btnVoirRetards = new System.Windows.Forms.Button();
            this.btnActualiser = new System.Windows.Forms.Button();
            this.graphStatuts = new GestionAchats.Forms.GraphiqueBarres();
            this.graphMois = new GestionAchats.Forms.GraphiqueBarres();
            this.graphNotes = new GestionAchats.Forms.GraphiqueBarres();
            this.grpRetards = new System.Windows.Forms.GroupBox();
            this.dgvRetards = new System.Windows.Forms.DataGridView();
            this.grpClassement = new System.Windows.Forms.GroupBox();
            this.dgv = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRetards)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.pnlKpi1.SuspendLayout();
            this.pnlKpi2.SuspendLayout();
            this.pnlKpi3.SuspendLayout();
            this.pnlKpi4.SuspendLayout();
            this.pnlKpi5.SuspendLayout();
            this.pnlKpi6.SuspendLayout();
            this.pnlAlerte.SuspendLayout();
            this.grpRetards.SuspendLayout();
            this.grpClassement.SuspendLayout();
            this.SuspendLayout();
            //
            // pnlKpi1
            //
            this.pnlKpi1.Controls.Add(this.lblKpi1);
            this.pnlKpi1.Controls.Add(this.lblKpi1Titre);
            this.pnlKpi1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlKpi1.Location = new System.Drawing.Point(12, 8);
            this.pnlKpi1.Name = "pnlKpi1";
            this.pnlKpi1.Size = new System.Drawing.Size(155, 84);
            this.pnlKpi1.TabIndex = 0;
            this.pnlKpi1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //
            // lblKpi1
            //
            this.lblKpi1.Location = new System.Drawing.Point(8, 4);
            this.lblKpi1.Name = "lblKpi1";
            this.lblKpi1.Size = new System.Drawing.Size(135, 44);
            this.lblKpi1.TabIndex = 0;
            this.lblKpi1.Text = "-";
            this.lblKpi1.AutoSize = false;
            this.lblKpi1.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            //
            // lblKpi1Titre
            //
            this.lblKpi1Titre.Location = new System.Drawing.Point(8, 50);
            this.lblKpi1Titre.Name = "lblKpi1Titre";
            this.lblKpi1Titre.Size = new System.Drawing.Size(135, 30);
            this.lblKpi1Titre.TabIndex = 1;
            this.lblKpi1Titre.Text = "Fournisseurs actifs";
            this.lblKpi1Titre.AutoSize = false;
            //
            // pnlKpi2
            //
            this.pnlKpi2.Controls.Add(this.lblKpi2);
            this.pnlKpi2.Controls.Add(this.lblKpi2Titre);
            this.pnlKpi2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlKpi2.Location = new System.Drawing.Point(175, 8);
            this.pnlKpi2.Name = "pnlKpi2";
            this.pnlKpi2.Size = new System.Drawing.Size(155, 84);
            this.pnlKpi2.TabIndex = 1;
            this.pnlKpi2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //
            // lblKpi2
            //
            this.lblKpi2.Location = new System.Drawing.Point(8, 4);
            this.lblKpi2.Name = "lblKpi2";
            this.lblKpi2.Size = new System.Drawing.Size(135, 44);
            this.lblKpi2.TabIndex = 0;
            this.lblKpi2.Text = "-";
            this.lblKpi2.AutoSize = false;
            this.lblKpi2.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            //
            // lblKpi2Titre
            //
            this.lblKpi2Titre.Location = new System.Drawing.Point(8, 50);
            this.lblKpi2Titre.Name = "lblKpi2Titre";
            this.lblKpi2Titre.Size = new System.Drawing.Size(135, 30);
            this.lblKpi2Titre.TabIndex = 1;
            this.lblKpi2Titre.Text = "Demandes en attente";
            this.lblKpi2Titre.AutoSize = false;
            //
            // pnlKpi3
            //
            this.pnlKpi3.Controls.Add(this.lblKpi3);
            this.pnlKpi3.Controls.Add(this.lblKpi3Titre);
            this.pnlKpi3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlKpi3.Location = new System.Drawing.Point(338, 8);
            this.pnlKpi3.Name = "pnlKpi3";
            this.pnlKpi3.Size = new System.Drawing.Size(155, 84);
            this.pnlKpi3.TabIndex = 2;
            this.pnlKpi3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //
            // lblKpi3
            //
            this.lblKpi3.Location = new System.Drawing.Point(8, 4);
            this.lblKpi3.Name = "lblKpi3";
            this.lblKpi3.Size = new System.Drawing.Size(135, 44);
            this.lblKpi3.TabIndex = 0;
            this.lblKpi3.Text = "-";
            this.lblKpi3.AutoSize = false;
            this.lblKpi3.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            //
            // lblKpi3Titre
            //
            this.lblKpi3Titre.Location = new System.Drawing.Point(8, 50);
            this.lblKpi3Titre.Name = "lblKpi3Titre";
            this.lblKpi3Titre.Size = new System.Drawing.Size(135, 30);
            this.lblKpi3Titre.TabIndex = 1;
            this.lblKpi3Titre.Text = "Commandes en cours";
            this.lblKpi3Titre.AutoSize = false;
            //
            // pnlKpi4
            //
            this.pnlKpi4.Controls.Add(this.lblKpi4);
            this.pnlKpi4.Controls.Add(this.lblKpi4Titre);
            this.pnlKpi4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlKpi4.Location = new System.Drawing.Point(501, 8);
            this.pnlKpi4.Name = "pnlKpi4";
            this.pnlKpi4.Size = new System.Drawing.Size(155, 84);
            this.pnlKpi4.TabIndex = 3;
            this.pnlKpi4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //
            // lblKpi4
            //
            this.lblKpi4.Location = new System.Drawing.Point(8, 4);
            this.lblKpi4.Name = "lblKpi4";
            this.lblKpi4.Size = new System.Drawing.Size(135, 44);
            this.lblKpi4.TabIndex = 0;
            this.lblKpi4.Text = "-";
            this.lblKpi4.AutoSize = false;
            this.lblKpi4.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            //
            // lblKpi4Titre
            //
            this.lblKpi4Titre.Location = new System.Drawing.Point(8, 50);
            this.lblKpi4Titre.Name = "lblKpi4Titre";
            this.lblKpi4Titre.Size = new System.Drawing.Size(135, 30);
            this.lblKpi4Titre.TabIndex = 1;
            this.lblKpi4Titre.Text = "Commandes en retard";
            this.lblKpi4Titre.AutoSize = false;
            //
            // pnlKpi5
            //
            this.pnlKpi5.Controls.Add(this.lblKpi5);
            this.pnlKpi5.Controls.Add(this.lblKpi5Titre);
            this.pnlKpi5.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlKpi5.Location = new System.Drawing.Point(664, 8);
            this.pnlKpi5.Name = "pnlKpi5";
            this.pnlKpi5.Size = new System.Drawing.Size(155, 84);
            this.pnlKpi5.TabIndex = 4;
            this.pnlKpi5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //
            // lblKpi5
            //
            this.lblKpi5.Location = new System.Drawing.Point(8, 4);
            this.lblKpi5.Name = "lblKpi5";
            this.lblKpi5.Size = new System.Drawing.Size(135, 44);
            this.lblKpi5.TabIndex = 0;
            this.lblKpi5.Text = "-";
            this.lblKpi5.AutoSize = false;
            this.lblKpi5.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            //
            // lblKpi5Titre
            //
            this.lblKpi5Titre.Location = new System.Drawing.Point(8, 50);
            this.lblKpi5Titre.Name = "lblKpi5Titre";
            this.lblKpi5Titre.Size = new System.Drawing.Size(135, 30);
            this.lblKpi5Titre.TabIndex = 1;
            this.lblKpi5Titre.Text = "Livraisons à temps";
            this.lblKpi5Titre.AutoSize = false;
            //
            // pnlKpi6
            //
            this.pnlKpi6.Controls.Add(this.lblKpi6);
            this.pnlKpi6.Controls.Add(this.lblKpi6Titre);
            this.pnlKpi6.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlKpi6.Location = new System.Drawing.Point(827, 8);
            this.pnlKpi6.Name = "pnlKpi6";
            this.pnlKpi6.Size = new System.Drawing.Size(155, 84);
            this.pnlKpi6.TabIndex = 5;
            this.pnlKpi6.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //
            // lblKpi6
            //
            this.lblKpi6.Location = new System.Drawing.Point(8, 4);
            this.lblKpi6.Name = "lblKpi6";
            this.lblKpi6.Size = new System.Drawing.Size(135, 44);
            this.lblKpi6.TabIndex = 0;
            this.lblKpi6.Text = "-";
            this.lblKpi6.AutoSize = false;
            this.lblKpi6.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            //
            // lblKpi6Titre
            //
            this.lblKpi6Titre.Location = new System.Drawing.Point(8, 50);
            this.lblKpi6Titre.Name = "lblKpi6Titre";
            this.lblKpi6Titre.Size = new System.Drawing.Size(135, 30);
            this.lblKpi6Titre.TabIndex = 1;
            this.lblKpi6Titre.Text = "Montant (DT)";
            this.lblKpi6Titre.AutoSize = false;
            //
            // pnlAlerte
            //
            this.pnlAlerte.Controls.Add(this.lblAlerte);
            this.pnlAlerte.Controls.Add(this.btnVoirRetards);
            this.pnlAlerte.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.pnlAlerte.Location = new System.Drawing.Point(12, 100);
            this.pnlAlerte.Name = "pnlAlerte";
            this.pnlAlerte.Size = new System.Drawing.Size(860, 44);
            this.pnlAlerte.TabIndex = 6;
            this.pnlAlerte.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //
            // lblAlerte
            //
            this.lblAlerte.Location = new System.Drawing.Point(10, 4);
            this.lblAlerte.Name = "lblAlerte";
            this.lblAlerte.Size = new System.Drawing.Size(650, 36);
            this.lblAlerte.TabIndex = 0;
            this.lblAlerte.Text = "Chargement...";
            this.lblAlerte.AutoSize = false;
            this.lblAlerte.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblAlerte.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnVoirRetards
            //
            this.btnVoirRetards.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnVoirRetards.Location = new System.Drawing.Point(680, 5);
            this.btnVoirRetards.Name = "btnVoirRetards";
            this.btnVoirRetards.Size = new System.Drawing.Size(170, 34);
            this.btnVoirRetards.TabIndex = 1;
            this.btnVoirRetards.Text = "Voir les commandes";
            this.btnVoirRetards.UseVisualStyleBackColor = true;
            this.btnVoirRetards.Click += new System.EventHandler(this.btnVoirRetards_Click);
            //
            // btnActualiser
            //
            this.btnActualiser.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnActualiser.Location = new System.Drawing.Point(880, 100);
            this.btnActualiser.Name = "btnActualiser";
            this.btnActualiser.Size = new System.Drawing.Size(120, 44);
            this.btnActualiser.TabIndex = 7;
            this.btnActualiser.Text = "Actualiser";
            this.btnActualiser.UseVisualStyleBackColor = true;
            this.btnActualiser.Click += new System.EventHandler(this.btnActualiser_Click);
            //
            // graphStatuts
            //
            this.graphStatuts.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.graphStatuts.Location = new System.Drawing.Point(12, 152);
            this.graphStatuts.Name = "graphStatuts";
            this.graphStatuts.Size = new System.Drawing.Size(360, 220);
            this.graphStatuts.TabIndex = 8;
            this.graphStatuts.Titre = "Commandes par statut";
            //
            // graphMois
            //
            this.graphMois.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.graphMois.Location = new System.Drawing.Point(380, 152);
            this.graphMois.Name = "graphMois";
            this.graphMois.Size = new System.Drawing.Size(330, 220);
            this.graphMois.TabIndex = 9;
            this.graphMois.Titre = "Montant commandé par mois (DT)";
            this.graphMois.FormatValeur = "N0";
            //
            // graphNotes
            //
            this.graphNotes.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.graphNotes.Location = new System.Drawing.Point(718, 152);
            this.graphNotes.Name = "graphNotes";
            this.graphNotes.Size = new System.Drawing.Size(270, 220);
            this.graphNotes.TabIndex = 10;
            this.graphNotes.Titre = "Note moyenne par fournisseur (/5)";
            this.graphNotes.Horizontal = true;
            this.graphNotes.Maximum = 5D;
            this.graphNotes.FormatValeur = "0.0";
            //
            // grpRetards
            //
            this.grpRetards.Controls.Add(this.dgvRetards);
            this.grpRetards.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.grpRetards.Location = new System.Drawing.Point(12, 380);
            this.grpRetards.Name = "grpRetards";
            this.grpRetards.Size = new System.Drawing.Size(480, 250);
            this.grpRetards.TabIndex = 11;
            this.grpRetards.Text = "Commandes en retard de livraison";
            this.grpRetards.TabStop = false;
            //
            // dgvRetards
            //
            this.dgvRetards.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRetards.Location = new System.Drawing.Point(12, 28);
            this.dgvRetards.Name = "dgvRetards";
            this.dgvRetards.Size = new System.Drawing.Size(456, 210);
            this.dgvRetards.TabIndex = 0;
            this.dgvRetards.BackgroundColor = System.Drawing.Color.White;
            this.dgvRetards.AllowUserToAddRows = false;
            this.dgvRetards.AllowUserToDeleteRows = false;
            this.dgvRetards.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRetards.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRetards.MultiSelect = false;
            this.dgvRetards.ReadOnly = true;
            this.dgvRetards.RowHeadersVisible = false;
            this.dgvRetards.RowHeadersWidth = 51;
            this.dgvRetards.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            //
            // grpClassement
            //
            this.grpClassement.Controls.Add(this.dgv);
            this.grpClassement.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.grpClassement.Location = new System.Drawing.Point(500, 380);
            this.grpClassement.Name = "grpClassement";
            this.grpClassement.Size = new System.Drawing.Size(488, 250);
            this.grpClassement.TabIndex = 12;
            this.grpClassement.Text = "Classement des fournisseurs";
            this.grpClassement.TabStop = false;
            //
            // dgv
            //
            this.dgv.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.dgv.Location = new System.Drawing.Point(12, 28);
            this.dgv.Name = "dgv";
            this.dgv.Size = new System.Drawing.Size(464, 210);
            this.dgv.TabIndex = 0;
            this.dgv.BackgroundColor = System.Drawing.Color.White;
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv.MultiSelect = false;
            this.dgv.ReadOnly = true;
            this.dgv.RowHeadersVisible = false;
            this.dgv.RowHeadersWidth = 51;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            //
            // FormTableauBord
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.pnlKpi1);
            this.Controls.Add(this.pnlKpi2);
            this.Controls.Add(this.pnlKpi3);
            this.Controls.Add(this.pnlKpi4);
            this.Controls.Add(this.pnlKpi5);
            this.Controls.Add(this.pnlKpi6);
            this.Controls.Add(this.pnlAlerte);
            this.Controls.Add(this.btnActualiser);
            this.Controls.Add(this.graphStatuts);
            this.Controls.Add(this.graphMois);
            this.Controls.Add(this.graphNotes);
            this.Controls.Add(this.grpRetards);
            this.Controls.Add(this.grpClassement);
            this.MinimumSize = new System.Drawing.Size(900, 560);
            this.Name = "FormTableauBord";
            this.Text = "Tableau de bord et KPI";
            this.Load += new System.EventHandler(this.FormTableauBord_Load);
            this.pnlKpi1.ResumeLayout(false);
            this.pnlKpi1.PerformLayout();
            this.pnlKpi2.ResumeLayout(false);
            this.pnlKpi2.PerformLayout();
            this.pnlKpi3.ResumeLayout(false);
            this.pnlKpi3.PerformLayout();
            this.pnlKpi4.ResumeLayout(false);
            this.pnlKpi4.PerformLayout();
            this.pnlKpi5.ResumeLayout(false);
            this.pnlKpi5.PerformLayout();
            this.pnlKpi6.ResumeLayout(false);
            this.pnlKpi6.PerformLayout();
            this.pnlAlerte.ResumeLayout(false);
            this.pnlAlerte.PerformLayout();
            this.grpRetards.ResumeLayout(false);
            this.grpRetards.PerformLayout();
            this.grpClassement.ResumeLayout(false);
            this.grpClassement.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRetards)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlKpi1;
        private System.Windows.Forms.Label lblKpi1;
        private System.Windows.Forms.Label lblKpi1Titre;
        private System.Windows.Forms.Panel pnlKpi2;
        private System.Windows.Forms.Label lblKpi2;
        private System.Windows.Forms.Label lblKpi2Titre;
        private System.Windows.Forms.Panel pnlKpi3;
        private System.Windows.Forms.Label lblKpi3;
        private System.Windows.Forms.Label lblKpi3Titre;
        private System.Windows.Forms.Panel pnlKpi4;
        private System.Windows.Forms.Label lblKpi4;
        private System.Windows.Forms.Label lblKpi4Titre;
        private System.Windows.Forms.Panel pnlKpi5;
        private System.Windows.Forms.Label lblKpi5;
        private System.Windows.Forms.Label lblKpi5Titre;
        private System.Windows.Forms.Panel pnlKpi6;
        private System.Windows.Forms.Label lblKpi6;
        private System.Windows.Forms.Label lblKpi6Titre;
        private System.Windows.Forms.Panel pnlAlerte;
        private System.Windows.Forms.Label lblAlerte;
        private System.Windows.Forms.Button btnVoirRetards;
        private System.Windows.Forms.Button btnActualiser;
        private GestionAchats.Forms.GraphiqueBarres graphStatuts;
        private GestionAchats.Forms.GraphiqueBarres graphMois;
        private GestionAchats.Forms.GraphiqueBarres graphNotes;
        private System.Windows.Forms.GroupBox grpRetards;
        private System.Windows.Forms.DataGridView dgvRetards;
        private System.Windows.Forms.GroupBox grpClassement;
        private System.Windows.Forms.DataGridView dgv;
    }
}
