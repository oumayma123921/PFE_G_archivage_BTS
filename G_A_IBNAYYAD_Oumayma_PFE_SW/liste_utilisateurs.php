<!DOCTYPE html>
<html lang="en" dir="ltr">
<head>
    <meta charset="UTF-8" />
    <title>Accueil</title>
    <link href="https://unpkg.com/boxicons@2.0.7/css/boxicons.min.css" rel="stylesheet" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <style>
        body {
            padding: 0;
            margin: 0;
            font-family: Verdana, Geneva, Tahoma, sans-serif;
        }

        .container {
            padding: 20px;
        }

        table {
            margin: 0 auto;
            border-collapse: collapse;
            width: 80%;
            border: 1px solid #bdc3c7;
            box-shadow: 2px 2px 12px rgba(0, 0, 0, 0.2), -1px -1px 8px rgba(0, 0, 0, 0.2);
        }

        th, td {
            padding: 12px;
            text-align: left;
            border-bottom: 1px solid #ddd;
        }

        th {
            background-color: #255da5;
            color: #fff;
        }

        tr:hover {
            background-color: #f5f5f5;
            transform: scale(1.02);
            box-shadow: 2px 2px 12px rgba(0, 0, 0, 0.2), -1px -1px 8px rgba(0, 0, 0, 0.2);
        }

        h1 {
            font-weight: 600;
            text-align: center;
            background-color: #255da5;
            color: #fff;
            padding: 10px 0;
            margin: 0;
        }

        .form-container {
            text-align: center;
            margin: 20px 0;
        }

        
        @media only screen and (max-width: 768px) {
            table {
                width: 90%;
            }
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

.filters form {
  display: flex;
  align-items: center;
  gap: 10px;
}

.filters label {
  font-size: 16px;
  color: #333;
  font-weight: 500;
}

.filters input[type="text"],
.filters select,
.filters input[type="submit"] {
  padding: 8px 12px;
  border-radius: 5px;
  border: 1px solid #ddd;
  font-size: 16px;
}

.filters input[type="text"],
.filters select {
  flex: 1;
}

.filters input[type="submit"] {
  background-color: #ff9625;
  color: #fff;
  cursor: pointer;
  border: none;
  transition: background-color 0.3s ease;
}

.filters input[type="submit"]:hover {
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

  .filters form {
    flex-direction: column;
    width: 100%;
  }

  .filters input[type="text"],
  .filters select,
  .filters input[type="submit"] {
    width: 100%;
  }
}



    </style>
</head>
<body>
    <div class="sidebar">
        <?php include 'sidebar-admin.php'; ?>
    </div>
    <section class="home-section">
        
        <div class="container">
            
            <h1><a href="#" onclick="history.back(); return false;">
                <img src="images/en-arriere.png" alt="Retour" />
            </a>Liste des utilisateurs</h1>
            <div class="filters">
                <form method="get" action="<?php echo $_SERVER['PHP_SELF']; ?>">
                    <label for="search-email"></label>
                    <input type="text" id="search-email" name="search-email" placeholder="Entrez l'email...">
                    <label for="filter-month"></label>
                    <select id="filter-month" name="filter-month">
    <option value="">Tous les mois</option>
    <option value="01">Janvier</option>
    <option value="02">Février</option>
    <option value="03">Mars</option>
    <option value="04">Avril</option>
    <option value="05">Mai</option>
    <option value="06">Juin</option>
    <option value="07">Juillet</option>
    <option value="08">Août</option>
    <option value="09">Septembre</option>
    <option value="10">Octobre</option>
    <option value="11">Novembre</option>
    <option value="12">Décembre</option>
</select>


        <label for="filter-permission">Filtrer par permission :</label>
        <select id="filter-permission" name="filter-permission">
            <option value="">Tous</option>
            <option value="admin">Administrateur</option>
            <option value="utilisateur">Utilisateur</option>
        </select>
                    <input type="submit" value="Rechercher">
                </form>
            </div>
            <?php
                include 'db_connect.php';

                $searchEmail = isset($_GET['search-email']) ? $_GET['search-email'] : '';
                $filterMonth = isset($_GET['filter-month']) ? $_GET['filter-month'] : '';
                $currentMonth = date('m');

    // Votre code de connexion à la base de données et de requête
    $sql = "SELECT users.email, 
               COUNT(etudiant.date_ajout) AS total_ajouts,
               SUM(CASE WHEN DAYOFWEEK(etudiant.date_ajout) = 2 THEN 1 ELSE 0 END) AS lundi,
               SUM(CASE WHEN DAYOFWEEK(etudiant.date_ajout) = 3 THEN 1 ELSE 0 END) AS mardi,
               SUM(CASE WHEN DAYOFWEEK(etudiant.date_ajout) = 4 THEN 1 ELSE 0 END) AS mercredi,
               SUM(CASE WHEN DAYOFWEEK(etudiant.date_ajout) = 5 THEN 1 ELSE 0 END) AS jeudi,
               SUM(CASE WHEN DAYOFWEEK(etudiant.date_ajout) = 6 THEN 1 ELSE 0 END) AS vendredi,
               SUM(CASE WHEN DAYOFWEEK(etudiant.date_ajout) = 7 THEN 1 ELSE 0 END) AS samedi,
               SUM(CASE WHEN MONTH(etudiant.date_ajout) = $currentMonth THEN 1 ELSE 0 END) AS total_moisannee,
               users.login_date,
               users.logout_date
        FROM users
        LEFT JOIN etudiant ON users.id = etudiant.user_id
        WHERE 1"; // Utilisation de WHERE 1 pour démarrer la clause WHERE

if (!empty($searchEmail)) {
    $sql .= " AND users.email LIKE '%$searchEmail%'";
}

if (!empty($filterMonth)) {
    $sql .= " AND MONTH(etudiant.date_ajout) = '$filterMonth'";
}

// Filtrage par permission
$filterPermission = isset($_GET['filter-permission']) ? $_GET['filter-permission'] : '';

if (!empty($filterPermission)) {
    $sql .= " AND users.permission = '$filterPermission'";
}

$sql .= " GROUP BY users.email";

    
    $result = $conn->query($sql);
    
    if ($result->num_rows > 0) {
        echo "<table><tr id='header'>
                <th>Email</th><th>Lundi</th><th>Mardi</th><th>Mercredi</th><th>Jeudi</th><th>Vendredi</th><th>Samedi</th><th>Total Ajouts</th><th>Total Mois</th><th>Date de Connexion</th><th>Date de Déconnexion</th>
              </tr>";
        while ($row = $result->fetch_assoc()) {
            echo "<tr>
                    <td>" . htmlspecialchars($row["email"]) . "</td>
                    <td>" . $row["lundi"] . "</td>
                    <td>" . $row["mardi"] . "</td>
                    <td>" . $row["mercredi"] . "</td>
                    <td>" . $row["jeudi"] . "</td>
                    <td>" . $row["vendredi"] . "</td>
                    <td>" . $row["samedi"] . "</td>
                    <td>" . $row["total_ajouts"] . "</td>
                    <td>" . $row["total_moisannee"] . "</td>
                    <td>" . $row["login_date"] . "</td>
                    <td>" . $row["logout_date"] . "</td>
                  </tr>";
        }
        echo "</table>";
    } else {
        echo "Aucun résultat trouvé.";
    }
    $conn->close();
?>

        </div>
    </section>
    <script src="script/script1.js"></script>
    <script src="script/script.js"></script>
</body>
<footer><center><?php include 'footer.php'; ?></center></footer>
</html>
