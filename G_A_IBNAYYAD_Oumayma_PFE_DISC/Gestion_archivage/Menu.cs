using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_archivage
{
    public partial class Menu : Form
    {
        private int childFormNumber = 0;

        public Menu()
        {
            InitializeComponent();
        }

        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Fenêtre " + childFormNumber++;
            childForm.Show();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Fichiers texte (*.txt)|*.txt|Tous les fichiers (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Fichiers texte (*.txt)|*.txt|Tous les fichiers (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            toolStrip.Visible = toolBarToolStripMenuItem.Checked;
        }

        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            statusStrip.Visible = statusBarToolStripMenuItem.Checked;
        }

        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void toolStripSeparator3_Click(object sender, EventArgs e)
        {

        }

        private void nToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MenuForm form3 = new MenuForm();
            form3.Show();
            Ajouter_des_utilisateurs form1 = new Ajouter_des_utilisateurs();

            form1.Close();
            MesAjouts form = new MesAjouts();
            form.Close();

        }

        private void ajouterDesUtilisateurToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            Ajouter_des_utilisateurs form1 = new Ajouter_des_utilisateurs();

            form1.Show();
            MenuForm form3 = new MenuForm();
            form3.Close();
           
            MesAjouts form = new MesAjouts();
            form.Close();

        }

        private void Menu_Load(object sender, EventArgs e)
        {
            this.StartPosition = FormStartPosition.CenterScreen;
            // Définir la taille de la fenêtre
            this.Width = 1360; // Largeur
            this.Height =730; // Hauteur
        }


        private void mesAjoutsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MesAjouts form = new MesAjouts();
            form.Show();
            MenuForm form3 = new MenuForm();
            form3.Close();
            Ajouter_des_utilisateurs form1 = new Ajouter_des_utilisateurs();

            form1.Close();
           


        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }

        private void dossierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Dossier formD = new Dossier();
            formD.Show();
        }

        private void bulletinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Bulletin formB = new Bulletin();
            formB.Show();
        }
    }
}
