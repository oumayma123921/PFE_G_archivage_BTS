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


namespace Gestion_archivage
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        SqlConnection cn = new SqlConnection(@"Data Source=PC-IBNAYYAD;Initial Catalog=Gs_archivage;Integrated Security=True");

        private void BTN_ok_Click(object sender, EventArgs e)
        {
            try
            {
                string email = txt_email.Text;
                string mdp = txt_mdp.Text;

                // Commande SQL pour récupérer les informations de l'utilisateur
                SqlCommand cmd = new SqlCommand("SELECT id_user, email, mdp, permission FROM login WHERE email = @Email AND mdp = @Password", cn);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", mdp);

                cn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    reader.Read();
                    int id_user = Convert.ToInt32(reader["id_user"]); // Obtenez l'id_user de l'utilisateur connecté
                    string permission = reader["permission"].ToString(); // Obtenez la permission de l'utilisateur connecté

                    // Fermez le DataReader avant d'exécuter une autre commande SQL
                    reader.Close();

                    // Commande SQL pour insérer les informations de connexion
                    SqlCommand insertCmd = new SqlCommand("INSERT INTO log_user (id_user, date_connexion, permission) VALUES (@IdUser, GETDATE(), @Permission)", cn);
                    insertCmd.Parameters.AddWithValue("@IdUser", id_user);
                    insertCmd.Parameters.AddWithValue("@Permission", permission);
                    insertCmd.ExecuteNonQuery();

                    // Affichez le formulaire approprié en fonction de la permission de l'utilisateur
                    if (permission == "Directeur")
                    {
                        // Directeur's menu form
                        Menu form2 = new Menu();
                        form2.Show();
                    }
                    else if (permission == "Utilisateur")
                    {
                        // Utilisateur's menu form
                        Menu_U form3 = new Menu_U();
                        form3.Show();
                    }
                    else
                    {
                        MessageBox.Show("Unknown permission", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }

                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid login details", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_email.Clear();
                    txt_mdp.Clear();
                    txt_email.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                cn.Close();
            }
        }





        private void BTN_Annuler_Click(object sender, EventArgs e)
        {
            txt_email.Clear();
            txt_mdp.Clear();
            txt_email.Focus();
     
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            
        }
    }
  
}

