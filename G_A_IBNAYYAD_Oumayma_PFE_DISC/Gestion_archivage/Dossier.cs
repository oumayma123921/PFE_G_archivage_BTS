using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_archivage
{
    public partial class Dossier : Form
    {
        public Dossier()
        {
            InitializeComponent();
        }
        SqlConnection CN = new SqlConnection(@"Data Source=PC-IBNAYYAD;Initial Catalog=Gs_archivage;Integrated Security=True");

        private void btn_ajouter_Click(object sender, EventArgs e)
        {
            try
            {
                // Ouvrir la connexion à la base de données
                CN.Open();

                // Commande SQL pour l'insertion des données dans la table Dossier
                SqlCommand cmd = new SqlCommand("INSERT INTO Dossier (NumD,N_inscription, Filiere, Annee) VALUES (@NumD,@N_inscription, @Filiere, @Annee )", CN);

                // Paramètres
                cmd.Parameters.AddWithValue("@NumD", txt_numD.Text);
                cmd.Parameters.AddWithValue("@N_inscription", txt_numI.Text);
                cmd.Parameters.AddWithValue("@Filiere", txt_Fil.Text);
                cmd.Parameters.AddWithValue("@Annee", txt_annee.Text);

                // Exécution de la commande
                cmd.ExecuteNonQuery();

                // Fermer la connexion
                CN.Close();

                // Mettre à jour la DataGridView
                AfficherDonneesDansDataGridView();
                ClearControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'ajout : " + ex.Message);
            }
            finally
            {
                // Fermer la connexion même en cas d'exception
                if (CN.State == System.Data.ConnectionState.Open)
                {
                    CN.Close();
                }
            }
        }
        private void AfficherDonneesDansDataGridView()
        {
            try
            {
                // Sélectionner les données spécifiques de la table Dossier avec jointure sur la table Ajouter
                SqlDataAdapter adapter = new SqlDataAdapter("SELECT D.NumD AS [Numero dossier]," +
                " D.N_inscription AS [Numero d'inscription], A.ChiffreNationale AS [Massar]," +
                " A.NomArb AS [Nom Arabe], A.Nom AS [Nom en francais], D.Filiere AS [Filiere]," + " D.Annee AS [Annee]" +
                " FROM Dossier D INNER JOIN Ajouter A ON D.N_inscription = A.N_inscription ORDER BY D.NumD, D.N_inscription", CN); System.Data.DataTable table = new System.Data.DataTable();
                adapter.Fill(table);

                // Afficher les données dans la DataGridView
                DGV_dossier.DataSource = table;

                // Renommer les colonnes dans le DataGridView
                DGV_dossier.Columns["Numero dossier"].HeaderText = "Numero dossier";
                DGV_dossier.Columns["Numero d'inscription"].HeaderText = "Numero d'inscription";
                DGV_dossier.Columns["Massar"].HeaderText = "Massar";
                DGV_dossier.Columns["Nom Arabe"].HeaderText = "Nom Arabe";
                DGV_dossier.Columns["Nom en francais"].HeaderText = "Nom en francais";
                DGV_dossier.Columns["Annee"].HeaderText = "Annee";
                DGV_dossier.Columns["Filiere"].HeaderText = "Filiere";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'affichage des données : " + ex.Message);
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void btn_ajouter_dossier_Click(object sender, EventArgs e)
        {
            panel_ajout_dossier.Visible = true;
        }

        private void btn_fermer_Click(object sender, EventArgs e)
        {
            txt_numD.Text = "";
            txt_numI.Text = "";
            txt_Fil.Text = "";
            txt_annee.Text = "";

            panel_ajout_dossier.Visible = false;
        }

        private void Dossier_Load_1(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            panel_ajout_dossier.Visible = false;
            AfficherDonneesDansDataGridView();
        }

        private void btn_rech_Click(object sender, EventArgs e)
        {
            try
            {
                string searchTerm = txt_inscrio.Text.Trim(); // Récupérer le terme de recherche depuis le contrôle TextBox

                // Construire la requête SQL pour la recherche
                string query = "SELECT D.NumD AS [Numero dossier]," +
                            " D.N_inscription AS [Numero d'inscription], A.ChiffreNationale AS [Massar]," +
                            " A.NomArb AS [Nom Arabe], A.Nom AS [Nom en francais], D.Filiere AS [Filiere]," +
                            " D.Annee AS [Annee]" +
                            " FROM Dossier D INNER JOIN Ajouter A ON D.N_inscription = A.N_inscription" +
                            " WHERE D.NumD LIKE '%" + searchTerm + "%'" + // Recherche par numéro de dossier
                            " OR D.N_inscription LIKE '%" + searchTerm + "%'" + // Recherche par numéro d'inscription
                            " OR A.Nom LIKE '%" + searchTerm + "%'"; // Recherche par nom de l'étudiant

                // Créer un adaptateur de données avec la requête SQL
                SqlDataAdapter adapter = new SqlDataAdapter(query, CN);

                // Remplir un DataTable avec les données résultantes de la requête
                DataTable table = new DataTable();
                adapter.Fill(table);

                // Afficher les données dans le DataGridView
                DGV_dossier.DataSource = table;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la recherche : " + ex.Message);
            }
        }

        private void btn_mod_Click(object sender, EventArgs e)
        {
            ModifierInformationsDossier();
            ClearControls();
        }

        private void ClearControls()
        {
            txt_numD.Text = "";
            txt_numI.Text = "";
            txt_Fil.Text = "";
            txt_annee.Text = "";
        }

        private void ModifierInformationsDossier()
        {
            try
            {
                if (DGV_dossier.SelectedRows.Count > 0)
                {
                    // Récupérer la ligne sélectionnée
                    DataGridViewRow selectedRow = DGV_dossier.SelectedRows[0];

                    // Récupérer les nouvelles valeurs à partir des contrôles de saisie
                    string numDossier = txt_numD.Text;
                    int nInscription = Convert.ToInt32(selectedRow.Cells["Numero d'inscription"].Value); // Utiliser la valeur actuelle de la ligne sélectionnée
                    string filiere = txt_Fil.Text;
                    string annee = txt_annee.Text;

                    // Mettre à jour les valeurs dans la base de données
                    SqlCommand cmd = new SqlCommand("UPDATE Dossier SET NumD = @NumD, Filiere = @Filiere, Annee = @Annee WHERE N_inscription = @N_inscription", CN);
                    cmd.Parameters.AddWithValue("@NumD", numDossier);
                    cmd.Parameters.AddWithValue("@N_inscription", nInscription);
                    cmd.Parameters.AddWithValue("@Filiere", filiere);
                    cmd.Parameters.AddWithValue("@Annee", annee);
                    CN.Open();
                    cmd.ExecuteNonQuery();
                    CN.Close();

                    // Rafraîchir le DataGridView pour refléter les modifications
                    AfficherDonneesDansDataGridView();
                }
                else
                {
                    MessageBox.Show("Veuillez sélectionner une ligne à modifier.", "Aucune ligne sélectionnée", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la modification : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (DGV_dossier.SelectedRows.Count > 0)
            {
                // Récupérer la première ligne sélectionnée
                DataGridViewRow selectedRow = DGV_dossier.SelectedRows[0];

                // Remplir les zones de texte avec les valeurs de la ligne sélectionnée
                txt_numD.Text = selectedRow.Cells["Numero dossier"].Value.ToString();
                txt_numI.Text = selectedRow.Cells["Numero d'inscription"].Value.ToString();
                txt_Fil.Text = selectedRow.Cells["Filiere"].Value.ToString();
                txt_annee.Text = selectedRow.Cells["Annee"].Value.ToString();

                // Afficher le panneau
                panel_ajout_dossier.Visible = true;
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une ligne dans le DataGridView.", "Aucune ligne sélectionnée", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btn_supp_Click(object sender, EventArgs e)
        {
            if (DGV_dossier.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Voulez-vous vraiment supprimer les enregistrements sélectionnés ?", "Confirmation de suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    foreach (DataGridViewRow row in DGV_dossier.SelectedRows)
                    {
                        int N_inscription = Convert.ToInt32(row.Cells["Numero d'inscription"].Value);
                        SqlCommand cmd = new SqlCommand("DELETE FROM Dossier WHERE N_inscription = @N_inscription", CN);
                        cmd.Parameters.AddWithValue("@N_inscription", N_inscription);
                        CN.Open();
                        cmd.ExecuteNonQuery();
                        CN.Close();
                    }
                    AfficherDonneesDansDataGridView(); // Rafraîchir l'affichage après la suppression
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner au moins une ligne à supprimer.", "Aucune ligne sélectionnée", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void txt_numD_TextChanged(object sender, EventArgs e)
        {
            if (txt_numD.Focused) // To ensure this logic only runs when user changes text, not programmatically
            {
                int studentCount = GetStudentCountForCurrentYear();
                string dossierNumber = GenerateDossierNumber(studentCount);
                txt_numD.Text = dossierNumber;
            }
        }

        private int GetStudentCountForCurrentYear()
        {
            int currentYear = DateTime.Now.Year;
            int studentCount = 0;

            try
            {
                CN.Open();
                string query = "SELECT COUNT(*) FROM Dossier WHERE Annee = @Year";
                using (SqlCommand command = new SqlCommand(query, CN))
                {
                    command.Parameters.AddWithValue("@Year", currentYear);
                    studentCount = (int)command.ExecuteScalar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching student count: " + ex.Message);
            }
            finally
            {
                CN.Close();
            }

            return studentCount;
        }

        private string GenerateDossierNumber(int studentCount)
        {
            int currentYear = DateTime.Now.Year;
            return $"{currentYear}-{studentCount + 1:D5}"; // Format: YYYY-00001
        }

    }
}