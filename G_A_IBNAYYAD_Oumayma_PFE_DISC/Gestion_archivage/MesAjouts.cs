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
    public partial class MesAjouts : Form
    {
        public MesAjouts()
        {
            InitializeComponent();
        }
        SqlConnection CN = new SqlConnection(@"Data Source=PC-IBNAYYAD;Initial Catalog=Gs_archivage;Integrated Security=True");
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }
        private void  View2()
        {
                try
                {
                    // Récupérer l'id_user du dernier utilisateur connecté
                    int id_user = GetLastConnectedUserId();

                    if (id_user != -1) // Vérifier si un utilisateur est connecté
                    {
                        CN.Open();

                        // Sélectionner les informations des étudiants ajoutés par l'utilisateur connecté à partir de la table Ajouter
                        SqlCommand cmd1 = new SqlCommand("SELECT A.* FROM Ajouter A INNER JOIN creation_eturdient C ON A.N_inscription = C.N_inscription WHERE C.id_user = @IdUser ORDER BY C.datecreation", CN);
                        cmd1.Parameters.AddWithValue("@IdUser", id_user);

                        SqlDataAdapter da = new SqlDataAdapter(cmd1);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                    else
                    {
                        MessageBox.Show("Aucun utilisateur connecté trouvé.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Une erreur s'est produite lors de la récupération des données : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                finally
                {
                    CN.Close();
                }
            }


            private int GetLastConnectedUserId()
        {
            int lastConnectedUserId = -1; // Valeur par défaut si aucun utilisateur n'est trouvé

            try
            {
                CN.Open();

                // Requête SQL pour sélectionner le dernier enregistrement inséré dans la table log_user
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

        private void lesAjout(int id)
        {
            //SqlCommand cmd = new SqlCommand("select * from Ajouter a inner join login l where l.id_user ")
        }

        private void MesAjouts_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            View2();
        }
    }
}
