<?php
// Définir le fuseau horaire sur Africa/Casablanca (pour Fès)
date_default_timezone_set('Africa/Casablanca');

// Démarre la session
session_start();

// Détails de connexion à la base de données
include 'db_connect.php';

// Vérifier si le bouton de confirmation a été cliqué
if (isset($_POST['confirm'])) {
    // Récupérer l'ID de l'utilisateur à partir de la session
    $userId = $_SESSION['user_id'];

    // Mettre à jour la date de déconnexion dans la base de données
    $logoutDate = date("Y-m-d H:i:s");
    $sql = "UPDATE users SET logout_date = '$logoutDate' WHERE id = '$userId'";

    if ($conn->query($sql) === TRUE) {
        // Déconnexion de l'utilisateur : effacer toutes les données de session
        session_unset();
        session_destroy();

        // Redirection vers la page de connexion
        header("Location: login.php");
        exit();
    } else {
        echo "Error updating record: " . $conn->error;
    }
} elseif (isset($_POST['cancel'])) {
    // Si le bouton Annuler a été cliqué, rediriger simplement l'utilisateur vers une autre page
    header("Location: accueil.php"); // Vous pouvez rediriger vers n'importe quelle autre page
    exit();
}

$conn->close();
?>
<!DOCTYPE html>
<html lang="fr">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Déconnexion</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: rgba(0, 0, 0, 0.5); /* Ajout d'un fond semi-transparent */
            margin: 0;
            padding: 0;
            display: flex;
            justify-content: center;
            align-items: center;
            height: 100vh;
        }

        .dialog-box {
            width: 400px;
            background-color: #fff;
            border-radius: 8px;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
            padding: 20px;
            position: relative;
        }

        h2 {
            margin-top: 0;
            color: #333;
        }

        p {
            color: #666;
        }

        form {
            margin-top: 20px;
            display: flex;
            justify-content: space-between;
        }

        input[type="submit"] {
            padding: 10px 20px;
            background-color: #ff9625;
            color: #fff;
            border: none;
            border-radius: 5px;
            cursor: pointer;
            transition: background-color 0.3s ease;
        }

        input[type="submit"]:hover {
            background-color: #255da5;
        }
    </style>
</head>
<body>
    <div class="dialog-box">
        
        <h2><a href="#" onclick="history.back(); return false;">
            <img src="images/en-arriere.png" alt="Retour" />
        </a>Confirmation de déconnexion</h2>
        <p>Êtes-vous sûr de vouloir vous déconnecter ?</p>
        <form action="deconnecter.php" method="post">
            <input type="submit" name="confirm" value="Oui">
            <input type="submit" name="cancel" value="Annuler">
        </form>
    </div>
</body>
</html>
