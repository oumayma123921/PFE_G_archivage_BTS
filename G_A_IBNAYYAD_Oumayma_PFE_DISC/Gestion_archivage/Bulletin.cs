using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using iTextSharp.text;
using iTextSharp.text.pdf;
using DocumentFormat.OpenXml.Spreadsheet;
using Image = iTextSharp.text.Image;
using System.Reflection;

namespace Gestion_archivage
{
    public partial class Bulletin : Form
    {
        public Bulletin()
        {
            InitializeComponent();
        }

        private void Bulletin_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            GenererPDF();
        }

        public void GenererPDF()
        {
            // Récupérer les données saisies
            string nom_etudient = txt_nomEtudient.Text;
            string filiere = cmd_filiere.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(nom_etudient) || string.IsNullOrEmpty(filiere))
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            string[] matieres = {
        "Langue Arabe", "Langue Française", "Langue Anglaise", "Techniques de communication",
        "Mathématiques", "Développement d'applications informatiques",
        "Conception d'applications informatiques", "Projet de Fin d'Études", "Stage"
    };

            double[] ccNotes = new double[matieres.Length];
            double[] examenNotes = new double[matieres.Length];
            double pfeNote = 0;
            double stage1Note = 0;
            double stage2Note = 0;

            // Récupération des notes CC
            try
            {
                ccNotes[0] = Convert.ToDouble(c_arabe.Text);
                ccNotes[1] = Convert.ToDouble(c_francais.Text);
                ccNotes[2] = Convert.ToDouble(c_anglais.Text);
                ccNotes[3] = Convert.ToDouble(c_CP.Text);
                ccNotes[4] = Convert.ToDouble(c_math.Text);
                ccNotes[5] = Convert.ToDouble(c_DAI.Text);
                ccNotes[6] = Convert.ToDouble(c_CAI.Text);
                // Notes CC pour PFE et Stage sont nulles
                ccNotes[7] = 0;
                ccNotes[8] = 0;
            }
            catch (FormatException)
            {
                MessageBox.Show("Veuillez entrer des notes valides pour les CC.");
                return;
            }

            // Récupération des notes d'examen et des autres notes (PFE et Stage)
            try
            {
                examenNotes[0] = Convert.ToDouble(E_arabe.Text);
                examenNotes[1] = Convert.ToDouble(E_francais.Text);
                examenNotes[2] = Convert.ToDouble(E_angalais.Text);
                examenNotes[3] = Convert.ToDouble(E_CP.Text);
                examenNotes[4] = Convert.ToDouble(E_math.Text);
                examenNotes[5] = Convert.ToDouble(E_DAI.Text);
                examenNotes[6] = Convert.ToDouble(E_CAI.Text);
                // Pour PFE et Stage, on utilise les notes combinées
                pfeNote = Convert.ToDouble(PFE.Text);
                stage1Note = Convert.ToDouble(txt_stage1.Text);
                stage2Note = Convert.ToDouble(txt_stage2.Text);
                examenNotes[7] = pfeNote;
                examenNotes[8] = (stage1Note + stage2Note) / 2;
            }
            catch (FormatException)
            {
                MessageBox.Show("Veuillez entrer des notes valides pour les examens et autres notes.");
                return;
            }

            // Calculer les moyennes
            double[] moyennes = new double[matieres.Length];
            for (int i = 0; i < 7; i++)
            {
                moyennes[i] = (ccNotes[i] * 0.25) + (examenNotes[i] * 0.75);
            }
            // Pour PFE et Stage, on applique une pondération différente
            moyennes[7] = pfeNote;
            moyennes[8] = (stage1Note + stage2Note) / 2;

            double moyenneGenerale = CalculerMoyenneGenerale(moyennes);

            // Générer le PDF
            string outFile = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Bulletin.pdf");
            Document doc = new Document();
            PdfWriter.GetInstance(doc, new FileStream(outFile, FileMode.Create));
            doc.Open();

            // Ajouter le logo
            string logoPath = Path.Combine("Documents", "logo.jpg");

            if (File.Exists(logoPath))
            {
                Image logo = Image.GetInstance(logoPath);
                logo.ScalePercent(24f);
                logo.Alignment = Element.ALIGN_CENTER;
                doc.Add(logo);
            }
            else
            {
                MessageBox.Show("Le fichier logo est introuvable.");
            }

            // Ajouter le titre
            var titleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 20);
            var subTitleFont = FontFactory.GetFont(FontFactory.HELVETICA_BOLD, 12);
            var normalFont = FontFactory.GetFont(FontFactory.HELVETICA, 10);

            doc.Add(new Paragraph("Relevé de Notes", titleFont) { Alignment = Element.ALIGN_CENTER });
            doc.Add(new Paragraph($"Nom de l'étudiant: {nom_etudient}", normalFont));
            doc.Add(new Paragraph($"Filière: {filiere}", normalFont));
            doc.Add(new Paragraph("\n"));

            // Ajouter les notes
            PdfPTable table = new PdfPTable(4);
            table.WidthPercentage = 100;
            table.SetWidths(new float[] { 4, 2, 2, 2 });

            // Ajouter les en-têtes de colonne
            PdfPCell cell = new PdfPCell(new Phrase("Matière", subTitleFont))
            {
                BackgroundColor = BaseColor.BLUE,
                FixedHeight = 30f // Hauteur de la cellule en points
            };
            table.AddCell(cell);

            cell = new PdfPCell(new Phrase("CC (25%)", subTitleFont))
            {
                BackgroundColor = BaseColor.BLUE,
                FixedHeight = 30f
            };
            table.AddCell(cell);

            cell = new PdfPCell(new Phrase("EX (75%)", subTitleFont))
            {
                BackgroundColor = BaseColor.BLUE,
                FixedHeight = 30f
            };
            table.AddCell(cell);

            cell = new PdfPCell(new Phrase("Moyenne", subTitleFont))
            {
                BackgroundColor = BaseColor.BLUE,
                FixedHeight = 30f
            };
            table.AddCell(cell);

            // Ajouter les données des matières
            for (int i = 0; i < matieres.Length; i++)
            {
                PdfPCell matiereCell = new PdfPCell(new Phrase(matieres[i], normalFont))
                {
                    FixedHeight = 30f // Hauteur de la cellule en points
                };
                table.AddCell(matiereCell);

                PdfPCell ccCell = new PdfPCell(new Phrase(ccNotes[i].ToString(), normalFont))
                {
                    FixedHeight = 30f
                };
                table.AddCell(ccCell);

                PdfPCell examenCell = new PdfPCell(new Phrase(examenNotes[i].ToString(), normalFont))
                {
                    FixedHeight = 30f
                };
                table.AddCell(examenCell);

                PdfPCell moyenneCell = new PdfPCell(new Phrase(moyennes[i].ToString("F2"), normalFont))
                {
                    FixedHeight = 30f
                };
                table.AddCell(moyenneCell);
            }

            // Ajouter la moyenne générale avec une couleur de fond gris
            cell = new PdfPCell(new Phrase("Moyenne Générale", subTitleFont))
            {
                Colspan = 3,
                BackgroundColor = BaseColor.GRAY,
                FixedHeight = 30f
            };
            table.AddCell(cell);
            cell = new PdfPCell(new Phrase(moyenneGenerale.ToString("F2"), normalFont))
            {
                BackgroundColor = BaseColor.GRAY,
                FixedHeight = 30f
            };
            table.AddCell(cell);

            // Augmenter l'espace entre les lignes du tableau
            table.SpacingAfter = 20f;

            doc.Add(table);

            doc.Close();

            MessageBox.Show("Le fichier PDF a été généré avec succès.");
        }



        static double CalculerMoyenneGenerale(double[] moyennes)
        {
            double somme = 0;
            foreach (double moyenne in moyennes)
            {
                somme += moyenne;
            }
            return somme / moyennes.Length;
        }
        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
