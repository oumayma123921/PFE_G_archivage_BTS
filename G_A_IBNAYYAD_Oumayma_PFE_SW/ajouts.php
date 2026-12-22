<?php
session_start();
include 'db_connect.php';

$user_id = $_SESSION['user_id']; // Récupérer l'ID de l'utilisateur connecté

$dateFilter = isset($_GET['date']) ? $_GET['date'] : '';

$sql = "SELECT * FROM etudiant WHERE user_id='$user_id'";


if ($dateFilter) {
    $sql .= " AND DATE(date_ajout) = '$dateFilter'";
}

$result = $conn->query($sql);
?>
<!DOCTYPE html>
<html lang="en" dir="ltr">
<head>
    <meta charset="UTF-8" />
    <title>liste</title>
    <link rel="stylesheet" href="Style/styleaccueil.css" />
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
        
        h1 {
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
            background-color:#255da5;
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
  background-color: #ff9625;
  color: #fff;
  cursor: pointer;
  border: none;
  transition: background-color 0.3s ease;
}

.filters button:hover {
  background-color: #255da5;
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
       
        <h1> <a href="#" onclick="history.back(); return false;">
            <img src="images/en-arriere.png" alt="Retour" />
        </a>Liste des Ajouts</h1>

        <div class="filters">
            <input type="text" placeholder="Rechercher..." id="searchInput">
            <label for="dateFilter">Filtrer par Date:</label>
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
                        <th>Actions</th>
                    </tr>
                </thead>
                <tbody id="ajoutsTable">
                    <?php
                    if ($result->num_rows > 0) {
                        while ($row = $result->fetch_assoc()) {
                            echo "<tr>";
                            echo "<td>" . $row['cen'] . "</td>";
                            echo "<td>" . $row['cin'] . "</td>";
                            echo "<td>" . $row['nom_fr'] . "</td>";
                            echo "<td>" . $row['prenom_fr'] . "</td>";
                            echo "<td>" . $row['nom_ar'] . "</td>";
                            echo "<td>" . $row['prenom_ar'] . "</td>";
                            echo "<td>" . $row['date_naissance'] . "</td>";
                            echo "<td>" . $row['date_depart_ecole'] . "</td>";
                            echo "<td>" . $row['lieu_naissance'] . "</td>";
                            echo "<td>" . $row['niveau_scolaire'] . "</td>";
                            echo "<td>" . $row['statut_eleve'] . "</td>";
                            echo "<td>";
echo "<a href='generate_certificate.php?id=" . htmlspecialchars($row['id']) . "'><i class='fas fa-download'></i></a> | ";
echo "<a href='modifier.php?id=" . htmlspecialchars($row['id']) . "'><i class='fas fa-edit'></i></a> | ";
echo "<a href='supprimer.php?id=" . htmlspecialchars($row['id']) . "'><i class='fas fa-trash-alt'></i></a>";
echo "</td>";
                            echo "</tr>";
                        }
                    } else {
                        echo "<tr><td colspan='12'>Aucun ajout trouvé</td></tr>";
                    }
                    $conn->close();
                    ?>
                </tbody>
            </table>
        </div>
    </div>
    </section>

    <script src="script/script1.js"></script>
    <script src="script/script.js"></script>
</body>
<footer><?php include 'footer.php'; ?></footer>
</html>
