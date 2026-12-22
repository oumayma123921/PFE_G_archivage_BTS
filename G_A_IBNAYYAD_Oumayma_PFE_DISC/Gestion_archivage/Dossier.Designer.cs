
namespace Gestion_archivage
{
    partial class Dossier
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
            this.DGV_dossier = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.btn_supp = new System.Windows.Forms.Button();
            this.btn_ajouter_dossier = new System.Windows.Forms.Button();
            this.btn_rech = new System.Windows.Forms.Button();
            this.txt_inscrio = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.panel_ajout_dossier = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btn_ajouter = new System.Windows.Forms.Button();
            this.btn_mod = new System.Windows.Forms.Button();
            this.btn_fermer = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txt_annee = new System.Windows.Forms.TextBox();
            this.txt_Fil = new System.Windows.Forms.TextBox();
            this.txt_numI = new System.Windows.Forms.TextBox();
            this.txt_numD = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DGV_dossier)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.panel_ajout_dossier.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // DGV_dossier
            // 
            this.DGV_dossier.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGV_dossier.Location = new System.Drawing.Point(8, 74);
            this.DGV_dossier.Name = "DGV_dossier";
            this.DGV_dossier.Size = new System.Drawing.Size(779, 363);
            this.DGV_dossier.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.btn_supp);
            this.groupBox1.Controls.Add(this.btn_ajouter_dossier);
            this.groupBox1.Controls.Add(this.btn_rech);
            this.groupBox1.Controls.Add(this.txt_inscrio);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(8, 7);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(779, 58);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Recherche ";
            // 
            // button1
            // 
            this.button1.CausesValidation = false;
            this.button1.Image = global::Gestion_archivage.Properties.Resources.editer;
            this.button1.Location = new System.Drawing.Point(638, 10);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(59, 42);
            this.button1.TabIndex = 6;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // btn_supp
            // 
            this.btn_supp.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_supp.Image = global::Gestion_archivage.Properties.Resources.supprimer_le_dossier;
            this.btn_supp.Location = new System.Drawing.Point(712, 10);
            this.btn_supp.Name = "btn_supp";
            this.btn_supp.Size = new System.Drawing.Size(59, 42);
            this.btn_supp.TabIndex = 10;
            this.btn_supp.UseVisualStyleBackColor = true;
            this.btn_supp.Click += new System.EventHandler(this.btn_supp_Click);
            // 
            // btn_ajouter_dossier
            // 
            this.btn_ajouter_dossier.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ajouter_dossier.Image = global::Gestion_archivage.Properties.Resources.ajouter_le_dossier1;
            this.btn_ajouter_dossier.Location = new System.Drawing.Point(569, 10);
            this.btn_ajouter_dossier.Name = "btn_ajouter_dossier";
            this.btn_ajouter_dossier.Size = new System.Drawing.Size(54, 42);
            this.btn_ajouter_dossier.TabIndex = 5;
            this.btn_ajouter_dossier.UseVisualStyleBackColor = true;
            this.btn_ajouter_dossier.Click += new System.EventHandler(this.btn_ajouter_dossier_Click);
            // 
            // btn_rech
            // 
            this.btn_rech.Image = global::Gestion_archivage.Properties.Resources.lieu_de_recherche;
            this.btn_rech.Location = new System.Drawing.Point(329, 10);
            this.btn_rech.Name = "btn_rech";
            this.btn_rech.Size = new System.Drawing.Size(59, 42);
            this.btn_rech.TabIndex = 4;
            this.btn_rech.UseVisualStyleBackColor = true;
            this.btn_rech.Click += new System.EventHandler(this.btn_rech_Click);
            // 
            // txt_inscrio
            // 
            this.txt_inscrio.Location = new System.Drawing.Point(182, 22);
            this.txt_inscrio.Name = "txt_inscrio";
            this.txt_inscrio.Size = new System.Drawing.Size(141, 20);
            this.txt_inscrio.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(41, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Recherche  :";
            // 
            // panel_ajout_dossier
            // 
            this.panel_ajout_dossier.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel_ajout_dossier.Controls.Add(this.groupBox3);
            this.panel_ajout_dossier.Controls.Add(this.groupBox2);
            this.panel_ajout_dossier.Location = new System.Drawing.Point(8, 74);
            this.panel_ajout_dossier.Name = "panel_ajout_dossier";
            this.panel_ajout_dossier.Size = new System.Drawing.Size(763, 218);
            this.panel_ajout_dossier.TabIndex = 2;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btn_ajouter);
            this.groupBox3.Controls.Add(this.btn_mod);
            this.groupBox3.Controls.Add(this.btn_fermer);
            this.groupBox3.Location = new System.Drawing.Point(645, 19);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(111, 169);
            this.groupBox3.TabIndex = 13;
            this.groupBox3.TabStop = false;
            // 
            // btn_ajouter
            // 
            this.btn_ajouter.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ajouter.Image = global::Gestion_archivage.Properties.Resources.ajouter_le_dossier1;
            this.btn_ajouter.Location = new System.Drawing.Point(6, 19);
            this.btn_ajouter.Name = "btn_ajouter";
            this.btn_ajouter.Size = new System.Drawing.Size(101, 43);
            this.btn_ajouter.TabIndex = 8;
            this.btn_ajouter.UseVisualStyleBackColor = true;
            this.btn_ajouter.Click += new System.EventHandler(this.btn_ajouter_Click);
            // 
            // btn_mod
            // 
            this.btn_mod.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_mod.Image = global::Gestion_archivage.Properties.Resources.editer1;
            this.btn_mod.Location = new System.Drawing.Point(6, 68);
            this.btn_mod.Name = "btn_mod";
            this.btn_mod.Size = new System.Drawing.Size(101, 43);
            this.btn_mod.TabIndex = 9;
            this.btn_mod.UseVisualStyleBackColor = true;
            this.btn_mod.Click += new System.EventHandler(this.btn_mod_Click);
            // 
            // btn_fermer
            // 
            this.btn_fermer.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_fermer.Image = global::Gestion_archivage.Properties.Resources.annuler;
            this.btn_fermer.Location = new System.Drawing.Point(6, 120);
            this.btn_fermer.Name = "btn_fermer";
            this.btn_fermer.Size = new System.Drawing.Size(101, 43);
            this.btn_fermer.TabIndex = 11;
            this.btn_fermer.UseVisualStyleBackColor = true;
            this.btn_fermer.Click += new System.EventHandler(this.btn_fermer_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.LightSteelBlue;
            this.groupBox2.Controls.Add(this.txt_annee);
            this.groupBox2.Controls.Add(this.txt_Fil);
            this.groupBox2.Controls.Add(this.txt_numI);
            this.groupBox2.Controls.Add(this.txt_numD);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.ForeColor = System.Drawing.SystemColors.ControlText;
            this.groupBox2.Location = new System.Drawing.Point(18, 18);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(617, 171);
            this.groupBox2.TabIndex = 12;
            this.groupBox2.TabStop = false;
            // 
            // txt_annee
            // 
            this.txt_annee.Location = new System.Drawing.Point(441, 110);
            this.txt_annee.Name = "txt_annee";
            this.txt_annee.Size = new System.Drawing.Size(134, 20);
            this.txt_annee.TabIndex = 7;
            // 
            // txt_Fil
            // 
            this.txt_Fil.Location = new System.Drawing.Point(441, 24);
            this.txt_Fil.Name = "txt_Fil";
            this.txt_Fil.Size = new System.Drawing.Size(134, 20);
            this.txt_Fil.TabIndex = 6;
            // 
            // txt_numI
            // 
            this.txt_numI.Location = new System.Drawing.Point(196, 110);
            this.txt_numI.Name = "txt_numI";
            this.txt_numI.Size = new System.Drawing.Size(134, 20);
            this.txt_numI.TabIndex = 5;
            this.txt_numI.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txt_numD
            // 
            this.txt_numD.Location = new System.Drawing.Point(196, 24);
            this.txt_numD.Name = "txt_numD";
            this.txt_numD.Size = new System.Drawing.Size(134, 20);
            this.txt_numD.TabIndex = 4;
            this.txt_numD.TextChanged += new System.EventHandler(this.txt_numD_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(362, 25);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(60, 16);
            this.label6.TabIndex = 3;
            this.label6.Text = "Filiere :";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(362, 111);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(60, 16);
            this.label5.TabIndex = 2;
            this.label5.Text = "Annee :";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(42, 111);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(120, 16);
            this.label4.TabIndex = 1;
            this.label4.Text = "N° d\'inscription :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(42, 25);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(92, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "N° dossier : ";
            // 
            // Dossier
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel_ajout_dossier);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.DGV_dossier);
            this.Name = "Dossier";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Dossier";
            this.Load += new System.EventHandler(this.Dossier_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.DGV_dossier)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panel_ajout_dossier.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView DGV_dossier;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_rech;
        private System.Windows.Forms.TextBox txt_inscrio;
        private System.Windows.Forms.Button btn_ajouter_dossier;
        private System.Windows.Forms.Panel panel_ajout_dossier;
        private System.Windows.Forms.Button btn_supp;
        private System.Windows.Forms.Button btn_mod;
        private System.Windows.Forms.Button btn_ajouter;
        private System.Windows.Forms.TextBox txt_annee;
        private System.Windows.Forms.TextBox txt_Fil;
        private System.Windows.Forms.TextBox txt_numI;
        private System.Windows.Forms.TextBox txt_numD;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_fermer;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
    }
}