<?php
session_start();
include 'db_connect.php';

$errorMessage = ""; // Variable pour stocker le message d'erreur

if ($_SERVER["REQUEST_METHOD"] == "POST") {
    $email = $_POST['email'];
    $password = $_POST['password'];

    $email = mysqli_real_escape_string($conn, $email);
    $password = mysqli_real_escape_string($conn, $password);

    $sql = "SELECT * FROM users WHERE email='$email' AND password='$password'";
    $result = $conn->query($sql);

    if ($result->num_rows > 0) {
        $user = $result->fetch_assoc();
        $_SESSION['loggedin'] = true;
        $_SESSION['email'] = $email;
        $_SESSION['user_id'] = $user['id'];
        $_SESSION['permission'] = $user['permission']; // Enregistrez les permissions dans la session
        // Enregistrer la date de connexion

// Définir le fuseau horaire pour l'Afrique/Maroc
date_default_timezone_set('Africa/Casablanca');

// Obtenir la date et l'heure actuelle
$currentDateTime = date('Y-m-d H:i:s');

// Afficher la date et l'heure
echo "Date et heure actuelles : " . $currentDateTime;


    $userId = $user['id'];
    $loginDate = date('Y-m-d H:i:s');
    $updateLoginDateSql = "UPDATE users SET login_date='$loginDate' WHERE id='$userId'";
    $conn->query($updateLoginDateSql);
        header('Location: accueil.php');
        exit;
    } else {
        $errorMessage = "Identifiants invalides"; // Définir le message d'erreur
    }
}
?>
<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    
    <!-- ===== Iconscout CSS ===== -->
    <link rel="stylesheet" href="https://unicons.iconscout.com/release/v4.0.0/css/line.css">

    <!-- ===== CSS ===== -->
    <link rel="stylesheet" href="style/login.css">

         
    <title>Login</title> 
</head>
<body>
    <div class="container">
        <header>
            <div class="logo">
                <img src="images/logoo.png" alt="Logo">
            </div>
        </header>
        <div class="forms">
            <div class="form">
                <span class="title">Login</span>
                <form action="<?php echo htmlspecialchars($_SERVER["PHP_SELF"]); ?>" method="post">
                    <div class="input-field">
                        <input type="text" id="email" name="email" placeholder="Entrer votre email" required>
                        <i class="uil uil-envelope icon"></i>
                    </div>
                    <div class="input-field">
                        <input type="password" class="password" id="password" name="password"placeholder="Entrer votre mot de passe" required>
                        <i class="uil uil-lock icon"></i>
                        <i class="uil uil-eye-slash showHidePw"></i>
                    </div>
                    <div class="input-field button">
                        <input type="submit" value="Se connecter">
                    </div>
                    
                    <!-- Affichage du message d'erreur -->
                    <?php if(!empty($errorMessage)): ?>
                        <p style="color: red;"><?php echo $errorMessage; ?></p>
                    <?php endif; ?>
                </form>
            </div>
        </div>
    </div>
    <script src="script/scriptlogin.js"></script> 
</body>
</html>
