
namespace Gestion_archivage
{
    partial class Ajouter_des_utilisateurs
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
            this.Txt_email = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.cmb_Permission = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Txt_id = new System.Windows.Forms.TextBox();
            this.Txt_MDP = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel_utilisateur = new System.Windows.Forms.Panel();
            this.button6 = new System.Windows.Forms.Button();
            this.btn_supprimer = new System.Windows.Forms.Button();
            this.btn_importer = new System.Windows.Forms.Button();
            this.pic_utilisateur = new System.Windows.Forms.PictureBox();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel_utilisateur.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_utilisateur)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Txt_email
            // 
            this.Txt_email.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_email.Location = new System.Drawing.Point(425, 90);
            this.Txt_email.Name = "Txt_email";
            this.Txt_email.Size = new System.Drawing.Size(153, 26);
            this.Txt_email.TabIndex = 3;
            this.Txt_email.TextChanged += new System.EventHandler(this.Txt_email_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(291, 92);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(60, 21);
            this.label1.TabIndex = 5;
            this.label1.Text = "Email :";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(94, 12);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(694, 431);
            this.dataGridView1.TabIndex = 7;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // cmb_Permission
            // 
            this.cmb_Permission.FormattingEnabled = true;
            this.cmb_Permission.Items.AddRange(new object[] {
            "Directeur",
            "Utilisateur"});
            this.cmb_Permission.Location = new System.Drawing.Point(425, 221);
            this.cmb_Permission.Name = "cmb_Permission";
            this.cmb_Permission.Size = new System.Drawing.Size(121, 21);
            this.cmb_Permission.TabIndex = 16;
            this.cmb_Permission.SelectedIndexChanged += new System.EventHandler(this.cmb_Permission_SelectedIndexChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(291, 219);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(101, 21);
            this.label4.TabIndex = 15;
            this.label4.Text = "Permission :";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(291, 27);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(38, 21);
            this.label3.TabIndex = 9;
            this.label3.Text = "ID :";
            // 
            // Txt_id
            // 
            this.Txt_id.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_id.Location = new System.Drawing.Point(425, 22);
            this.Txt_id.Name = "Txt_id";
            this.Txt_id.Size = new System.Drawing.Size(71, 26);
            this.Txt_id.TabIndex = 8;
            this.Txt_id.TextChanged += new System.EventHandler(this.Txt_id_TextChanged);
            // 
            // Txt_MDP
            // 
            this.Txt_MDP.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_MDP.Location = new System.Drawing.Point(425, 156);
            this.Txt_MDP.Name = "Txt_MDP";
            this.Txt_MDP.Size = new System.Drawing.Size(153, 26);
            this.Txt_MDP.TabIndex = 7;
            this.Txt_MDP.TextChanged += new System.EventHandler(this.Txt_MDP_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(285, 158);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(121, 21);
            this.label2.TabIndex = 6;
            this.label2.Text = "Mot de Passe :";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // panel_utilisateur
            // 
            this.panel_utilisateur.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.panel_utilisateur.Controls.Add(this.button6);
            this.panel_utilisateur.Controls.Add(this.btn_supprimer);
            this.panel_utilisateur.Controls.Add(this.btn_importer);
            this.panel_utilisateur.Controls.Add(this.pic_utilisateur);
            this.panel_utilisateur.Controls.Add(this.button4);
            this.panel_utilisateur.Controls.Add(this.button5);
            this.panel_utilisateur.Controls.Add(this.cmb_Permission);
            this.panel_utilisateur.Controls.Add(this.label3);
            this.panel_utilisateur.Controls.Add(this.label4);
            this.panel_utilisateur.Controls.Add(this.Txt_id);
            this.panel_utilisateur.Controls.Add(this.Txt_MDP);
            this.panel_utilisateur.Controls.Add(this.label1);
            this.panel_utilisateur.Controls.Add(this.label2);
            this.panel_utilisateur.Controls.Add(this.Txt_email);
            this.panel_utilisateur.Location = new System.Drawing.Point(95, 12);
            this.panel_utilisateur.Name = "panel_utilisateur";
            this.panel_utilisateur.Size = new System.Drawing.Size(594, 346);
            this.panel_utilisateur.TabIndex = 11;
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.SystemColors.ControlLight;
            this.button6.Image = global::Gestion_archivage.Properties.Resources.supprimer1;
            this.button6.Location = new System.Drawing.Point(3, 305);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(92, 38);
            this.button6.TabIndex = 94;
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // btn_supprimer
            // 
            this.btn_supprimer.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_supprimer.Image = global::Gestion_archivage.Properties.Resources.supprimer1;
            this.btn_supprimer.Location = new System.Drawing.Point(55, 221);
            this.btn_supprimer.Name = "btn_supprimer";
            this.btn_supprimer.Size = new System.Drawing.Size(92, 38);
            this.btn_supprimer.TabIndex = 93;
            this.btn_supprimer.UseVisualStyleBackColor = false;
            this.btn_supprimer.Click += new System.EventHandler(this.btn_supprimer_Click);
            // 
            // btn_importer
            // 
            this.btn_importer.Image = global::Gestion_archivage.Properties.Resources.ajouter_une_image;
            this.btn_importer.Location = new System.Drawing.Point(153, 221);
            this.btn_importer.Name = "btn_importer";
            this.btn_importer.Size = new System.Drawing.Size(99, 38);
            this.btn_importer.TabIndex = 92;
            this.btn_importer.UseVisualStyleBackColor = true;
            this.btn_importer.Click += new System.EventHandler(this.btn_importer_Click);
            // 
            // pic_utilisateur
            // 
            this.pic_utilisateur.Location = new System.Drawing.Point(45, 25);
            this.pic_utilisateur.Name = "pic_utilisateur";
            this.pic_utilisateur.Size = new System.Drawing.Size(207, 183);
            this.pic_utilisateur.TabIndex = 20;
            this.pic_utilisateur.TabStop = false;
            // 
            // button4
            // 
            this.button4.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.Image = global::Gestion_archivage.Properties.Resources.ajout_dutilisateur;
            this.button4.Location = new System.Drawing.Point(438, 289);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(58, 44);
            this.button4.TabIndex = 18;
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Image = global::Gestion_archivage.Properties.Resources.editer1;
            this.button5.Location = new System.Drawing.Point(519, 289);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(59, 44);
            this.button5.TabIndex = 19;
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Location = new System.Drawing.Point(10, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(78, 431);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            // 
            // button3
            // 
            this.button3.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.Image = global::Gestion_archivage.Properties.Resources.supprimer_lutilisateur;
            this.button3.Location = new System.Drawing.Point(11, 157);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(55, 44);
            this.button3.TabIndex = 21;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Image = global::Gestion_archivage.Properties.Resources.editer1;
            this.button2.Location = new System.Drawing.Point(10, 92);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(59, 44);
            this.button2.TabIndex = 20;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Image = global::Gestion_archivage.Properties.Resources.ajout_dutilisateur;
            this.button1.Location = new System.Drawing.Point(11, 25);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(58, 44);
            this.button1.TabIndex = 19;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // Ajouter_des_utilisateurs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel_utilisateur);
            this.Controls.Add(this.dataGridView1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "Ajouter_des_utilisateurs";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ajouter_des_utilisateurs";
            this.Load += new System.EventHandler(this.Ajouter_des_utilisateurs_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel_utilisateur.ResumeLayout(false);
            this.panel_utilisateur.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic_utilisateur)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox Txt_email;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.TextBox Txt_MDP;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Txt_id;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmb_Permission;
        private System.Windows.Forms.Panel panel_utilisateur;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pic_utilisateur;
        private System.Windows.Forms.Button btn_supprimer;
        private System.Windows.Forms.Button btn_importer;
        private System.Windows.Forms.Button button6;
    }
}