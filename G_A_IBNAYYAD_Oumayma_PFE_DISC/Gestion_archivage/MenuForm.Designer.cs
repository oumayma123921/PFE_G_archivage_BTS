
using System;

namespace Gestion_archivage
{
    partial class MenuForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuForm));
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.comboBox3 = new System.Windows.Forms.ComboBox();
            this.comboBox2 = new System.Windows.Forms.ComboBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.txt_niveaue = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_supprimer1 = new System.Windows.Forms.Button();
            this.btn_supprimer = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_importer1 = new System.Windows.Forms.Button();
            this.pic2 = new System.Windows.Forms.PictureBox();
            this.btn_importer = new System.Windows.Forms.Button();
            this.pic1 = new System.Windows.Forms.PictureBox();
            this.btn_mod = new System.Windows.Forms.Button();
            this.btn_annuler = new System.Windows.Forms.Button();
            this.btn_ok = new System.Windows.Forms.Button();
            this.txt_cn = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txt_nom_arab = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.txt_ln = new System.Windows.Forms.TextBox();
            this.txt_ne = new System.Windows.Forms.TextBox();
            this.txt_nd = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btn_valider = new System.Windows.Forms.Button();
            this.btn_modifier = new System.Windows.Forms.Button();
            this.btn_supp = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic1)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(97, 18);
            this.textBox1.Multiline = true;
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(132, 29);
            this.textBox1.TabIndex = 62;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Location = new System.Drawing.Point(5, 19);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.Size = new System.Drawing.Size(1047, 433);
            this.dataGridView1.TabIndex = 58;
            this.dataGridView1.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick_1);
            // 
            // comboBox3
            // 
            this.comboBox3.FormattingEnabled = true;
            this.comboBox3.Items.AddRange(new object[] {
            "Accordé",
            "Pas accordé"});
            this.comboBox3.Location = new System.Drawing.Point(539, 214);
            this.comboBox3.Name = "comboBox3";
            this.comboBox3.Size = new System.Drawing.Size(121, 21);
            this.comboBox3.TabIndex = 57;
            // 
            // comboBox2
            // 
            this.comboBox2.FormattingEnabled = true;
            this.comboBox2.Items.AddRange(new object[] {
            "Anglais",
            "Espagnol",
            "Allemand"});
            this.comboBox2.Location = new System.Drawing.Point(539, 109);
            this.comboBox2.Name = "comboBox2";
            this.comboBox2.Size = new System.Drawing.Size(121, 21);
            this.comboBox2.TabIndex = 56;
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "Détail",
            "Il est titulaire d\'un baccalauréat",
            "Il est titulaire d\'un Certificat",
            "n\'a pas rejoint"});
            this.comboBox1.Location = new System.Drawing.Point(144, 256);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(121, 21);
            this.comboBox1.TabIndex = 55;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged_1);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.Location = new System.Drawing.Point(539, 163);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker1.TabIndex = 52;
            // 
            // txt_niveaue
            // 
            this.txt_niveaue.Location = new System.Drawing.Point(539, 61);
            this.txt_niveaue.Name = "txt_niveaue";
            this.txt_niveaue.Size = new System.Drawing.Size(100, 20);
            this.txt_niveaue.TabIndex = 51;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(12, 259);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(84, 13);
            this.label13.TabIndex = 46;
            this.label13.Text = "Statut d\'étudiant";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(366, 217);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(64, 13);
            this.label12.TabIndex = 45;
            this.label12.Text = "Aide sociale";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(366, 64);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(79, 13);
            this.label11.TabIndex = 44;
            this.label11.Text = "Niveau d\'étude";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(366, 112);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(137, 13);
            this.label10.TabIndex = 43;
            this.label10.Text = "Deuxième langue étrangère";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(366, 165);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(96, 13);
            this.label8.TabIndex = 41;
            this.label8.Text = "Date de naissance";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.CadetBlue;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btn_supprimer1);
            this.panel1.Controls.Add(this.btn_supprimer);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.btn_importer1);
            this.panel1.Controls.Add(this.pic2);
            this.panel1.Controls.Add(this.btn_importer);
            this.panel1.Controls.Add(this.pic1);
            this.panel1.Controls.Add(this.btn_mod);
            this.panel1.Controls.Add(this.btn_annuler);
            this.panel1.Controls.Add(this.btn_ok);
            this.panel1.Controls.Add(this.txt_cn);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.txt_nom_arab);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.dateTimePicker2);
            this.panel1.Controls.Add(this.txt_ln);
            this.panel1.Controls.Add(this.txt_ne);
            this.panel1.Controls.Add(this.txt_nd);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.comboBox3);
            this.panel1.Controls.Add(this.comboBox2);
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.dateTimePicker1);
            this.panel1.Controls.Add(this.txt_niveaue);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.label12);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Location = new System.Drawing.Point(5, 19);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(923, 348);
            this.panel1.TabIndex = 71;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // btn_supprimer1
            // 
            this.btn_supprimer1.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_supprimer1.Image = global::Gestion_archivage.Properties.Resources.supprimer1;
            this.btn_supprimer1.Location = new System.Drawing.Point(752, 256);
            this.btn_supprimer1.Name = "btn_supprimer1";
            this.btn_supprimer1.Size = new System.Drawing.Size(45, 40);
            this.btn_supprimer1.TabIndex = 92;
            this.btn_supprimer1.UseVisualStyleBackColor = false;
            this.btn_supprimer1.Click += new System.EventHandler(this.btn_supprimer1_Click);
            // 
            // btn_supprimer
            // 
            this.btn_supprimer.BackColor = System.Drawing.SystemColors.ControlLight;
            this.btn_supprimer.Image = global::Gestion_archivage.Properties.Resources.supprimer1;
            this.btn_supprimer.Location = new System.Drawing.Point(751, 92);
            this.btn_supprimer.Name = "btn_supprimer";
            this.btn_supprimer.Size = new System.Drawing.Size(45, 38);
            this.btn_supprimer.TabIndex = 91;
            this.btn_supprimer.UseVisualStyleBackColor = false;
            this.btn_supprimer.Click += new System.EventHandler(this.btn_supprimer_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(795, 179);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(121, 13);
            this.label6.TabIndex = 90;
            this.label6.Text = "Extracteur de points";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(800, 12);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(64, 13);
            this.label5.TabIndex = 89;
            this.label5.Text = "Résultats ";
            // 
            // btn_importer1
            // 
            this.btn_importer1.Image = global::Gestion_archivage.Properties.Resources.ajouter_une_image;
            this.btn_importer1.Location = new System.Drawing.Point(751, 205);
            this.btn_importer1.Name = "btn_importer1";
            this.btn_importer1.Size = new System.Drawing.Size(45, 37);
            this.btn_importer1.TabIndex = 88;
            this.btn_importer1.UseVisualStyleBackColor = true;
            this.btn_importer1.Click += new System.EventHandler(this.btn_importer1_Click);
            // 
            // pic2
            // 
            this.pic2.Image = ((System.Drawing.Image)(resources.GetObject("pic2.Image")));
            this.pic2.Location = new System.Drawing.Point(803, 198);
            this.pic2.Name = "pic2";
            this.pic2.Size = new System.Drawing.Size(112, 107);
            this.pic2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic2.TabIndex = 87;
            this.pic2.TabStop = false;
            // 
            // btn_importer
            // 
            this.btn_importer.Image = global::Gestion_archivage.Properties.Resources.ajouter_une_image;
            this.btn_importer.Location = new System.Drawing.Point(751, 39);
            this.btn_importer.Name = "btn_importer";
            this.btn_importer.Size = new System.Drawing.Size(45, 38);
            this.btn_importer.TabIndex = 86;
            this.btn_importer.UseVisualStyleBackColor = true;
            this.btn_importer.Click += new System.EventHandler(this.btn_importer_Click);
            // 
            // pic1
            // 
            this.pic1.Image = ((System.Drawing.Image)(resources.GetObject("pic1.Image")));
            this.pic1.Location = new System.Drawing.Point(803, 28);
            this.pic1.Name = "pic1";
            this.pic1.Size = new System.Drawing.Size(112, 107);
            this.pic1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic1.TabIndex = 85;
            this.pic1.TabStop = false;
            this.pic1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // btn_mod
            // 
            this.btn_mod.Image = global::Gestion_archivage.Properties.Resources.editer1;
            this.btn_mod.Location = new System.Drawing.Point(174, 296);
            this.btn_mod.Name = "btn_mod";
            this.btn_mod.Size = new System.Drawing.Size(83, 47);
            this.btn_mod.TabIndex = 84;
            this.btn_mod.UseVisualStyleBackColor = true;
            this.btn_mod.Click += new System.EventHandler(this.btn_mod_Click);
            // 
            // btn_annuler
            // 
            this.btn_annuler.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.btn_annuler.Image = global::Gestion_archivage.Properties.Resources.annuler;
            this.btn_annuler.Location = new System.Drawing.Point(685, 296);
            this.btn_annuler.Name = "btn_annuler";
            this.btn_annuler.Size = new System.Drawing.Size(54, 47);
            this.btn_annuler.TabIndex = 83;
            this.btn_annuler.UseVisualStyleBackColor = true;
            this.btn_annuler.Click += new System.EventHandler(this.btn_annuler_Click);
            // 
            // btn_ok
            // 
            this.btn_ok.Image = global::Gestion_archivage.Properties.Resources.couche_plus1;
            this.btn_ok.Location = new System.Drawing.Point(85, 296);
            this.btn_ok.Name = "btn_ok";
            this.btn_ok.Size = new System.Drawing.Size(83, 47);
            this.btn_ok.TabIndex = 82;
            this.btn_ok.UseVisualStyleBackColor = true;
            this.btn_ok.Click += new System.EventHandler(this.btn_ok_Click);
            // 
            // txt_cn
            // 
            this.txt_cn.Location = new System.Drawing.Point(539, 14);
            this.txt_cn.Name = "txt_cn";
            this.txt_cn.Size = new System.Drawing.Size(100, 20);
            this.txt_cn.TabIndex = 81;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(366, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 13);
            this.label2.TabIndex = 80;
            this.label2.Text = "Chiffre national";
            // 
            // txt_nom_arab
            // 
            this.txt_nom_arab.Location = new System.Drawing.Point(145, 109);
            this.txt_nom_arab.Name = "txt_nom_arab";
            this.txt_nom_arab.Size = new System.Drawing.Size(100, 20);
            this.txt_nom_arab.TabIndex = 79;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(12, 112);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(124, 13);
            this.label3.TabIndex = 78;
            this.label3.Text = "Nom en Arabe d\'etudient";
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.Location = new System.Drawing.Point(144, 159);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(200, 20);
            this.dateTimePicker2.TabIndex = 77;
            // 
            // txt_ln
            // 
            this.txt_ln.Location = new System.Drawing.Point(144, 210);
            this.txt_ln.Name = "txt_ln";
            this.txt_ln.Size = new System.Drawing.Size(100, 20);
            this.txt_ln.TabIndex = 76;
            // 
            // txt_ne
            // 
            this.txt_ne.Location = new System.Drawing.Point(144, 61);
            this.txt_ne.Name = "txt_ne";
            this.txt_ne.Size = new System.Drawing.Size(100, 20);
            this.txt_ne.TabIndex = 75;
            // 
            // txt_nd
            // 
            this.txt_nd.Location = new System.Drawing.Point(144, 14);
            this.txt_nd.Name = "txt_nd";
            this.txt_nd.Size = new System.Drawing.Size(100, 20);
            this.txt_nd.TabIndex = 74;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(12, 213);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(93, 13);
            this.label9.TabIndex = 73;
            this.label9.Text = "Lieu de naissance";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(13, 162);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(78, 13);
            this.label7.TabIndex = 72;
            this.label7.Text = "Date de départ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 64);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(78, 13);
            this.label4.TabIndex = 71;
            this.label4.Text = "Nom d\'etudient";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 13);
            this.label1.TabIndex = 70;
            this.label1.Text = "Numéro d\'inscription";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.button2);
            this.groupBox1.Controls.Add(this.button6);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.button3);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Location = new System.Drawing.Point(0, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(704, 59);
            this.groupBox1.TabIndex = 72;
            this.groupBox1.TabStop = false;
            // 
            // button2
            // 
            this.button2.Image = global::Gestion_archivage.Properties.Resources.importation_de_fichiers;
            this.button2.Location = new System.Drawing.Point(627, 12);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(51, 38);
            this.button2.TabIndex = 65;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // button6
            // 
            this.button6.Image = global::Gestion_archivage.Properties.Resources.chercher;
            this.button6.Location = new System.Drawing.Point(68, 18);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(27, 29);
            this.button6.TabIndex = 63;
            this.button6.UseVisualStyleBackColor = true;
            this.button6.Click += new System.EventHandler(this.button6_Click_1);
            // 
            // btn_PDF
            // 
            this.button3.Image = global::Gestion_archivage.Properties.Resources.cloud_download_alt;
            this.button3.Location = new System.Drawing.Point(511, 12);
            this.button3.Name = "btn_PDF";
            this.button3.Size = new System.Drawing.Size(52, 38);
            this.button3.TabIndex = 59;
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click_1);
            // 
            // button1
            // 
            this.button1.Image = global::Gestion_archivage.Properties.Resources.exportation_de_fichiers;
            this.button1.Location = new System.Drawing.Point(569, 12);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(52, 38);
            this.button1.TabIndex = 64;
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_2);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.panel1);
            this.groupBox2.Controls.Add(this.dataGridView1);
            this.groupBox2.Location = new System.Drawing.Point(0, 61);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(1058, 458);
            this.groupBox2.TabIndex = 73;
            this.groupBox2.TabStop = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.btn_valider);
            this.groupBox3.Controls.Add(this.btn_modifier);
            this.groupBox3.Controls.Add(this.btn_supp);
            this.groupBox3.Location = new System.Drawing.Point(723, 3);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(335, 59);
            this.groupBox3.TabIndex = 74;
            this.groupBox3.TabStop = false;
            // 
            // btn_valider
            // 
            this.btn_valider.Image = global::Gestion_archivage.Properties.Resources.couche_plus;
            this.btn_valider.Location = new System.Drawing.Point(47, 10);
            this.btn_valider.Name = "btn_valider";
            this.btn_valider.Size = new System.Drawing.Size(64, 42);
            this.btn_valider.TabIndex = 62;
            this.btn_valider.UseVisualStyleBackColor = true;
            this.btn_valider.Click += new System.EventHandler(this.btn_valider_Click_2);
            // 
            // btn_modifier
            // 
            this.btn_modifier.Image = global::Gestion_archivage.Properties.Resources.editer1;
            this.btn_modifier.Location = new System.Drawing.Point(133, 11);
            this.btn_modifier.Name = "btn_modifier";
            this.btn_modifier.Size = new System.Drawing.Size(64, 41);
            this.btn_modifier.TabIndex = 63;
            this.btn_modifier.UseVisualStyleBackColor = true;
            this.btn_modifier.Click += new System.EventHandler(this.btn_modifier_Click);
            // 
            // btn_supp
            // 
            this.btn_supp.Image = global::Gestion_archivage.Properties.Resources.supprimer;
            this.btn_supp.Location = new System.Drawing.Point(224, 11);
            this.btn_supp.Name = "btn_supp";
            this.btn_supp.Size = new System.Drawing.Size(64, 41);
            this.btn_supp.TabIndex = 64;
            this.btn_supp.UseVisualStyleBackColor = true;
            this.btn_supp.Click += new System.EventHandler(this.button5_Click_2);
            // 
            // MenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.GradientActiveCaption;
            this.ClientSize = new System.Drawing.Size(1061, 514);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "MenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "MenuForm";
            this.Load += new System.EventHandler(this.MenuForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pic1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private void cboSheet_SelectedIndexChanged(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.ComboBox comboBox3;
        private System.Windows.Forms.ComboBox comboBox2;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.TextBox txt_niveaue;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_annuler;
        private System.Windows.Forms.Button btn_ok;
        private System.Windows.Forms.TextBox txt_cn;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txt_nom_arab;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.TextBox txt_ln;
        private System.Windows.Forms.TextBox txt_ne;
        private System.Windows.Forms.TextBox txt_nd;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btn_mod;
        private System.Windows.Forms.Button btn_importer1;
        private System.Windows.Forms.PictureBox pic2;
        private System.Windows.Forms.Button btn_importer;
        private System.Windows.Forms.PictureBox pic1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btn_supprimer1;
        private System.Windows.Forms.Button btn_supprimer;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btn_valider;
        private System.Windows.Forms.Button btn_modifier;
        private System.Windows.Forms.Button btn_supp;
    }
}