<?php
// Inclure la bibliothèque TCPDF
require_once('tcpdf/tcpdf.php');

if (isset($_GET['id'])) {
    $id = $_GET['id'];

    include 'db_connect.php';

    // Sélection des informations de l'étudiant depuis la base de données
    $sql = "SELECT nom, prenom, notes FROM etudiant WHERE id='$id'";
    $result = $conn->query($sql);

    if ($result->num_rows > 0) {
        // Création d'un nouvel objet TCPDF
        $pdf = new TCPDF('P', 'mm', 'A4', true, 'UTF-8', false);

        // Définition des informations du document PDF
        $pdf->SetCreator('Creator');
        $pdf->SetAuthor('Author');
        $pdf->SetTitle('Informations étudiant');
        $pdf->SetSubject('Informations');
        $pdf->SetKeywords('TCPDF, PDF, étudiant');

        // Ajout d'une page
        $pdf->AddPage();

        // Récupération des données de l'étudiant
        $row = $result->fetch_assoc();

        // Création du contenu du PDF
        $content = '<h1>Informations étudiant</h1>';
        $content .= '<p><strong>Nom:</strong> ' . $row['nom'] . '</p>';
        $content .= '<p><strong>Prénom:</strong> ' . $row['prenom'] . '</p>';
        $content .= '<p><strong>Notes:</strong> ' . $row['notes'] . '</p>';

        // Écriture du contenu dans le PDF
        $pdf->writeHTML($content, true, false, true, false, '');

        // Nom du fichier PDF à télécharger
        $filename = "informations_etudiant_" . $id . ".pdf";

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