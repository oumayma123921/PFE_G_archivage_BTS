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
using System.IO;

namespace Gestion_archivage
{
    public partial class Ajouter_des_utilisateurs : Form
    {
        public Ajouter_des_utilisateurs()
        {
            InitializeComponent();
        }
        SqlConnection CN = new SqlConnection(@"Data Source=PC-IBNAYYAD;Initial Catalog=Gs_archivage;Integrated Security=True");

        private void View()
        {
            SqlCommand cmd1 = new SqlCommand("SELECT id_user as [ID], email as [Email], mdp as [Mot de passe], permission as [Permission], Imageutilisateur as [Image d'utilisateur] FROM login", CN);
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd1;
            DataTable dt = new DataTable();
            dt.Clear();
            da.Fill(dt);
            dataGridView1.DataSource = dt;


        }

        private void Ajouter_des_utilisateurs_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            panel_utilisateur.Visible = false;
            View();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Vérifiez si la cellule cliquée est une cellule contenant des données d'image
            if (e.ColumnIndex >= 0 && dataGridView1.Columns[e.ColumnIndex] is DataGridViewImageColumn && e.RowIndex >= 0)
            {
                // Récupérez les informations de l'utilisateur à partir de la ligne sélectionnée
                string userName = dataGridView1.Rows[e.RowIndex].Cells[1].Value.ToString();
                byte[] imageData = (byte[])dataGridView1.Rows[e.RowIndex].Cells[4].Value;

                // Afficher le nom de l'utilisateur et son image dans un MessageBox
                MessageBox.Show($"Email de l'utilisateur : {userName}");
                using (MemoryStream ms = new MemoryStream(imageData))
                {
                    Image img = Image.FromStream(ms);
                    // Affichez l'image dans une nouvelle fenêtre ou dans un PictureBox selon vos besoins
                    Form imageForm = new Form();
                    PictureBox pictureBox = new PictureBox();
                    pictureBox.Dock = DockStyle.Fill;
                    pictureBox.Image = img;
                    imageForm.Controls.Add(pictureBox);
                    imageForm.ShowDialog();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
        }


        private void button3_Click(object sender, EventArgs e)
        {
           
        }

        private void Txt_id_TextChanged(object sender, EventArgs e)
        { }



        

        private void cmb_Permission_SelectedIndexChanged(object sender, EventArgs e)
        {
            CN.Open();
            CN.Close();
        }
        private byte[] GetPhoto()
        {
            // Vérifier si pic_utilisateur.Image est null
            if (pic_utilisateur.Image == null)
            {
                // Si l'image est null, retourner un tableau de bytes vide
                return new byte[0];
            }

            // Si l'image n'est pas null, la sauvegarder dans un MemoryStream
            using (MemoryStream stream = new MemoryStream())
            {
                pic_utilisateur.Image.Save(stream, pic_utilisateur.Image.RawFormat);
                // Retourner les données de l'image sous forme de tableau de bytes
                return stream.ToArray();
            }
        }

        public string DernierCode()
        {
            string dernierIdUtilisateur = "1"; // Par défaut, si aucun utilisateur n'est trouvé

            CN.Open();

            SqlCommand cmd = new SqlCommand("SELECT MAX(id_user) FROM login", CN);

            object result = cmd.ExecuteScalar();

            if (result != null && result != DBNull.Value)
            {
                int dernierId = Convert.ToInt32(result) + 1;
                // Si un utilisateur est trouvé, incrémenter son ID
                dernierIdUtilisateur = dernierId.ToString();
            }

            CN.Close();

            return dernierIdUtilisateur;
        }


        private void button4_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Txt_email.Text) || string.IsNullOrWhiteSpace(Txt_MDP.Text) || string.IsNullOrWhiteSpace(cmb_Permission.Text))
                {
                    MessageBox.Show("Veuillez remplir tous les champs.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                CN.Open();

                SqlCommand Cmd2 = new SqlCommand("INSERT INTO login (id_user,email, mdp, permission, Imageutilisateur) VALUES (@id_user,@email, @mdp, @permission, @Imageutilisateur)", CN);
                Cmd2.Parameters.AddWithValue("@id_user", Txt_id.Text);
                Cmd2.Parameters.AddWithValue("@email", Txt_email.Text);
                Cmd2.Parameters.AddWithValue("@mdp", Txt_MDP.Text);
                Cmd2.Parameters.AddWithValue("@permission", cmb_Permission.Text);
                Cmd2.Parameters.AddWithValue("@Imageutilisateur", GetPhoto());
                Cmd2.ExecuteNonQuery();

                MessageBox.Show("Utilisateur ajouté avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                panel_utilisateur.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur s'est produite : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (CN.State == ConnectionState.Open)
                {
                    CN.Close();
                }
                View();
            }
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            Txt_id.Text = DernierCode();
            Txt_email.Text = "";
            Txt_MDP.Text = "";
            cmb_Permission.Text = "";
            pic_utilisateur.Image = null;
            panel_utilisateur.Visible = true;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            try
            {
                CN.Open();

                SqlCommand cmd = new SqlCommand("UPDATE login SET email = @email, mdp = @mdp , Imageutilisateur= @Imageutilisateur WHERE id_user = @id_user", CN);
                {
                    // Ajouter les paramètres avec les valeurs des TextBox
                    cmd.Parameters.AddWithValue("@id_user", Txt_id.Text);
                    cmd.Parameters.AddWithValue("@email", Txt_email.Text);
                    cmd.Parameters.AddWithValue("@mdp", Txt_MDP.Text);

                    // Récupérer les données de l'image depuis le PictureBox
                    byte[] imageData = null;
                    if (pic_utilisateur.Image != null)
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            pic_utilisateur.Image.Save(ms, pic_utilisateur.Image.RawFormat);
                            imageData = ms.ToArray();
                        }
                    }
                    // Utiliser DBNull.Value si imageData est null
                    cmd.Parameters.AddWithValue("@Imageutilisateur", (object)imageData ?? DBNull.Value);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Utilisateur modifié avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        panel_utilisateur.Visible = false;
                        // Recharger les données dans le DataGridView après la modification
                        View();
                    }
                    else
                    {
                        MessageBox.Show("Aucun utilisateur n'a été modifié.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur s'est produite : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                // Fermez la connexion ici après avoir terminé toutes les opérations
                CN.Close();
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            // Vérifiez si une ligne est sélectionnée dans le DataGridView
            if (dataGridView1.SelectedRows.Count > 0)
            {
                // Récupérez la première ligne sélectionnée
                DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];

                // Remplissez les valeurs de la ligne sélectionnée dans les TextBox
                Txt_id.Text = selectedRow.Cells[0].Value.ToString();
                Txt_email.Text = selectedRow.Cells[1].Value.ToString();
                Txt_MDP.Text = selectedRow.Cells[2].Value.ToString();

                // Remplir la ComboBox avec la valeur de la cellule sélectionnée
                string permissionValue = selectedRow.Cells[3].Value.ToString();
                cmb_Permission.SelectedItem = permissionValue;

                // Affichez le panel
                panel_utilisateur.Visible = true;
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une ligne dans le DataGridView.");
            }
        }




        private void button3_Click_1(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    int userId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id_user"].Value); // Assurez-vous que la colonne contenant l'ID de l'utilisateur est correctement spécifiée ici

                    CN.Open();

                    using (SqlCommand cmd = new SqlCommand("DELETE FROM login WHERE id_user = @id_user", CN))
                    {
                        cmd.Parameters.AddWithValue("@id_user", userId);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Utilisateur supprimé avec succès.", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Aucun utilisateur n'a été supprimé.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Veuillez sélectionner un utilisateur à supprimer.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Une erreur s'est produite : {ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (CN.State == ConnectionState.Open)
                {
                    CN.Close();
                }
                View();
            }
        }


        private void Txt_email_TextChanged(object sender, EventArgs e)
        {

        }

        private void Txt_MDP_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btn_importer_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pic_utilisateur.Image = new Bitmap(openFileDialog.FileName);
            }
        }

        private void btn_supprimer_Click(object sender, EventArgs e)
        {
            try
            {
                // Assurez-vous qu'une ligne est sélectionnée dans le DataGridView
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    // Récupérer l'identifiant unique (N_inscription) de la ligne sélectionnée
                    string id_user = dataGridView1.SelectedRows[0].Cells["Image d'utilisateur"].Value.ToString();

                    CN.Open();

                    // Supprimer la photo existante en affectant NULL à la colonne "Resultat"
                    SqlCommand cmdDelete = new SqlCommand("UPDATE login SET Imageutilisateur = NULL WHERE id_user = @id_user", CN);
                    cmdDelete.Parameters.AddWithValue("@id_user", id_user);

                    int rowsAffected = cmdDelete.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Suppression de la photo réussie.");

                        // Vider pic1.Image
                        pic_utilisateur.Image = null;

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
                if (CN.State == ConnectionState.Open)
                {
                    CN.Close();
                } // Assurez-vous de fermer la connexion après usage
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Txt_id.Text = "";
            Txt_email.Text = "";
            Txt_MDP.Text = "";
            cmb_Permission.Text = "";
            pic_utilisateur.Image = null;
            panel_utilisateur.Visible = false;
        }
    }
}

