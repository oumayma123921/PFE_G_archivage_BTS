<?php
// Inclure la bibliothèque TCPDF
require_once('tcpdf/tcpdf.php');

// Fonction pour générer automatiquement le numéro de certificat
function generateCertificatNumber($conn, $annee_scolaire) {
    $sql = "SELECT COUNT(*) as count FROM certificat WHERE annee_scolaire = ?";
    $stmt = $conn->prepare($sql);
    $stmt->bind_param('s', $annee_scolaire);
    $stmt->execute();
    $stmt->bind_result($count);
    $stmt->fetch();
    $stmt->close();

    $count += 1;
    return $annee_scolaire . '/' . str_pad($count, 3, '0', STR_PAD_LEFT);
}

// Vérifier si l'identifiant de l'étudiant est passé en paramètre
if (isset($_GET['id'])) {
    $id = $_GET['id'];

   include 'db_connect.php';

    // Sélection des informations de l'étudiant depuis la base de données
    $sql = "SELECT * FROM etudiant WHERE id=?";
    $stmt = $conn->prepare($sql);
    $stmt->bind_param('i', $id);
    $stmt->execute();
    $result = $stmt->get_result();

    if ($result->num_rows > 0) {
        // Récupération des données de l'étudiant
        $row = $result->fetch_assoc();

        // Définir l'année scolaire actuelle
        $annee_scolaire = '2023/2024';

        // Générer le numéro de certificat
        $num_certificat = generateCertificatNumber($conn, $annee_scolaire);

        // Insérer le certificat dans la base de données
        $sql_insert = "INSERT INTO certificat (etudiant_id, num_certificat, annee_scolaire, date_creation) VALUES (?, ?, ?, NOW())";
        $stmt_insert = $conn->prepare($sql_insert);
        $stmt_insert->bind_param('iss', $id, $num_certificat, $annee_scolaire);
        $stmt_insert->execute();
        $stmt_insert->close();

        // Création d'un nouvel objet TCPDF
        $pdf = new TCPDF('P', 'mm', 'A4', true, 'UTF-8', false);

        // Paramètres du document PDF
        $pdf->SetCreator('Creator');
        $pdf->SetAuthor('Author');
        $pdf->SetTitle('Certificat de Scolarité');
        $pdf->SetSubject('Certificat');
        $pdf->SetKeywords('TCPDF, PDF, certificat, scolarité');

        // Ajout d'une page
        $pdf->AddPage();

        // Styles CSS pour améliorer le design du certificat
        $css = '
            <style>
                body {
                    font-family: Arial, sans-serif;
                    font-size: 10pt;
                }
                .header {
                    text-align: left;
                    margin-bottom: 20px;
                }
                .right-header {
                    text-align: right;
                    margin-bottom: 20px;
                }
                .title {
                    font-size: 16pt;
                    margin-bottom: 10px;
                    text-align: center;
                }
                .content {
                    margin-bottom: 20px;
                }
                .footer {
                    text-align: center;
                    font-size: 8pt;
                    position: fixed;
                    bottom: 10px;
                    width: 100%;
                }
                .table {
                    width: 100%;
                    border-collapse: collapse;
                    margin-top: 20px;
                }
                .table th, .table td {
                    border: 1px solid #000;
                    padding: 5px;
                    text-align: center;
                    font-size: 10px;
                }
                .signature {
                    text-align: right;
                    margin-top: 30px;
                }
                .signature img {
                    width: 100px;
                }
                .bordered-date {
                    border: 1px solid #000;
                    padding: 2px;
                    display: inline-block;
                }
                .main-content {
                    text-align: justify;
                }
                .right-align {
                    text-align: right;
                }
                .header-table {
                    width: 100%;
                    border-collapse: collapse;
                    margin-bottom: 20px;
                }
                .header-table td {
                    font-size: 10pt;
                    vertical-align: top;
                }
                .logo {
                    text-align: center;
                    vertical-align: middle;
                }
                .logo img {
                    width: 100px;
                }
            </style>
        ';

        // Date actuelle
        $date_actuelle = date('d/m/Y');

        // Contenu du certificat
        $content = $css . '
            <table class="header-table">
                <tr>
                    <td>
                        <strong>Brevet de Technicien Supérieur</strong>
                        <br>
                        Lycée Qualifiant Technique<br>
                        Préfecture: Fès
                    </td>
                    <td class="logo">
                        <img src="images/logoo.png" alt="Logo">
                    </td>
                    <td class="right-header" style="text-align: right;">
                        <strong>مركز تحضير شهادة التقني العالي</strong><br>
                        الثانوية التأهيلية التقنية<br>
                        عمالة فاس
                    </td>
                </tr>
            </table>
            <div class="title">
                <h2><b>Certificat de Scolarité</b></h2>
                <p>(N° ' . $num_certificat . ')</p>
            </div>
            <div class="main-content">
                <p>Je soussigné Monsieur le Directeur / le Directeur d\'étude du Centre Lycée Quallifiant Technique atteste que l\'étudiant(e):</p>
                <p><strong>' . $row['nom_fr'] . ' ' . $row['prenom_fr'] . '</strong></p>
                <p>Né(e) à <strong>' . $row['lieu_naissance'] . '</strong> le <strong>' . $row['date_naissance'] . '</strong></p>
                <p>Code Massar: <strong>' . $row['cen'] . '</strong></p>
                <p>Numéro CIN: <strong>' . $row['cin'] . '</strong></p>
                <p>Poursuit ses études au Centre de préparation du Brevet de Technicien Supérieur (BTS)</p>
                <p>Pour l\'année scolaire <strong>' . $annee_scolaire . '</strong></p>
                <p>Niveau/Filière: <strong>' . $row['niveau_scolaire'] . ' ' . $row['filiere'] . '</strong></p>
                <br><br>
                <table class="table">
                    <tr>
                        <th>Année Scolaire</th>
                        <th>Niveau</th>
                        <th>Centre</th>
                    </tr>
                    <tr>
                        <td>' . ((int)substr($annee_scolaire, 0, 4) - 1) . '/' . ((int)substr($annee_scolaire, 5) - 1) . '</td>
                        <td>1ère Année ' . $row['filiere'] . '</td>
                        <td>Lycée Qualifiant Technique</td>
                    </tr>
                    <tr>
                        <td>' . $annee_scolaire . '</td>
                        <td>2ème Année ' . $row['filiere'] . '</td>
                        <td>Lycée Qualifiant Technique</td>
                    </tr>
                </table>
                <br><br>
                <p>Ce certificat est délivré à la demande de l\'intéressé(e) pour servir et valoir ce que de droit.</p>
                <div class="right-align">
                    <p>À Fès, le <span class="bordered-date">' . $date_actuelle . '</span></p>
                </div>
                <div class="signature">
                    <img src="signature.png" alt="Signature">
                    <p><strong>Le Directeur d\'Étude</strong></p>
                  
                </div>
            </div>
            <div class="footer">
                <p>Lycée Qualifiant Technique - Fès</p>
            </div>
        ';

        // Utilisation de la police DejaVu Sans pour le support des caractères arabes
        $pdf->SetFont('dejavusans', '', 10);

        // Écriture du contenu dans le PDF
        $pdf->writeHTML($content, true, false, true, false, '');

        // Nom du fichier PDF à télécharger
        $filename = "certificat_scolarite_" . $id . ".pdf";

        // Envoi du fichier au navigateur pour téléchargement
        $pdf->Output($filename, 'D');

        // Fermeture de la connexion à la base de données
        $conn->close();
        exit();
    } else {
        echo "Aucun étudiant trouvé avec l'identifiant $id.";
    }
} else {
    echo "L'identifiant de l'étudiant n'a pas été spécifié.";
}
?>
