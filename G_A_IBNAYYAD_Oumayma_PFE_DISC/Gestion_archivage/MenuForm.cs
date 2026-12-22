using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using OfficeOpenXml;
using System.Data.OleDb;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;




using Image = System.Drawing.Image;
using Font = iTextSharp.text.Font;

namespace Gestion_archivage
{
    public partial class MenuForm : Form
    {
        public MenuForm()
        {

            InitializeComponent();

        }


        SqlConnection CN = new SqlConnection(@"Data Source=PC-IBNAYYAD;Initial Catalog=Gs_archivage;Integrated Security=True");

        public DataTable DataTabledtexcel { get; private set; }

        private void View()
        {
            SqlCommand cmd1 = new SqlCommand("SELECT  N_inscription as [N°inscription], ChiffreNationale as [Massar], NomArb as [Nom Arabe], Nom as [Nom Francais], DateNaissance as [Date Naissance], DateDepart as [Date Depart], LieuNaissance as [Lieu Naissance], NiveauEtude as [Niveau Etude], StatutEtudiant as [Statut d'etudient], AideSociale as [Aide Sociale], DLE as [Deuxième langue],Resultat , Extracteur_points FROM Ajouter", CN);
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd1;
            DataTable dt = new DataTable();
            dt.Clear();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            panel1.Visible = false;
            View();
        }

        private int currentCertificateNumber = 1;

        private void button3_Click_1(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dataGridView1.SelectedRows[0];

                // Extracting data from the selected row safely
                string numInscription = row.Cells["N°inscription"].Value?.ToString();
                string nomEtudiant = row.Cells["Nom Francais"].Value?.ToString();
                string nomArabeEtudiant = row.Cells["Nom Arabe"].Value?.ToString();
                string dateDepart = row.Cells["Date Depart"].Value?.ToString();
                string dateNaissance = row.Cells["Date Naissance"].Value?.ToString();
                string lieuNaissance = row.Cells["Lieu Naissance"].Value?.ToString();
                string chiffreNational = row.Cells["Massar"].Value?.ToString();
                string niveauEtude = row.Cells["Niveau Etude"].Value?.ToString();
                string deuxiemeLangue = row.Cells["Deuxième langue"].Value?.ToString();
                string aideSociale = row.Cells["Aide Sociale"].Value?.ToString();
                string statutEtudiant = row.Cells["Statut d'etudient"].Value?.ToString();

                // Generate the PDF with the extracted data
                GeneratePDF(numInscription, nomEtudiant, nomArabeEtudiant, dateDepart, dateNaissance, lieuNaissance, chiffreNational, niveauEtude, deuxiemeLangue, aideSociale, statutEtudiant);

                // Increment the certificate number
                currentCertificateNumber++;
                if (currentCertificateNumber > 24) currentCertificateNumber = 1;
            }
            else
            {
                MessageBox.Show("Please select a row.");
            }
        }

        private void GeneratePDF(string numInscription, string nomEtudiant, string nomArabeEtudiant, string dateDepart, string dateNaissance, string lieuNaissance, string chiffreNational, string niveauEtude, string deuxiemeLangue, string aideSociale, string statutEtudiant)
        {
            string filePath = $@"C:\Users\pl\Documents\Certificate_{currentCertificateNumber}.pdf";

            // Load the Arabic font (make sure the file path is correct)
            string arialFontPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), "arial.ttf");
            BaseFont baseFont = BaseFont.CreateFont(arialFontPath, BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
            iTextSharp.text.Font titleFont = new iTextSharp.text.Font(baseFont, 16, iTextSharp.text.Font.BOLD);
            iTextSharp.text.Font normalFont = new iTextSharp.text.Font(baseFont, 12, iTextSharp.text.Font.NORMAL);
            iTextSharp.text.Font smallFont = new iTextSharp.text.Font(baseFont, 10, iTextSharp.text.Font.NORMAL);

            Document doc = new Document(PageSize.A4);
            PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
            doc.Open();

            PdfContentByte cb = writer.DirectContent;

            // Function to add left-aligned paragraph
            void AddLeftAlignedParagraph(string text, iTextSharp.text.Font font, float x, float y)
            {
                ColumnText ct = new ColumnText(cb);
                ct.SetSimpleColumn(new Phrase(text, font), x, y, x + 500, y + 20, 15, Element.ALIGN_LEFT);
                ct.Go();
            }

            // Function to add centered paragraph
            void AddCenteredParagraph(string text, iTextSharp.text.Font font, float y)
            {
                ColumnText ct = new ColumnText(cb);
                ct.SetSimpleColumn(new Phrase(text, font), doc.PageSize.Width / 2 - 250, y, doc.PageSize.Width / 2 + 250, y + 20, 15, Element.ALIGN_CENTER);
                ct.Go();
            }

            // Drawing the certificate
            float startY = doc.PageSize.Height - 50;
            float startX = 50;

            AddLeftAlignedParagraph("Etablissement : Lycée Technique - Fès", normalFont, startX, startY);
            AddLeftAlignedParagraph("Académie Régionale d'Education et de Formation", normalFont, startX, startY - 15);
            AddLeftAlignedParagraph("Région : Fès / Meknès", normalFont, startX, startY - 30);
            AddLeftAlignedParagraph("Téléphone : 05-35-61-81-25", normalFont, startX, startY - 45);
            AddLeftAlignedParagraph("Direction Provinciale : Mont fleuri 1, Quartier Zohour II, Route Sefrou, Fès - Maroc", normalFont, startX, startY - 60);

            AddCenteredParagraph($"Certificat Scolaire N° : {currentCertificateNumber}", titleFont, startY - 90);

            float startLeftX = startX;
            float contentStartY = startY - 120;
            float contentEndY = 180; // Position for the last content line (increased to reduce spacing)
            int numberOfLines = 13; // Total number of content lines
            float lineSpacing = (contentStartY - contentEndY) / (numberOfLines - 1);

            string[] contentLines = new string[]
            {
        $"Le Directeur du Lycee Technique de Fes certifie que:",
        $"L'élève : {nomEtudiant}",
        $"Nom et Prénom : {nomEtudiant}",
        $"Né(e) à : {lieuNaissance}",
        $"Le : {dateNaissance}",
        $"Numéro National : {chiffreNational}",
        $"Numéro d'inscription : {numInscription}",
        $"A suivi ses études au niveau : {niveauEtude}",
        $"A quitté l'établissement le : {dateDepart}",
        $"Statut de l'élève : {statutEtudiant}",
        $"Langue étrangère : {deuxiemeLangue}",
        $"Remarques : {aideSociale}",
        $"Fait à : Fès le : {DateTime.Now.ToString("yyyy-MM-dd")}",
        "Le Directeur"
            };

            for (int i = 0; i < contentLines.Length; i++)
            {
                AddLeftAlignedParagraph(contentLines[i], normalFont, startLeftX, contentStartY - i * lineSpacing);
            }

            float signatureY = 100;

            AddLeftAlignedParagraph("Signature du Directeur", smallFont, startLeftX, signatureY);
            AddLeftAlignedParagraph("Signature du Responsable", smallFont, startLeftX + 250, signatureY);

            doc.Close();

            MessageBox.Show($"PDF created successfully at {filePath}");
        }

        private static void AddRightToLeftParagraph(string text, Font font, float x, float y, PdfContentByte cb)
        {
            ColumnText ct = new ColumnText(cb);
            ct.RunDirection = PdfWriter.RUN_DIRECTION_RTL;
            ct.SetSimpleColumn(new Phrase(text, font), x, y, x + 500, y + 20, 15, Element.ALIGN_RIGHT);
            ct.Go();
        }
        private void button6_Click_1(object sender, EventArgs e)
        {
            SqlCommand cmd1 = new SqlCommand("SELECT N_inscription, ChiffreNationale, NomArb, Nom, DateNaissance, DateDepart, LieuNaissance, NiveauEtude, StatutEtudiant, AideSociale, DLE , Resultat,Extracteur_points , FROM Ajouter WHERE Nom LIKE @Nom + '%' OR NomArb LIKE @NomArb + '%' OR ChiffreNationale LIKE @ChiffreNationale + '%'", CN);
            cmd1.Parameters.AddWithValue("@Nom", textBox1.Text);
            cmd1.Parameters.AddWithValue("@NomArb", textBox1.Text);
            cmd1.Parameters.AddWithValue("@ChiffreNationale", textBox1.Text); 
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd1;
            DataTable dt = new DataTable();
            dt.Clear();
            da.Fill(dt);
            dataGridView1.DataSource = dt;

        }

        private void button1_Click_2(object sender, EventArgs e)
        {
            if (dataGridView1.Rows.Count == 0)
            {
                MessageBox.Show("Aucune donnée à exporter.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Filter = "Excel files (*.xlsx)|*.xlsx|All files (*.*)|*.*";
            saveFileDialog.FilterIndex = 1;
            saveFileDialog.RestoreDirectory = true;

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (ExcelPackage excelPackage = new ExcelPackage())
                {
                    ExcelWorksheet worksheet = excelPackage.Workbook.Worksheets.Add("Feuille1");
                    for (int i = 0; i < dataGridView1.Columns.Count; i++)
                    {
                        worksheet.Cells[1, i + 1].Value = dataGridView1.Columns[i].HeaderText;
                    }
                    for (int i = 0; i < dataGridView1.Rows.Count; i++)
                    {
                        for (int j = 0; j < dataGridView1.Columns.Count; j++)
                        {
                            worksheet.Cells[i + 2, j + 1].Value = dataGridView1.Rows[i].Cells[j].Value?.ToString();
                        }
                    }

                    FileInfo excelFile = new FileInfo(saveFileDialog.FileName);
                    excelPackage.SaveAs(excelFile);
                }

                MessageBox.Show("Exportation terminée avec succès.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            OpenFileDialog op = new OpenFileDialog();
            op.Filter = "Excel Sheet(*.xlsx)|*.xlsx|All Files(*.*)|*.*";
            if (op.ShowDialog() == DialogResult.OK)
            {
                string filepath = op.FileName;
                {
                    CN.Open();
                    string excelSheet = "NomDeVotreFeuille"; 
                    using (OleDbConnection excelConnection = new OleDbConnection($"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={filepath};Extended Properties='Excel 12.0;HDR=YES;IMEX=1';"))
                    {
                        excelConnection.Open();
                        DataTable dtExcelSchema = excelConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, null);
                        if (dtExcelSchema == null || dtExcelSchema.Rows.Count == 0)
                        {
                            MessageBox.Show("No sheets found in the Excel file.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        excelSheet = dtExcelSchema.Rows[0][2].ToString();
                        OleDbCommand selectCommand = new OleDbCommand($"SELECT * FROM [{excelSheet}]", excelConnection);
                        using (OleDbDataReader reader = selectCommand.ExecuteReader())
                        {
                            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(CN))
                            {
                                bulkCopy.DestinationTableName = "Ajouter";
                                bulkCopy.WriteToServer(reader);
                            }
                        }
                    }

                    string finalQuery = $"SELECT * FROM Ajouter"; 
                    SqlDataAdapter dataAdapter = new SqlDataAdapter(finalQuery, CN);
                    DataTable dataTable = new DataTable();
                    dataAdapter.Fill(dataTable);
                    dataGridView1.DataSource = dataTable;
                    CN.Close();
                }
            }
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void ClearControls()
        {
            txt_nd.Text = "";
            txt_cn.Text = "";
            txt_nom_arab.Text = "";
            txt_ne.Text = "";
            dateTimePicker1.Value = DateTime.Now;
            dateTimePicker2.Value = DateTime.Now;
            txt_ln.Text = "";
            txt_niveaue.Text = "";
            comboBox1.SelectedIndex = -1;
            comboBox3.SelectedIndex = -1;
            comboBox2.SelectedIndex = -1;

            // Masquer le panel contenant les contrôles de saisie
            panel1.Visible = false;

        }

       
        private void btn_ok_Click(object sender, EventArgs e)
        {
                AjouterInformationsALaBaseDeDonnees();
        }
        private void btn_annuler_Click(object sender, EventArgs e)
        {
            panel1.Visible = false;
            this.Show();
        }
        private void AjouterInformationsALaBaseDeDonnees()
        {
            int id_user = GetLastConnectedUserId();

            btn_supprimer.Visible = false;
            btn_supprimer1.Visible = false;
            try
            {
                CN.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Ajouter (N_inscription, ChiffreNationale, NomArb, Nom, DateNaissance, DateDepart, LieuNaissance, NiveauEtude, StatutEtudiant, AideSociale, DLE,Resultat,Extracteur_points) VALUES (@N_inscription, @ChiffreNationale, @NomArb, @Nom, @DateNaissance, @DateDepart, @LieuNaissance, @NiveauEtude, @StatutEtudiant, @AideSociale, @DLE,@Resultat,@Extracteur_points)", CN);
                cmd.Parameters.AddWithValue("@N_inscription", txt_nd.Text);
                cmd.Parameters.AddWithValue("@ChiffreNationale", txt_cn.Text);
                cmd.Parameters.AddWithValue("@NomArb", txt_nom_arab.Text);
                cmd.Parameters.AddWithValue("@Nom", txt_ne.Text);
                cmd.Parameters.AddWithValue("@DateNaissance", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@DateDepart", dateTimePicker2.Value);
                cmd.Parameters.AddWithValue("@LieuNaissance", txt_ln.Text);
                cmd.Parameters.AddWithValue("@NiveauEtude", txt_niveaue.Text);
                cmd.Parameters.AddWithValue("@StatutEtudiant", comboBox1.Text);
                cmd.Parameters.AddWithValue("@AideSociale", comboBox3.Text);
                cmd.Parameters.AddWithValue("@DLE", comboBox2.Text);
                cmd.Parameters.AddWithValue("@Resultat", GetPhoto());
                cmd.Parameters.AddWithValue("@Extracteur_points", GetPhoto1());
                cmd.ExecuteNonQuery(); 
                SqlCommand cmdCreationEturdient = new SqlCommand("INSERT INTO creation_eturdient (id_user, N_inscription) VALUES (@id_user, @N_inscription)", CN);
                cmdCreationEturdient.Parameters.AddWithValue("@id_user", id_user);
                cmdCreationEturdient.Parameters.AddWithValue("@N_inscription", txt_nd.Text);
                cmdCreationEturdient.ExecuteNonQuery();
                MessageBox.Show("Enregistrement ajouté avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                View();
                txt_nd.Text = "";
                txt_cn.Text = "";
                txt_nom_arab.Text = "";
                txt_ne.Text = "";
                txt_ln.Text = "";
                txt_niveaue.Text = "";
                comboBox1.SelectedIndex = -1;
                comboBox3.SelectedIndex = -1;
                comboBox2.SelectedIndex = -1;
                dateTimePicker1.Value = DateTime.Now; 
                dateTimePicker2.Value = DateTime.Now; 
                pic1.Image = null;
                pic2.Image = null;
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Une erreur s'est produite lors de l'ajout de l'enregistrement : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                CN.Close();
            }
        }
        private int GetLastConnectedUserId()
        {
            int lastConnectedUserId = -1;

            try
            {
                CN.Open();
                SqlCommand cmd = new SqlCommand("SELECT TOP 1 id_user FROM log_user ORDER BY date_connexion DESC", CN);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    lastConnectedUserId = Convert.ToInt32(reader["id_user"]);
                }

                reader.Close();
            }
            catch (SqlException ex)
            {
                MessageBox.Show("Une erreur s'est produite lors de la récupération de l'id_user du dernier utilisateur connecté : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                CN.Close();
            }

            return lastConnectedUserId;
        }


        private byte[] GetPhoto()
        {
            using (MemoryStream stream = new MemoryStream())
            {
                pic1.Image.Save(stream, pic1.Image.RawFormat);
                return stream.ToArray();
            }
        }
        private byte[] GetPhoto1()
        {
            using (MemoryStream stream = new MemoryStream())
            {
                pic2.Image.Save(stream, pic2.Image.RawFormat);
                return stream.ToArray();
            }
        }
        private void ModifierInformationsALaBaseDeDonnees()
        {
            btn_supprimer.Visible = true;
            btn_supprimer1.Visible = true;
            SqlCommand cmd2 = new SqlCommand("UPDATE Ajouter SET ChiffreNationale=@ChiffreNationale, NomArb=@NomArb,Nom=@Nom, DateNaissance=@DateNaissance, DateDepart=@DateDepart,LieuNaissance=@LieuNaissance, NiveauEtude=@NiveauEtude, StatutEtudiant=@StatutEtudiant, AideSociale=@AideSociale, DLE=@DLE WHERE N_inscription=@N_inscription", CN);
            cmd2.Parameters.AddWithValue("@N_inscription", txt_nd.Text);
            cmd2.Parameters.AddWithValue("@ChiffreNationale", txt_cn.Text);
            cmd2.Parameters.AddWithValue("@NomArb", txt_nom_arab.Text);
            cmd2.Parameters.AddWithValue("@Nom", txt_ne.Text);
            cmd2.Parameters.AddWithValue("@DateNaissance", dateTimePicker1.Value);
            cmd2.Parameters.AddWithValue("@DateDepart", dateTimePicker2.Value);
            cmd2.Parameters.AddWithValue("@LieuNaissance", txt_ln.Text);
            cmd2.Parameters.AddWithValue("@NiveauEtude", txt_niveaue.Text);
            cmd2.Parameters.AddWithValue("@StatutEtudiant", comboBox1.Text);
            cmd2.Parameters.AddWithValue("@AideSociale", comboBox3.Text);
            cmd2.Parameters.AddWithValue("@DLE", comboBox2.Text);
            cmd2.Parameters.AddWithValue("@Resultat", GetPhoto());
            cmd2.Parameters.AddWithValue("@Extracteur_points", GetPhoto1());
            try
            {
                CN.Open();
                cmd2.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                CN.Close();
            }

            View();
        }

        private void btn_mod_Click(object sender, EventArgs e)
        {
            ModifierInformationsALaBaseDeDonnees();
            ClearControls();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btn_importer_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if(openFileDialog.ShowDialog()==DialogResult.OK)
            {
                pic1.Image = new Bitmap(openFileDialog.FileName);
            }
        }

        private void btn_importer1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pic2.Image = new Bitmap(openFileDialog.FileName);
            }
        }

        private void btn_supprimer_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    string N_inscription = dataGridView1.SelectedRows[0].Cells["N_inscription"].Value.ToString();

                    CN.Open();

                    SqlCommand cmdDelete = new SqlCommand("UPDATE Ajouter SET Resultat = NULL WHERE N_inscription = @N_inscription", CN);
                    cmdDelete.Parameters.AddWithValue("@N_inscription", N_inscription);

                    int rowsAffected = cmdDelete.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Suppression de la photo réussie.");

                        pic1.Image = null;
                       
                    }
                    else
                    {
                        MessageBox.Show("Aucune photo n'a été supprimée.");
                    }
                }
                else
                {
                    MessageBox.Show("Veuillez sélectionner une ligne pour supprimer la photo.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la suppression de la photo : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                CN.Close(); 
            }
        }





        private void btn_supprimer1_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    string N_inscription = dataGridView1.SelectedRows[0].Cells["N_inscription"].Value.ToString();

                    CN.Open();
                    SqlCommand cmdDelete = new SqlCommand("UPDATE Ajouter SET Extracteur_points = NULL WHERE N_inscription = @N_inscription", CN);
                    cmdDelete.Parameters.AddWithValue("@N_inscription", N_inscription);

                    int rowsAffected = cmdDelete.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Suppression de la photo réussie.");
                        pic2.Image = null;

                    }
                    else
                    {
                        MessageBox.Show("Aucune photo n'a été supprimée.");
                    }
                }
                else
                {
                    MessageBox.Show("Veuillez sélectionner une ligne pour supprimer la photo.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la suppression de la photo : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                CN.Close();
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e){}
        private void btn_valider_Click_2(object sender, EventArgs e)
        {
            ClearControls();
            panel1.Visible = true;
        }

        private void btn_modifier_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
                txt_nd.Text = selectedRow.Cells["N°inscription"].Value.ToString();
                txt_cn.Text = selectedRow.Cells["Massar"].Value.ToString();
                txt_nom_arab.Text = selectedRow.Cells["Nom Arabe"].Value.ToString();
                txt_ne.Text = selectedRow.Cells["Nom Francais"].Value.ToString();
                if (!Convert.IsDBNull(selectedRow.Cells["Date Naissance"].Value))
                {
                    dateTimePicker1.Value = (DateTime)selectedRow.Cells["Date Naissance"].Value;
                }
                if (!Convert.IsDBNull(selectedRow.Cells["Date Depart"].Value))
                {
                    dateTimePicker2.Value = (DateTime)selectedRow.Cells["Date Depart"].Value;
                }

                txt_ln.Text = selectedRow.Cells["Lieu Naissance"].Value.ToString();
                txt_niveaue.Text = selectedRow.Cells["Niveau Etude"].Value.ToString();
                comboBox1.Text = selectedRow.Cells["Statut d'etudient"].Value.ToString();
                comboBox3.Text = selectedRow.Cells["Aide Sociale"].Value.ToString();
                comboBox2.Text = selectedRow.Cells["Deuxième langue"].Value.ToString();
                if (!Convert.IsDBNull(selectedRow.Cells["Resultat"].Value))
                {
                    byte[] image1Bytes = (byte[])selectedRow.Cells["Resultat"].Value;
                    pic1.Image = ByteArrayToImage(image1Bytes);
                }

                if (!Convert.IsDBNull(selectedRow.Cells["Extracteur_points"].Value))
                {
                    byte[] image2Bytes = (byte[])selectedRow.Cells["Extracteur_points"].Value;
                    pic2.Image = ByteArrayToImage(image2Bytes);
                }
                panel1.Visible = true;
                btn_supprimer.Visible = true;
                btn_supprimer1.Visible = true;
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une ligne à modifier.", "Aucune ligne sélectionnée", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private Image ByteArrayToImage(byte[] image1Bytes)
        {
            throw new NotImplementedException();
        }

        private void button5_Click_2(object sender, EventArgs e) // BTN Supprimer
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Voulez-vous vraiment supprimer les enregistrements sélectionnés ?", "Confirmation de suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    foreach (DataGridViewRow row in dataGridView1.SelectedRows)
                    {
                        int N_inscription = Convert.ToInt32(row.Cells["N°inscription"].Value);

                        try
                        {
                            CN.Open();

                            // Supprimer les enregistrements dans creation_eturdient
                            SqlCommand cmd1 = new SqlCommand("DELETE FROM creation_eturdient WHERE N_inscription = @N_inscription", CN);
                            cmd1.Parameters.AddWithValue("@N_inscription", N_inscription);
                            cmd1.ExecuteNonQuery();

                            // Supprimer l'enregistrement dans Ajouter
                            SqlCommand cmd2 = new SqlCommand("DELETE FROM Ajouter WHERE N_inscription = @N_inscription", CN);
                            cmd2.Parameters.AddWithValue("@N_inscription", N_inscription);
                            cmd2.ExecuteNonQuery();

                            CN.Close();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Une erreur s'est produite : " + ex.Message);
                            CN.Close();
                        }
                    }
                    View(); // Met à jour l'affichage après la suppression
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner au moins une ligne à supprimer.", "Aucune ligne sélectionnée", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }
    }

}