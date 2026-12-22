<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Importation d'étudiants</title>
    <style>
        body {
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
            margin: 0;
            font-family: Arial, sans-serif;
        }
        .message-box {
            width: 400px;
            padding: 20px;
            background-color: #f0f0f0;
            border: 1px solid #ccc;
            border-radius: 5px;
            text-align: center;
        }
        .error {
            color: #ff0000;
            font-weight: bold;
        }
    </style>
</head>
<body>
<a href="#" onclick="history.back(); return false;">
    <img src="images/en-arriere.png" alt="Retour" />
</a>

<div class="message-box">
    <?php
    require 'vendor/autoload.php';
    use PhpOffice\PhpSpreadsheet\IOFactory;

    session_start();

    include 'db_connect.php'; // Include the database connection

    $msg = '';

    if (isset($_POST['import'])) {
        if (isset($_FILES['excel']) && $_FILES['excel']['error'] == UPLOAD_ERR_OK) {
            $file = $_FILES['excel']['tmp_name'];
            $extension = pathinfo($_FILES['excel']['name'], PATHINFO_EXTENSION);

            if ($extension == 'xlsx' || $extension == 'xls' || $extension == 'csv') {
                $spreadsheet = IOFactory::load($file);
                $worksheet = $spreadsheet->getActiveSheet();
                $highestRow = $worksheet->getHighestRow();
                $highestColumn = $worksheet->getHighestColumn();

                $data = [];
                for ($row = 2; $row <= $highestRow; ++$row) {
                    $rowData = $worksheet->rangeToArray('A' . $row . ':' . $highestColumn . $row, NULL, TRUE, FALSE);
                    $data[] = $rowData[0];
                }

                // Récupérer l'année actuelle pour le code_position
                $currentYear = date('Y');

                // Récupérer le dernier code_position pour l'année actuelle
                $stmtMaxCode = $conn->prepare("SELECT MAX(CAST(SUBSTRING_INDEX(code_position, '/', 1) AS UNSIGNED)) AS max_code 
                                       FROM etudiant 
                                       WHERE SUBSTRING_INDEX(code_position, '/', -1) = ?");
                $stmtMaxCode->bind_param("s", $currentYear);
                $stmtMaxCode->execute();
                $resultMaxCode = $stmtMaxCode->get_result();
                $maxCode = $resultMaxCode->fetch_assoc();
                $nextCode = $maxCode['max_code'] + 1;

                // Début de la transaction
                $conn->begin_transaction();

                try {
                    foreach ($data as $row) {
                        if (count($row) >= 18) { // Assurez-vous d'avoir suffisamment de colonnes
                            $cen = $row[0] ?? '';

                            // Vérifier si l'étudiant existe déjà par CEN
                            $stmtCheckExistence = $conn->prepare("SELECT COUNT(*) AS count FROM etudiant WHERE cen = ?");
                            $stmtCheckExistence->bind_param("s", $cen);
                            $stmtCheckExistence->execute();
                            $resultCheckExistence = $stmtCheckExistence->get_result();
                            $result = $resultCheckExistence->fetch_assoc();

                            if ($result['count'] > 0) {
                                // L'étudiant existe déjà, construire le message d'erreur
                                $msg .= "Étudiant avec CEN $cen déjà existant. ";
                            } else {
                                // Si l'étudiant n'existe pas, procéder à l'insertion
                                $cin = $row[1] ?? '';
                                $nom_fr = $row[2] ?? '';
                                $prenom_fr = $row[3] ?? '';
                                $nom_ar = $row[4] ?? '';
                                $prenom_ar = $row[5] ?? '';
                                $date_naissance = $row[6] ?? '';
                                $date_depart_ecole = $row[7] ?? '';
                                $lieu_naissance = $row[8] ?? '';
                                $niveau_scolaire = $row[9] ?? '';
                                $aide_sociale = $row[10] ?? '';
                                $statut_eleve = $row[11] ?? '';
                                $langues_etrangeres = $row[12] ?? '';
                                $user_id = $_SESSION['user_id'] ?? null;
                                $filiere = $row[14] ?? '';
                                $resultats = $row[15] ?? '';
                                $releve_de_notes = $row[16] ?? '';
                                $date_ajout = date('Y-m-d H:i:s');

                                // Formatage du code_position avec des zéros pour le padding et l'année actuelle
                                $code_position = sprintf('%03d', $nextCode) . '/' . $currentYear;

                                // Préparez la requête SQL pour l'insertion
                                $insert_query = "INSERT INTO etudiant (
                                    cen, cin, nom_fr, prenom_fr, nom_ar, prenom_ar, date_naissance, date_depart_ecole, 
                                    lieu_naissance, niveau_scolaire, aide_sociale, statut_eleve, langues_etrangeres, 
                                    user_id, filiere, resultats, releve_de_notes, date_ajout, code_position
                                ) VALUES (
                                    ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?, ?
                                )";

                                // Exécutez la requête d'insertion
                                $stmtInsert = $conn->prepare($insert_query);
                                $stmtInsert->bind_param("sssssssssssssssssss", $cen, $cin, $nom_fr, $prenom_fr, $nom_ar, $prenom_ar, $date_naissance, $date_depart_ecole, $lieu_naissance, $niveau_scolaire, $aide_sociale, $statut_eleve, $langues_etrangeres, $user_id, $filiere, $resultats, $releve_de_notes, $date_ajout, $code_position);
                                $stmtInsert->execute();

                                // Incrémenter le code_position pour le prochain étudiant
                                $nextCode++;
                            }
                        }
                    }

                    // Valider la transaction si tout s'est bien passé
                    $conn->commit();
                    $msg .= "Données importées avec succès!";
                } catch (Exception $e) {
                    // En cas d'erreur, annuler la transaction et afficher l'erreur
                    $conn->rollback();
                    $msg .= "Erreur lors de l'importation : " . $e->getMessage();
                }

            } else {
                $msg = "Veuillez télécharger un fichier Excel valide.";
            }
        } else {
            $msg = "Veuillez télécharger un fichier.";
        }
    }
    ?>

    <?php if (!empty($msg)) : ?>
        <?php if (strpos($msg, 'Erreur') !== false) : ?>
            <p class="error"><?php echo $msg; ?></p>
        <?php else : ?>
            <p><?php echo $msg; ?></p>
        <?php endif; ?>
    <?php endif; ?>
</div>

</body>
</html>
