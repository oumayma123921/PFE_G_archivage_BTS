<!DOCTYPE html>
<html>
<head>
    <meta charset="utf-8">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="stylesheet" href="Style/accueil.css" />
    <link href="https://unpkg.com/boxicons@2.0.7/css/boxicons.min.css" rel="stylesheet" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title></title>
</head>
<body>
<div class="sidebar">
        <div class="logo-details">
            <!--<i class="bx bxl-c-plus-plus icon"></i>
            <div class="logo_name">CodingLab</div>-->


            <i class="bx bx-menu" id="btn"></i>
        </div>
        <ul class="nav-list">
            <li>
            <a href="accueil.php">

                <i ><svg xmlns="http://www.w3.org/2000/svg" height="24px" viewBox="0 -960 960 960" width="24px" fill="#e8eaed"><path d="M240-200h120v-240h240v240h120v-360L480-740 240-560v360Zm-80 80v-480l320-240 320 240v480H520v-240h-80v240H160Zm320-350Z"/></svg></i>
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
            <i ><svg xmlns="http://www.w3.org/2000/svg" height="24px" viewBox="0 -960 960 960" width="24px" fill="#e8eaed"><path d="M320-240h320v-80H320v80Zm0-160h320v-80H320v80ZM240-80q-33 0-56.5-23.5T160-160v-640q0-33 23.5-56.5T240-880h320l240 240v480q0 33-23.5 56.5T720-80H240Zm280-520v-200H240v640h480v-440H520ZM240-800v200-200 640-640Z"/></svg></i>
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
    <script src="script/script1.js"></script>
</body>
</html>