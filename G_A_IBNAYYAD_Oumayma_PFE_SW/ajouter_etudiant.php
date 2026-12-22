<?php
session_start();
include 'db_connect.php';

$error_message = "";

if ($_SERVER["REQUEST_METHOD"] == "POST") {
    $user_id = $_SESSION['user_id']; // Récupérer l'ID de l'utilisateur à partir de la session

    $cen = $_POST['cen'];
    $cin = $_POST['cin'];
    $nom_fr = $_POST['nom_fr'];
    $prenom_fr = $_POST['prenom_fr'];
    $nom_ar = $_POST['nom_ar'];
    $prenom_ar = $_POST['prenom_ar'];
    $date_naissance = $_POST['date_naissance'];
    $date_depart_ecole = $_POST['date_depart_ecole'];
    $lieu_naissance = $_POST['lieu_naissance'];
    $niveau_scolaire = $_POST['niveau_scolaire'];
    $aide_sociale = $_POST['aide_sociale'];
    $statut_eleve = $_POST['statut_eleve'];
    $langues_etrangeres = implode(", ", $_POST['langues_etrangeres']);
    $filiere = $_POST['filiere'];

    $releve_de_notes = $_FILES['releve_de_notes']['name'];
    $resultats = $_FILES['resultats']['name'];

    $releve_de_notes_extension = pathinfo($releve_de_notes, PATHINFO_EXTENSION);
    $resultats_extension = pathinfo($resultats, PATHINFO_EXTENSION);

    if ($releve_de_notes_extension != 'pdf' || $resultats_extension != 'pdf') {
        $error_message = "Seuls les fichiers PDF sont autorisés.";
    } else {
        // Vérification de l'existence d'un étudiant avec le même CEN et CIN
        $check_sql = "SELECT * FROM etudiant WHERE cen = '$cen' AND cin = '$cin'";
        $check_result = $conn->query($check_sql);

        if ($check_result->num_rows > 0) {
            $error_message = "Un étudiant avec ce CEN et CIN existe déjà.";
        } else {
            $target_dir = "uploads/";
            $target_file_releve = $target_dir . basename($releve_de_notes);
            $target_file_resultats = $target_dir . basename($resultats);

            move_uploaded_file($_FILES['releve_de_notes']['tmp_name'], $target_file_releve);
            move_uploaded_file($_FILES['resultats']['tmp_name'], $target_file_resultats);

// Obtenir le nombre total d'étudiants
$sql_count = "SELECT COUNT(*) AS total FROM etudiant";
$result_count = $conn->query($sql_count);
$row_count = $result_count->fetch_assoc();
$total_students = $row_count['total'];

// Générer le code de position
$position_code = str_pad($total_students + 1, 3, '0', STR_PAD_LEFT) . "/" . date("Y");

$sql = "INSERT INTO etudiant (cen, cin, nom_fr, prenom_fr, nom_ar, prenom_ar, date_naissance, date_depart_ecole, lieu_naissance, niveau_scolaire, aide_sociale, statut_eleve, langues_etrangeres, filiere, releve_de_notes, resultats, user_id, code_position)
        VALUES ('$cen', '$cin', '$nom_fr', '$prenom_fr', '$nom_ar', '$prenom_ar', '$date_naissance', '$date_depart_ecole', '$lieu_naissance', '$niveau_scolaire', '$aide_sociale', '$statut_eleve', '$langues_etrangeres', '$filiere', '$releve_de_notes', '$resultats', '$user_id', '$position_code')";





            if ($conn->query($sql) === TRUE) {
                header("Location: Listeretudiants.php");
                exit();
            } else {
                $error_message = "Erreur: " . $sql . "<br>" . $conn->error;
            }
        }
    }

    $conn->close();
}
?>
<!DOCTYPE html>
<html lang="fr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Ajouter Étudiant</title>
    <link rel="stylesheet" href="style/ajouteretudiant.css">
    <style>
    #arabic-keyboard {
        position: fixed;
        bottom: 0;
        left: 50%;
        transform: translateX(-50%);
        background-color: white;
        border: 1px solid #ccc;
        padding: 10px;
        z-index: 1000;
    }

    #keyboard-keys {
        display: grid;
        grid-template-columns: repeat(11, 1fr);
        gap: 5px;
    }

    #keyboard-keys button {
        padding: 10px;
        font-size: 18px;
        cursor: pointer;
    }

    #arabic-keyboard button[type="button"] {
        margin-top: 10px;
        padding: 10px 20px;
    }
</style>

 
</head>
<body>
   <div class="sidebar">
  <?php


$permission = $_SESSION['permission'];
if ($permission === 'admin') {
    // Inclure le sidebar de l'administrateur
    include 'sidebar-admin.php';
} else {
    // Inclure le sidebar de l'utilisateur normal
    include 'sidebar-user.php';
}
?>

    </div>
    <div class="form-container">
     <a href="#" onclick="history.back(); return false;">
            <img src="images/en-arriere.png" alt="Retour" />
        </a>
        <h2>Ajouter un étudiant</h2>
        <?php
        if (!empty($error_message)) {
            echo '<div class="error-message">' . $error_message . '</div>';
        }
        ?>
        <form action="ajouter_etudiant.php" method="post" enctype="multipart/form-data">
            <input type="hidden" id="user_id" name="user_id" value="<?php echo $_SESSION['user_id']; ?>"> <!-- Champ caché pour stocker l'ID de l'utilisateur -->

            
            <div class="form-row">
                <div class="form-group">
                    <label for="cen">CEN:</label>
                    <input type="text" id="cen" name="cen" required>
                </div>

                <div class="form-group">
                    <label for="cin">CIN:</label>
                    <input type="text" id="cin" name="cin" required>
                </div>
                

            </div>
            
            <div class="form-row">
                <div class="form-group">
                    <label for="nom_fr">Nom (FR):</label>
                    <input type="text" id="nom_fr" name="nom_fr" required>
                </div>

                <div class="form-group">
                    <label for="prenom_fr">Prénom (FR):</label>
                    <input type="text" id="prenom_fr" name="prenom_fr" required>
                </div>
            </div>

   <div class="form-row">
            <div class="form-group">
                <label for="nom_ar">Nom (AR):</label>
                <input type="text" id="nom_ar" name="nom_ar" class="arabic-input" required oninput="filterArabic(this)">
            </div>

            <div class="form-group">
                <label for="prenom_ar">Prénom (AR):</label>
                <input type="text" id="prenom_ar" name="prenom_ar" class="arabic-input" required oninput="filterArabic(this)">
            </div>
        </div>

            <div class="form-row">
                <div class="form-group">
                    <label for="date_naissance">Date de Naissance:</label>
                    <input type="date" id="date_naissance" name="date_naissance" required>
                </div>

                <div class="form-group">
                    <label for="date_depart_ecole">Date de Départ de l'École:</label>
                    <input type="date" id="date_depart_ecole" name="date_depart_ecole" required>
                </div>
            </div>

            <div class="form-row">
                <div class="form-group">
                    <label for="lieu_naissance">Lieu de Naissance:</label>
                    <input type="text" id="lieu_naissance" name="lieu_naissance" required>
                </div>

                <div class="form-group">
                    <label for="niveau_scolaire">Niveau Scolaire:</label>
                    <input type="text" id="niveau_scolaire" name="niveau_scolaire" required>
                </div>
            </div>

            <div class="form-row">
                <div class="form-group">
                    <legend>Aide sociale:</legend>
                    <label for="accordee">
                        <input type="radio" id="accordee" name="aide_sociale" value="accordee" required>
                        Accordée
                    </label>
                    <label for="non_accordee">
                        <input type="radio" id="non_accordee" name="aide_sociale" value="non_accordee" required>
                        Non accordée
                    </label>
                </div>

                <div class="form-group">
                    <label for="statut_eleve">Statut de l'Élève:</label>
                    <select id="statut_eleve" name="statut_eleve" required>
                        <option value="transferer">Transféré</option>
                        <option value="eliminer">Éliminé</option>
                        <option value="partir">Parti</option>
                        <option value="bacaloriat">Baccalauréat</option>
                        <option value="pas_rejoint">Pas rejoint</option>
                    </select>
                </div>
            </div>

            <div class="form-row">
                <div class="form-group">
                    <label for="langues_etrangeres">Langues Étrangères:</label>
                    <select id="langues_etrangeres" name="langues_etrangeres[]" multiple required>
                        <option value="anglais">Anglais</option>
                        <option value="espagnol">Espagnol</option>
                        <option value="allemand">Allemand</option>
                        <option value="italien">Italien</option>
                    </select>
                </div>

                <div class="form-group">
                    <label for="filiere">Filière:</label>
                    <select id="filiere" name="filiere" required>
                        <option value="DSI">DSI</option>
                        <option value="CG">CG</option>
                        <option value="SE">SE</option>
                        <option value="TC">TC</option>
                    </select>
                </div>
            </div>

            <div class="form-row">
                <div class="form-group">
                    <label for="releve_de_notes">Relevé de Notes:</label>
                    <input type="file" id="releve_de_notes" name="releve_de_notes" onchange="checkFileType()" required>
                </div>

                <div class="form-group">
                    <label for="resultats">Résultats:</label>
                    <input type="file" id="resultats" name="resultats" onchange="checkFileType()" required>
                </div>
            </div>

            <button type="submit" class="submit-btn">Enregistrer</button>
        </form>
    </div>
  
</div>

</body>
<script src="script/script.js"></script>
<script > // Fonction pour filtrer les caractères arabes
        function filterArabic(input) {
            input.value = input.value.replace(/[^\u0600-\u06FF\s]/g, '');
        }</script>


</html>
