<?php
session_start(); 

$dsn = "mysql:host=localhost;dbname=archivagebts;charset=utf8";
$username = "root";
$password = "";

try {
    $pdo = new PDO($dsn, $username, $password);
    $pdo->setAttribute(PDO::ATTR_ERRMODE, PDO::ERRMODE_EXCEPTION);
} catch (PDOException $e) {
    die("Connexion échouée: " . $e->getMessage());
}

// Check if user_id is set in the session
if (!isset($_SESSION['user_id'])) {
    die("Utilisateur non connecté.");
}

$user_id = $_SESSION['user_id']; // Récupérer l'ID de l'utilisateur connecté
$dateFilter = isset($_GET['date']) ? $_GET['date'] : '';
// Requête de base pour récupérer les ajouts de l'utilisateur connecté
$sql = "SELECT * FROM etudiant ";
if ($dateFilter) {
    $sql .= " where DATE(date_ajout) = :dateFilter";
}

// Préparez la requête SQL
$stmt = $pdo->prepare($sql);

// Liaison des paramètres

if ($dateFilter) {
    $stmt->bindParam(':dateFilter', $dateFilter, PDO::PARAM_STR);
}

// Exécutez la requête
$stmt->execute();

// Compter le nombre d'étudiants insérés
$num_etudiants = $stmt->rowCount();
?>
<!DOCTYPE html>
<html lang="en" dir="ltr">
<head>
    <meta charset="UTF-8" />
    <title>liste</title>
    
    <link href="https://unpkg.com/boxicons@2.0.7/css/boxicons.min.css" rel="stylesheet" />

    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/6.0.0-beta3/css/all.min.css">
    <style>
        body {
            padding: 0px;
            margin: 0;
            font-family: Verdana, Geneva, Tahoma, sans-serif;
        }

        .container {
            padding: 20px;
        }

        h2 {
            font-weight: 600;
            text-align: center;
            background-color: #255da5;
            color: #fff;
            padding: 10px 0px;
        }

        .filters {
            text-align: center;
            margin-bottom: 20px;
        }

        .filters input,
        .filters button {
            padding: 10px;
            margin: 5px;
        }

        .table-container {
            width: 100%;
            overflow-x: auto;
        }

        table {
            width: 100%;
            border-collapse: collapse;
            box-shadow: 2px 2px 12px rgba(0, 0, 0, 0.2), -1px -1px 8px rgba(0, 0, 0, 0.2);
        }

        th,
        td {
            padding: 12px;
            text-align: left;
            border-bottom: 1px solid #ddd;
            white-space: nowrap;
        }

        th {
            background-color: #255da5;
            color: #fff;
            position: sticky;
            top: 0;
            z-index: 1;
        }

        tbody tr:hover {
            background-color: #f5f5f5;
            transform: scale(1.02);
            box-shadow: 2px 2px 12px rgba(0, 0, 0, 0.2), -1px -1px 8px rgba(0, 0, 0, 0.2);
        }
        .info-bar {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 10px;
}

.form-actions {
    display: flex;
    gap: 10px;
}

.form-actions form {
    display: flex;
    align-items: center;
}
.filters {
  display: flex;
  justify-content: center;
  align-items: center;
  margin-top: 20px;
  padding: 10px;
  background-color: #f5f5f5;
  border-radius: 8px;
}

.filters input[type="text"],
.filters input[type="date"],
.filters button {
  padding: 8px 12px;
  border-radius: 5px;
  border: 1px solid #ddd;
  font-size: 16px;
}

.filters input[type="text"],
.filters input[type="date"] {
  flex: 1;
  margin-right: 10px;
}

.filters label {
  font-size: 16px;
  color: #333;
  font-weight: 500;
  margin-right: 10px;
}

.filters button {
  background-color:  #ff9625;
  color: #fff;
  cursor: pointer;
  border: none;
  transition: background-color 0.3s ease;
}

.filters button:hover {
  background-color:#255da5;
}

.filters input[type="text"]::placeholder {
  color: #aaa;
}

@media (max-width: 768px) {
  .filters {
    flex-direction: column;
    gap: 10px;
  }

  .filters input[type="text"],
  .filters input[type="date"],
  .filters button {
    width: 100%;
    margin: 0;
  }
}


/* Style pour la barre d'information en bas */
.info-bar {
    display: flex;
    justify-content: space-between;
    align-items: center;
    margin-bottom: 10px;
}

.info-bar span {
    font-size: 14px;
    color: #b0b1b2; /* Couleur gris */
}

.adding-top: 60px;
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
    <section class="home-section">
            <div class="container"> 
          
        <h2>       <a href="#" onclick="history.back(); return false;">
            <img src="images/en-arriere.png" alt="Retour" />
        </a> Liste des Etudiants</h2>

        <div class="filters">
            <input type="text" placeholder="Rechercher..." id="searchInput">
            <label for="dateFilter"></label>
            <input type="date" id="dateFilter" value="<?php echo htmlspecialchars($dateFilter); ?>">
            <button id="filterButton">Filtrer</button>
        </div>

       
        
        
      

        <div class="table-container">
            <table>
                <thead>
                    <tr>
                        <th>CEN</th>
                        <th>CIN</th>
                        <th>Nom (FR)</th>
                        <th>Prénom (FR)</th>
                        <th>Nom (AR)</th>
                        <th>Prénom (AR)</th>
                        <th>Date de Naissance</th>
                        <th>Date de Départ</th>
                        <th>Lieu de Naissance</th>
                        <th>Niveau Scolaire</th>
                        <th>Statut Élève</th>
                        <th>Filière</th>
                        <th>Résultats</th>
                        <th>Relevé de Notes</th>
                        <th>Date d'Ajout</th>
                        <th>Code de Position</th>
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody id="ajoutsTable">
                    <?php
                     

                    if ($num_etudiants > 0) {
                        // Affichage des ajouts dans la table
                        while ($row = $stmt->fetch(PDO::FETCH_ASSOC)) {
                            echo "<tr>";
                            echo "<td>" . htmlspecialchars($row['cen']) . "</td>";
                            echo "<td>" . htmlspecialchars($row['cin']) . "</td>";
                            echo "<td>" . htmlspecialchars($row['nom_fr']) . "</td>";
                            echo "<td>" . htmlspecialchars($row['prenom_fr']) . "</td>";
                            echo "<td>" . htmlspecialchars($row['nom_ar']) . "</td>";
                            echo "<td>" . htmlspecialchars($row['prenom_ar']) . "</td>";
                            echo "<td>" . htmlspecialchars($row['date_naissance']) . "</td>";
                            echo "<td>" . htmlspecialchars($row['date_depart_ecole']) . "</td>";
                            echo "<td>" . htmlspecialchars($row['lieu_naissance']) . "</td>";
                            echo "<td>" . htmlspecialchars($row['niveau_scolaire']) . "</td>";
                            echo "<td>" . htmlspecialchars($row['statut_eleve']) . "</td>";
                            echo "<td>" . htmlspecialchars($row['filiere']) . "</td>";
                            echo "<td>" . htmlspecialchars($row['resultats']) . "</td>";
                            echo "<td>" . htmlspecialchars($row['releve_de_notes']) . "</td>";
                            echo "<td>" . htmlspecialchars($row['date_ajout']) . "</td>";
                            echo "<td>" . htmlspecialchars($row['code_position']) . "</td>";
                         echo "<td>";
echo "<a href='generate_certificate.php?id=" . htmlspecialchars($row['id']) . "'><i class='fas fa-download'></i></a> | ";
echo "<a href='modifier.php?id=" . htmlspecialchars($row['id']) . "'><i class='fas fa-edit'></i></a> | ";
echo "<a href='supprimer.php?id=" . htmlspecialchars($row['id']) . "'><i class='fas fa-trash-alt'></i></a>";
echo "</td>";

                            echo "</tr>";
                        }
                    } else {
                        echo "<tr><td colspan='16'>Aucun ajout trouvé</td></tr>";
                    }

                    ?>
                </tbody>

                 <p class="info-bar">
    <span>Nombre d'étudiants insérés : <?php echo htmlspecialchars($num_etudiants); ?></span>

    <span class="form-actions">
        <!-- Formulaire d'import -->
        <form action="import.php" method="POST" enctype="multipart/form-data">
            <input type="file" name="excel" required class="btn btn-success"  style="background-color: white; color: #255da5;">
            <button type="submit" name="import"  style="background-color: #255da5; color: white;"><i class="fas fa-file-import"></i> Importer</button>
        </form>

        <!-- Formulaire d'export -->
        <form action="export_excel.php" method="post">
            <button type="submit" style="background-color: #255da5; color: white;"><i class="fas fa-file-export"></i> Exporter en Excel</button>
        </form>
    </span>
</p>


            </table>
        </div>
    </div>
    </section>

    <script src="script/script1.js"></script>
    <script src="script/script.js"></script>
</body>
<footer><?php include 'footer.php'; ?></footer>
</html>
