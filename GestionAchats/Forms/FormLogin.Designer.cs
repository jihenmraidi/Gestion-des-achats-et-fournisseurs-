namespace GestionAchats.Forms
{
    partial class FormLogin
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
            this.lblTitre = new System.Windows.Forms.Label();
            this.lblSousTitre = new System.Windows.Forms.Label();
            this.lblLogin = new System.Windows.Forms.Label();
            this.txtLogin = new System.Windows.Forms.TextBox();
            this.lblMotDePasse = new System.Windows.Forms.Label();
            this.txtMotDePasse = new System.Windows.Forms.TextBox();
            this.chkAfficher = new System.Windows.Forms.CheckBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.btnConnexion = new System.Windows.Forms.Button();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // lblTitre
            //
            this.lblTitre.Location = new System.Drawing.Point(20, 18);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(340, 28);
            this.lblTitre.TabIndex = 0;
            this.lblTitre.Text = "Gestion des achats et fournisseurs";
            this.lblTitre.AutoSize = false;
            this.lblTitre.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            //
            // lblSousTitre
            //
            this.lblSousTitre.Location = new System.Drawing.Point(20, 50);
            this.lblSousTitre.Name = "lblSousTitre";
            this.lblSousTitre.Size = new System.Drawing.Size(340, 22);
            this.lblSousTitre.TabIndex = 1;
            this.lblSousTitre.Text = "Connectez-vous pour continuer";
            this.lblSousTitre.AutoSize = false;
            this.lblSousTitre.ForeColor = System.Drawing.Color.DimGray;
            //
            // lblLogin
            //
            this.lblLogin.Location = new System.Drawing.Point(20, 90);
            this.lblLogin.Name = "lblLogin";
            this.lblLogin.Size = new System.Drawing.Size(100, 20);
            this.lblLogin.TabIndex = 2;
            this.lblLogin.Text = "Login";
            this.lblLogin.AutoSize = true;
            //
            // txtLogin
            //
            this.txtLogin.Location = new System.Drawing.Point(20, 112);
            this.txtLogin.Name = "txtLogin";
            this.txtLogin.Size = new System.Drawing.Size(340, 27);
            this.txtLogin.TabIndex = 3;
            this.txtLogin.MaxLength = 50;
            //
            // lblMotDePasse
            //
            this.lblMotDePasse.Location = new System.Drawing.Point(20, 150);
            this.lblMotDePasse.Name = "lblMotDePasse";
            this.lblMotDePasse.Size = new System.Drawing.Size(100, 20);
            this.lblMotDePasse.TabIndex = 4;
            this.lblMotDePasse.Text = "Mot de passe";
            this.lblMotDePasse.AutoSize = true;
            //
            // txtMotDePasse
            //
            this.txtMotDePasse.Location = new System.Drawing.Point(20, 172);
            this.txtMotDePasse.Name = "txtMotDePasse";
            this.txtMotDePasse.Size = new System.Drawing.Size(340, 27);
            this.txtMotDePasse.TabIndex = 5;
            this.txtMotDePasse.UseSystemPasswordChar = true;
            //
            // chkAfficher
            //
            this.chkAfficher.Location = new System.Drawing.Point(20, 204);
            this.chkAfficher.Name = "chkAfficher";
            this.chkAfficher.Size = new System.Drawing.Size(220, 24);
            this.chkAfficher.TabIndex = 6;
            this.chkAfficher.Text = "Afficher le mot de passe";
            this.chkAfficher.AutoSize = true;
            this.chkAfficher.UseVisualStyleBackColor = true;
            this.chkAfficher.CheckedChanged += new System.EventHandler(this.chkAfficher_CheckedChanged);
            //
            // lblMessage
            //
            this.lblMessage.Location = new System.Drawing.Point(20, 234);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(340, 22);
            this.lblMessage.TabIndex = 7;
            this.lblMessage.Text = "";
            this.lblMessage.AutoSize = false;
            this.lblMessage.ForeColor = System.Drawing.Color.Firebrick;
            //
            // btnConnexion
            //
            this.btnConnexion.Location = new System.Drawing.Point(20, 264);
            this.btnConnexion.Name = "btnConnexion";
            this.btnConnexion.Size = new System.Drawing.Size(170, 38);
            this.btnConnexion.TabIndex = 8;
            this.btnConnexion.Text = "Se connecter";
            this.btnConnexion.UseVisualStyleBackColor = true;
            this.btnConnexion.Click += new System.EventHandler(this.btnConnexion_Click);
            //
            // btnQuitter
            //
            this.btnQuitter.Location = new System.Drawing.Point(200, 264);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(160, 38);
            this.btnQuitter.TabIndex = 9;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = true;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            //
            // FormLogin
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 318);
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.lblSousTitre);
            this.Controls.Add(this.lblLogin);
            this.Controls.Add(this.txtLogin);
            this.Controls.Add(this.lblMotDePasse);
            this.Controls.Add(this.txtMotDePasse);
            this.Controls.Add(this.chkAfficher);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnConnexion);
            this.Controls.Add(this.btnQuitter);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Name = "FormLogin";
            this.Text = "Connexion";
            this.Load += new System.EventHandler(this.FormLogin_Load);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.Label lblSousTitre;
        private System.Windows.Forms.Label lblLogin;
        private System.Windows.Forms.TextBox txtLogin;
        private System.Windows.Forms.Label lblMotDePasse;
        private System.Windows.Forms.TextBox txtMotDePasse;
        private System.Windows.Forms.CheckBox chkAfficher;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Button btnConnexion;
        private System.Windows.Forms.Button btnQuitter;
    }
}
