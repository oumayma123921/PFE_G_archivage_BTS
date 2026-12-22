<?php
require_once('tcpdf/tcpdf.php');

if ($_SERVER['REQUEST_METHOD'] == 'POST') {
    $etudiant_nom = isset($_POST['etudiant_nom']) ? $_POST['etudiant_nom'] : '';
    $filiere = isset($_POST['filiere']) ? $_POST['filiere'] : '';
    $notes = isset($_POST['notes']) ? $_POST['notes'] : [];
    $stage1_note = isset($_POST['stage1_note']) ? floatval($_POST['stage1_note']) : 0;
    $stage2_note = isset($_POST['stage2_note']) ? floatval($_POST['stage2_note']) : 0;

    // Define subjects and coefficients based on the field of study
    $matieres = [];
    if ($filiere == 'DSI') {
        $matieres = [
            'arabe' => ['nom' => 'Langue Arabe', 'coef' => 10, 'unite' => 'Langues et Communication'],
            'francais' => ['nom' => 'Langue Française', 'coef' => 10, 'unite' => 'Langues et Communication'],
            'anglais' => ['nom' => 'Langue Anglaise', 'coef' => 10, 'unite' => 'Langues et Communication'],
            'tsi' => ['nom' => 'Techniques de communication', 'coef' => 10, 'unite' => 'Langues et Communication'],
            'maths' => ['nom' => 'Mathématiques', 'coef' => 15, 'unite' => 'Scientifique et technique'],
            'dai' => ['nom' => 'Développement d’applications informatiques', 'coef' => 45, 'unite' => 'Scientifique et technique'],
            'cai' => ['nom' => 'Conception d’applications informatiques', 'coef' => 50, 'unite' => 'Professionnelle'],
            'pfe' => ['nom' => 'Projet de Fin d\'Études', 'coef' => 30, 'unite' => 'Professionnelle']
        ];
    } elseif ($filiere == 'TC') {
        $matieres = [
            'arabe' => ['nom' => 'Langue Arabe', 'coef' => 10, 'unite' => 'Langues et Communication'],
            'francais' => ['nom' => 'Langue Française', 'coef' => 10, 'unite' => 'Langues et Communication'],
            'anglais' => ['nom' => 'Langue Anglaise', 'coef' => 10, 'unite' => 'Langues et Communication'],
            'espagnole' => ['nom' => 'Langue Espagnole', 'coef' => 10, 'unite' => 'Langues et Communication'],
            'tsi' => ['nom' => 'Techniques des sciences industrielles', 'coef' => 10, 'unite' => 'Scientifique et technique'],
            'comm_prof' => ['nom' => 'Communication Professionnelle', 'coef' => 20, 'unite' => 'Scientifique et technique'],
            'eco_dt_mgt' => ['nom' => 'Etude de cas: Economie - Droit -Management', 'coef' => 30, 'unite' => 'Scientifique et technique'],
            'epreuve_tc' => ['nom' => 'Epreuve Technico Commerciale', 'coef' => 40, 'unite' => 'Professionnelle'],
            'matc' => ['nom' => 'Management des Activités Technico Commerciale', 'coef' => 20, 'unite' => 'Professionnelle'],
            'pfe' => ['nom' => 'Projet de Fin d\'Études', 'coef' => 20, 'unite' => 'Professionnelle']
        ];
    } elseif ($filiere == 'SE') {
        $matieres = [
            'arabe' => ['nom' => 'Langue Arabe', 'coef' => 10, 'unite' => 'Langues et Communication'],
            'francais' => ['nom' => 'Langue Française', 'coef' => 10, 'unite' => 'Langues et Communication'],
            'anglais' => ['nom' => 'Langue Anglaise', 'coef' => 10, 'unite' => 'Langues et Communication'],
            'comm_prof' => ['nom' => 'Communication Professionnelle', 'coef' => 10, 'unite' => 'Langues et Communication'],
            'elct' => ['nom' => 'Electronique', 'coef' => 35, 'unite' => 'Professionnelle'],
            'ast' => ['nom' => 'Application sur des systèmes électroniques', 'coef' => 25, 'unite' => 'Professionnelle'],
            'pa' => ['nom' => 'Physique appliquée', 'coef' => 35, 'unite' => 'Scientifique et technique'],
            'maths' => ['nom' => 'Mathématiques', 'coef' => 15, 'unite' => 'Scientifique et technique'],
            'pfe' => ['nom' => 'Projet de Fin d\'Études', 'coef' => 30, 'unite' => 'Professionnelle']
        ];
    } elseif ($filiere == 'CG') {
        $matieres = [
            'arabe' => ['nom' => 'Langue Arabe', 'coef' => 10, 'unite' => 'Langues et Communication'],
            'francais' => ['nom' => 'Langue Française', 'coef' => 10, 'unite' => 'Langues et Communication'],
            'anglais' => ['nom' => 'Langue Anglaise', 'coef' => 10, 'unite' => 'Langues et Communication'],
            'comm_prof' => ['nom' => 'Communication Professionnelle', 'coef' => 20, 'unite' => 'Langues et Communication'],
            'eco_dt_mgt' => ['nom' => 'Etude de cas: Economie - Droit - Management', 'coef' => 30, 'unite' => 'Scientifique et technique'],
            'prod_doc' => ['nom' => 'Production des documents comptables et financiers', 'coef' => 35, 'unite' => 'Professionnelle'],
            'analyse_doc' => ['nom' => 'Analyse des documents financiers, analyse et contrôle des coûts', 'coef' => 35, 'unite' => 'Professionnelle'],
            'act_prof' => ['nom' => 'Activités professionnelles de synthèse', 'coef' => 20, 'unite' => 'Professionnelle'],
            'info_gestion' => ['nom' => 'Informatique de gestion', 'coef' => 20, 'unite' => 'Scientifique et technique']
        ];
    }

    // Separate stage notes
    $stage_coef = 20;
    $average_stage_note = ($stage1_note + $stage2_note) / 2;

    $total_coefficient = 0;
    $total_points = 0;
    $unite_points = [];
    $unite_coefficients = [];

    // Calculate the average of each subject and accumulate total points and coefficients
    foreach ($notes as $matiere => $note) {
        if (isset($matieres[$matiere])) {
            $cc = isset($note['cc']) ? floatval($note['cc']) : 0;
            $ex = isset($note['ex']) ? floatval($note['ex']) : 0;
            $coef = $matieres[$matiere]['coef'];
            if (isset($matieres[$matiere]['unique']) && $matieres[$matiere]['unique']) {
                $moyenne = $cc;
            } else {
                $moyenne = ($cc * 0.25) + ($ex * 0.75);  // 25% CC and 75% EX
            }
            $total_points += $moyenne * $coef;
            $total_coefficient += $coef;
            $unite = $matieres[$matiere]['unite'];

            // Accumulate points and coefficients by unit
            if (!isset($unite_points[$unite])) {
                $unite_points[$unite] = 0;
                $unite_coefficients[$unite] = 0;
            }
            $unite_points[$unite] += $moyenne * $coef;
            $unite_coefficients[$unite] += $coef;
        }
    }

    // Add stage average note to total points and coefficients
    $total_points += $average_stage_note * $stage_coef;
    $total_coefficient += $stage_coef;

    // Accumulate points and coefficients by unit for stage note
    $unite = 'Rapport de Stage';
    if (!isset($unite_points[$unite])) {
        $unite_points[$unite] = 0;
        $unite_coefficients[$unite] = 0;
    }
    $unite_points[$unite] += $average_stage_note * $stage_coef;
    $unite_coefficients[$unite] += $stage_coef;

    // Check if total coefficient is zero
    if ($total_coefficient == 0) {
        echo "Error: Total coefficient is zero. No subjects or invalid input data.";
        exit;
    }

    // Calculate the general average
    $moyenne_generale = $total_points / $total_coefficient;

    // Determine mention and decision
    $mention = '';
    if ($moyenne_generale >= 16) {
        $mention = 'Très Bien';
    } elseif ($moyenne_generale >= 14) {
        $mention = 'Bien';
    } elseif ($moyenne_generale >= 12) {
        $mention = 'Assez Bien';
    } elseif ($moyenne_generale >= 10) {
        $mention = 'Passable';
    } else {
        $mention = 'Ajourné';
    }

    $decision = ($moyenne_generale >= 10) ? 'Admis' : 'Ajourné';

    // Set the PDF metadata
    $pdf = new TCPDF();
    $pdf->SetCreator(PDF_CREATOR);
    $pdf->SetAuthor('Your Name');
    $pdf->SetTitle('Relevé de Notes');
    $pdf->SetSubject('Relevé de Notes');
    $pdf->SetKeywords('TCPDF, PDF, example, test, guide');

    // Set the header and footer information
$pdf->setHeaderData('', 0, '', ''); // Clear default header data
$pdf->setFooterData(['']);
$pdf->setFooterMargin(10);

// Set the default font and margins
$pdf->SetFont('helvetica', '', 10);
$pdf->SetMargins(20, 30, 20);
$pdf->SetHeaderMargin(5);
$pdf->SetFooterMargin(10);

// Add the first page
$pdf->AddPage();


$logo = 'images/logoo.png'; 
$headerHtml = '
    <table border="0" cellspacing="0" cellpadding="5">
        <tr>
            <td width="70%" align="left">
                <span style="font-size: 12px;">Académie Régionale</span><br>
                <span style="font-size: 12px;">Fes_Meknes</span>
            </td>
            <td width="30%" align="right">
                <img src="' . $logo . '" width="200" />
            </td>
        </tr>
    </table>
';

$pdf->writeHTMLCell(0, 0, '', '', $headerHtml, 0, 1, 0, true, 'C', true);

// Set the title
$pdf->SetFont('helvetica', 'B', 16);
$pdf->SetTextColor(0, 51, 102);
$pdf->Cell(0, 10, 'Relevé de Notes', 0, 1, 'C');


    // Student information
    $pdf->SetFont('helvetica', '', 12);
    $pdf->SetTextColor(0, 0, 0);
    $pdf->Cell(0, 10, "Nom de l'étudiant: $etudiant_nom", 0, 1);
    $pdf->Cell(0, 10, "Filière: $filiere", 0, 1);

// Subject grades table
$pdf->SetFont('helvetica', 'B', 12);
$pdf->SetTextColor(255, 255, 255);
$pdf->SetFillColor(0, 51, 102);
$pdf->Cell(80, 10, 'Matière', 1, 0, 'C', true);
$pdf->Cell(20, 10, 'Coefficient', 1, 0, 'C', true); // Nouvelle colonne pour le coefficient
$pdf->Cell(30, 10, 'CC (25%)', 1, 0, 'C', true);
$pdf->Cell(30, 10, 'EX (75%)', 1, 0, 'C', true);
$pdf->Cell(30, 10, 'Moyenne', 1, 1, 'C', true);

$pdf->SetFont('helvetica', '', 12);
$pdf->SetTextColor(0, 0, 0);

// Loop through regular subjects
foreach ($notes as $matiere => $note) {
    if (isset($matieres[$matiere])) {
        $cc = isset($note['cc']) ? floatval($note['cc']) : 0;
        $ex = isset($note['ex']) ? floatval($note['ex']) : 0;
        $coef = $matieres[$matiere]['coef']; // Récupérer le coefficient de la matière
        if (isset($matieres[$matiere]['unique']) && $matieres[$matiere]['unique']) {
            $moyenne = $cc;
        } else {
            $moyenne = ($cc * 0.25) + ($ex * 0.75);  // 25% CC et 75% EX
        }
        $pdf->Cell(80, 10, $matieres[$matiere]['nom'], 1);
        $pdf->Cell(20, 10, $coef, 1); // Afficher le coefficient
        $pdf->Cell(30, 10, $cc, 1);
        $pdf->Cell(30, 10, $ex, 1);
        $pdf->Cell(30, 10, number_format($moyenne, 2), 1, 1);
    }
}

// Add stage to the table
$stage_coef = 20;
$pdf->Cell(80, 10, 'Stage', 1);
$pdf->Cell(20, 10, $stage_coef, 1); // Afficher le coefficient du stage
$pdf->Cell(30, 10, '', 1); // CC du stage (à déterminer si nécessaire)
$pdf->Cell(30, 10, '', 1); // EX du stage (à déterminer si nécessaire)
$pdf->Cell(30, 10, number_format($average_stage_note, 2), 1, 1); // Moyenne du stage

    // General average
    $pdf->SetFont('helvetica', 'B', 12);
    $pdf->SetFillColor(224, 224, 224);
    $pdf->Cell(140, 10, 'Moyenne Générale', 1, 0, 'C', true);
    $pdf->Cell(30, 10, number_format($moyenne_generale, 2), 1, 1, 'C', true);

    // Mention
    $pdf->SetFont('helvetica', 'B', 12);
    $pdf->SetTextColor(0, 51, 102);
    $pdf->Cell(0, 10, 'Mention: ' . $mention, 0, 1, 'C');

    // Decision
    $pdf->SetFont('helvetica', 'B', 12);
    $pdf->SetTextColor(0, 51, 102);
    $pdf->Cell(0, 10, 'Décision du Jury: ' . $decision, 0, 1, 'C');

    // Calculate and print unit averages
    $pdf->SetFont('helvetica', 'B', 12);
    $pdf->SetTextColor(255, 255, 255);
    $pdf->SetFillColor(0, 51, 102);
    $pdf->Cell(0, 10, 'Unités', 0, 1, 'C', true);
    $pdf->SetFont('helvetica', '', 12);
    $pdf->SetTextColor(0, 0, 0);
    foreach ($unite_points as $unite => $points) {
        $coef = $unite_coefficients[$unite];
        $moyenne_unite = $points / $coef;
        $pdf->Cell(140, 10, $unite, 1);
        $pdf->Cell(30, 10, number_format($moyenne_unite, 2), 1, 1);
    }

    // Define the output directory and file path
    $output_dir = "C:/xampp/htdocs/BTS/ArchivageBTS1/relevedenote/{$filiere}";
    $output_path = "{$output_dir}/{$etudiant_nom}_{$filiere}.pdf";

    // Check if the directory exists, if not create it
    if (!file_exists($output_dir)) {
        mkdir($output_dir, 0777, true);
    }

    // Output the PDF to the specified directory
    $pdf->Output($output_path, 'F');

    // Inform the user
    echo "Le relevé de notes a été généré et enregistré sous {$output_path}.";
}
?>
