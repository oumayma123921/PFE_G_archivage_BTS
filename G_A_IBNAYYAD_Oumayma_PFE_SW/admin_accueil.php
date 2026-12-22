<?php
include 'db_connect.php';
$email = $_SESSION['email'];
$sql = "SELECT nom, prenom FROM users WHERE email='$email'";
$result = $conn->query($sql);

if ($result->num_rows > 0) {
    $admin = $result->fetch_assoc();
    $nomAdmin = $admin['nom'];
    $prenomAdmin = $admin['prenom'];
} else {
    header('Location: login.php');
    exit;
}

// Récupérer la liste des admins
$sqlAdmins = "SELECT nom, prenom FROM users WHERE permission='admin'";
$resultAdmins = $conn->query($sqlAdmins);
$admins = [];
if ($resultAdmins->num_rows > 0) {
    while ($row = $resultAdmins->fetch_assoc()) {
        $admins[] = $row;
    }
}

$conn->close();
?>
<!DOCTYPE html>
<html lang="en" dir="ltr">
<head>
    <meta charset="UTF-8" />
    <title>Accueil</title>
    <link rel="stylesheet" href="Style/accueil.css" />
    <link href="https://unpkg.com/boxicons@2.0.7/css/boxicons.min.css" rel="stylesheet" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <style>
        /* CSS additionnel */
        .logo-left {
            position: absolute;
            top: 10px;
            width: 350px; /* Ajuster la largeur selon vos besoins */
            height: auto;
            z-index: 100; /* Assure que les logos restent au-dessus du contenu */
        }
        .logo-right {
            position: absolute;
            top: 10px;
            width: 150px; /* Ajuster la largeur selon vos besoins */
            height: auto;
            z-index: 100; /* Assure que les logos restent au-dessus du contenu */
        }

        .logo-left img, .logo-right img {
            max-width: 100%;
            height: auto;
        }

        .home-section {
            padding-top: 200px; /* Pour éviter que le contenu ne soit masqué par les logos */
            text-align: center; /* Centrer le contenu */
        }

        .content {
            display: flex;
            align-items: center;
            justify-content: center;
            padding: 20px;
        }

        .text {
            max-width: 50%;
            text-align: left;
        }

        .image {
            max-width: 50%;
            text-align: right;
        }

        .image img {
            max-width: 100%;
            height: auto;
        }
    </style>
</head>
<body>
    <div class="sidebar">
        <div class="logo-details">
           
            <i class="bx bx-menu" id="btn"></i>
        </div>
        <ul class="nav-list">
            <li>
                <a href="accueil.php">
                    <i>
                        <svg xmlns="http://www.w3.org/2000/svg" height="24px" viewBox="0 -960 960 960" width="24px" fill="#e8eaed">
                            <path d="M240-200h120v-240h240v240h120v-360L480-740 240-560v360Zm-80 80v-480l320-240 320 240v480H520v-240h-80v240H160Zm320-350Z"/>
                        </svg>
                    </i>
                    <span class="links_name">Accueil</span>
                </a>
                <span class="tooltip">Accueil</span>
            </li>
            <li>
                <a href="ajouter_utilisateur.php">
                    <i class="bx bx-user"></i>
                    <span class="links_name">Ajouter un utilisateur</span>
                </a>
                <span class="tooltip">Ajouter un utilisateur</span>
            </li>
            <li>
                <a href="liste_utilisateurs.php">
                    <i class='bx bx-list-ul'></i>
                    <span class="links_name">Liste des utilisateurs</span>
                </a>
                <span class="tooltip">Liste des utilisateurs</span>
            </li>
            <li>
                <a href="ajouter_etudiant.php">
                    <i class='bx bxs-file-plus'></i>
                    <span class="links_name">Ajouter un etudiant</span>
                </a>
                <span class="tooltip">Ajouter un etudiant</span>
            </li>
            <li>
                <a href="ajouts.php">
                    <i class="bx bx-folder"></i>
                    <span class="links_name">Mes ajouts</span>
                </a>
                <span class="tooltip">Mes ajouts</span>
            </li>
            <li>
                <a href="listeretudiants.php">
                    <i class='bx bx-list-ul'></i>
                    <span class="links_name">Liste des etudiants</span>
                </a>
                <span class="tooltip">Liste des etudiants</span>
            </li>
            <li>
                <a href="relevenote.php">
                    <i>
                        <svg xmlns="http://www.w3.org/2000/svg" height="24px" viewBox="0 -960 960 960" width="24px" fill="#e8eaed">
                            <path d="M320-240h320v-80H320v80Zm0-160h320v-80H320v80ZM240-80q-33 0-56.5-23.5T160-160v-640q0-33 23.5-56.5T240-880h320l240 240v480q0 33-23.5 56.5T720-80H240Zm280-520v-200H240v640h480v-440H520ZM240-800v200-200 640-640Z"/>
                        </svg>
                    </i>
                    <span class="links_name">Releve de notes S4</span>
                </a>
                <span class="tooltip">Releve de notes S4</span>
            </li>
            <li class="profile">
                <div class="profile-details">
                    <!--<img src="profile.jpg" alt="profileImg" />-->
                    <div class="name_job">
                        <div class="name">
                            <div>
                                <h4><?php echo htmlspecialchars($nomAdmin); ?> <?php echo htmlspecialchars($prenomAdmin); ?></h4>
                                <!--<p>Administrateur</p>-->
                            </div>
                        </div>
                        <div class="job">Administrateur</div>
                    </div>
                </div>
                <a href="deconnecter.php">
                    <i class="bx bx-log-out" id="log_out"></i>
                </a>
            </li>
        </ul>
    </div>
    <section class="home-section">
        <div class="logo-left">
            <img src="images/logoo.png" alt="Logo Gauche">
        </div>
        <div class="logo-right">
            <img src="images/bts.png" alt="Logo Droite">
        </div>
        
        <div class="content">
            <div class="text">
                <h2>Bienvenue sur l'espace administrateur</h2>
                <p class="highlighted">Ici, vous pouvez gérer les étudiants, les utilisateurs.</p>

            </div>
            <div class="image">
                <img src="images/accueil3.png" alt="Image d'accueil">
            </div>
        </div>

        
    </section>

    <script src="script/script1.js"></script>
    <footer><center><?php include 'footer.php'; ?></center></footer>
</body>
</html>
