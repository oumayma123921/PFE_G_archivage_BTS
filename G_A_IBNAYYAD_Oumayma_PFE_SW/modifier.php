<?php
session_start();
include 'db_connect.php';

if (isset($_GET['id'])) {
    $id = $_GET['id'];

    $sql = "SELECT * FROM etudiant WHERE id='$id'";
    $result = $conn->query($sql);

    if ($result->num_rows > 0) {
        $row = $result->fetch_assoc();
    }
}

if ($_SERVER["REQUEST_METHOD"] == "POST") {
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

    $sql = "UPDATE etudiant SET 
            cen='$cen', 
            cin='$cin', 
            nom_fr='$nom_fr', 
            prenom_fr='$prenom_fr', 
            nom_ar='$nom_ar', 
            prenom_ar='$prenom_ar', 
            date_naissance='$date_naissance', 
            date_depart_ecole='$date_depart_ecole', 
            lieu_naissance='$lieu_naissance', 
            niveau_scolaire='$niveau_scolaire', 
            aide_sociale='$aide_sociale', 
            statut_eleve='$statut_eleve', 
            langues_etrangeres='$langues_etrangeres', 
            filiere='$filiere' 
            WHERE id='$id'";

    if ($conn->query($sql) === TRUE) {
        header("Location:ajouts.php");
        exit();
    } else {
        echo "Erreur: " . $sql . "<br>" . $conn->error;
    }

    $conn->close();
}
?>
<!DOCTYPE html>
<html lang="fr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Modifier Étudiant</title>
    <link rel="stylesheet" href="Style/ajouteretudiant.css">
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
        <h2>Modifier un étudiant</h2>

        <form action="modifier.php?id=<?php echo $id; ?>" method="post" enctype="multipart/form-data">
            <!-- Formulaire avec les mêmes champs que pour l'ajout mais pré-remplis avec les données actuelles -->
            <div class="form-row">
                <div class="form-group">
                    <label for="cen">CEN:</label>
                    <input type="text" id="cen" name="cen" value="<?php echo $row['cen']; ?>" required>
                </div>

                <div class="form-group">
                    <label for="cin">CIN:</label>
                    <input type="text" id="cin" name="cin" value="<?php echo $row['cin']; ?>" required>
                </div>
            </div>
            
            <div class="form-row">
                <div class="form-group">
                    <label for="nom_fr">Nom (FR):</label>
                    <input type="text" id="nom_fr" name="nom_fr" value="<?php echo $row['nom_fr']; ?>" required>
                </div>

                <div class="form-group">
                    <label for="prenom_fr">Prénom (FR):</label>
                    <input type="text" id="prenom_fr" name="prenom_fr" value="<?php echo $row['prenom_fr']; ?>" required>
                </div>
            </div>

            <div class="form-row">
                <div class="form-group">
                    <label for="nom_ar">Nom (AR):</label>
                    <input type="text" id="nom_ar" name="nom_ar" value="<?php echo $row['nom_ar']; ?>" required>
                </div>

                <div class="form-group">
                    <label for="prenom_ar">Prénom (AR):</label>
                    <input type="text" id="prenom_ar" name="prenom_ar" value="<?php echo $row['prenom_ar']; ?>" required>
                </div>
            </div>

            <div class="form-row">
                <div class="form-group">
                    <label for="date_naissance">Date de Naissance:</label>
                    <input type="date" id="date_naissance" name="date_naissance" value="<?php echo $row['date_naissance']; ?>" required>
                </div>

                <div class="form-group">
                    <label for="date_depart_ecole">Date de Départ de l'École:</label>
                    <input type="date" id="date_depart_ecole" name="date_depart_ecole" value="<?php echo $row['date_depart_ecole']; ?>" required>
                </div>
            </div>

            <div class="form-row">
                <div class="form-group">
                    <label for="lieu_naissance">Lieu de Naissance:</label>
                    <input type="text" id="lieu_naissance" name="lieu_naissance" value="<?php echo $row['lieu_naissance']; ?>" required>
                </div>

                <div class="form-group">
                    <label for="niveau_scolaire">Niveau Scolaire:</label>
                    <input type="text" id="niveau_scolaire" name="niveau_scolaire" value="<?php echo $row['niveau_scolaire']; ?>" required>
                </div>
            </div>

            <div class="form-row">
                <div class="form-group">
                    <legend>Aide sociale:</legend>
                    <label for="accordee">
                        <input type="radio" id="accordee" name="aide_sociale" value="accordee" <?php echo ($row['aide_sociale'] == 'accordee') ? 'checked' : ''; ?> required>
                        Accordée
                    </label>
                    <label for="non_accordee">
                        <input type="radio" id="non_accordee" name="aide_sociale" value="non_accordee" <?php echo ($row['aide_sociale'] == 'non_accordee') ? 'checked' : ''; ?> required>
                        Non accordée
                    </label>
                </div>

                <div class="form-group">
                    <label for="statut_eleve">Statut de l'Élève:</label>
                    <select id="statut_eleve" name="statut_eleve" required>
                        <option value="transferer" <?php echo ($row['statut_eleve'] == 'transferer') ? 'selected' : ''; ?>>Transféré</option>
                        <option value="eliminer" <?php echo ($row['statut_eleve'] == 'eliminer') ? 'selected' : ''; ?>>Éliminé</option>
                        <option value="redoubler" <?php echo ($row['statut_eleve'] == 'redoubler') ? 'selected' : ''; ?>>Redoublé</option>
                        <option value="valide" <?php echo ($row['statut_eleve'] == 'valide') ? 'selected' : ''; ?>>Validé</option>
                    </select>
                </div>
            </div>

            <div class="form-row">
                <div class="form-group">
                    <label for="langues_etrangeres">Langues Étrangères:</label>
                    <select id="langues_etrangeres" name="langues_etrangeres[]" multiple required>
                        <option value="anglais" <?php echo (strpos($row['langues_etrangeres'], 'anglais') !== false) ? 'selected' : ''; ?>>Anglais</option>
                        <option value="espagnol" <?php echo (strpos($row['langues_etrangeres'], 'espagnol') !== false) ? 'selected' : ''; ?>>Espagnol</option>
                        <option value="allemand" <?php echo (strpos($row['langues_etrangeres'], 'allemand') !== false) ? 'selected' : ''; ?>>Allemand</option>
                        <option value="italien" <?php echo (strpos($row['langues_etrangeres'], 'italien') !== false) ? 'selected' : ''; ?>>Italien</option>
                    </select>
                </div>

                <div class="form-group">
                    <label for="filiere">Filière:</label>
                    <select id="filiere" name="filiere" required>
                        <option value="DSI" <?php echo ($row['filiere'] == 'DSI') ? 'selected' : ''; ?>>DSI</option>
                        <option value="CG" <?php echo ($row['filiere'] == 'CG') ? 'selected' : ''; ?>>CG</option>
                        <option value="SE" <?php echo ($row['filiere'] == 'SE') ? 'selected' : ''; ?>>SE</option>
                        <option value="TC" <?php echo ($row['filiere'] == 'TC') ? 'selected' : ''; ?>>TC</option>
                    </select>
                </div>
            </div>

            <button type="submit" class="submit-btn">Modifier</button>
        </form>
    </div>
</body>
</html>
