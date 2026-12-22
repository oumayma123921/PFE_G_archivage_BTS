<?php
$emailError = '';
if ($_SERVER["REQUEST_METHOD"] == "POST") {
   include 'db_connect.php';

    $email = mysqli_real_escape_string($conn, $_POST['email']);
    $password = mysqli_real_escape_string($conn, $_POST['password']);
    $permission = mysqli_real_escape_string($conn, $_POST['permission']);
    $nom = mysqli_real_escape_string($conn, $_POST['nom']);
    $prenom = mysqli_real_escape_string($conn, $_POST['prenom']);

    if (!filter_var($email, FILTER_VALIDATE_EMAIL)) {
        $emailError = "L'email n'est pas valide.";
    } elseif (strlen($password) < 8 || strlen($password) > 12) {
        $passwordError = "Le mot de passe doit être entre 8 et 12 caractères.";
    } else {
        $sql_check = "SELECT * FROM users WHERE email='$email'";
        $result_check = $conn->query($sql_check);

        if ($result_check->num_rows > 0) {
            $emailError = "Un utilisateur avec cet email existe déjà.";
        } else {
            $sql = "INSERT INTO users (email, password, permission, nom, prenom) VALUES ('$email', '$password', '$permission', '$nom', '$prenom')";
            if ($conn->query($sql) === TRUE) {
                echo "Utilisateur ajouté avec succès";
                header('Location: liste_utilisateurs.php');
                exit();
            } else {
                echo "Erreur lors de l'ajout de l'utilisateur: " . $conn->error;
            }
        }
    }

    $conn->close();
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
    <link rel="stylesheet" href="style/ajouterutilisateur.css">
         
    <title>ajouter un utilisateur</title> 
</head>
<body>
       <div class="sidebar">
  <?php



    include 'sidebar-admin.php';

?>

    </div>
    <div class="container">
       <a href="#" onclick="history.back(); return false;">
            <img src="images/en-arriere.png" alt="Retour" />
        </a>
        <div class="forms">

            <div class="form signup">
                <span class="title">ajouter un utilisateur</span>

                <form action="ajouter_utilisateur.php" method="post" onsubmit="return validateForm()">
                    <div class="input-field">
                        <input type="text" placeholder="Entrer le nom d'utilisateur" id="nom" name="nom" required>
                        <i class="uil uil-user"></i>
                    </div>
                    <div class="input-field">
                        <input type="text" placeholder="Entrer le prenom d'utilisateur" id="prenom" name="prenom" required>
                        <i class="uil uil-envelope icon"></i>
                    </div>
                    <div class="input-field">
                        <input type="text" placeholder="Entrer l'email d'utilisateur" id="email" name="email" required>
                        <i class="uil uil-envelope icon"></i>
                    </div>
                    <div id="emailError" class="error-message" style="color: red;">
                        <?php if (!empty($emailError)) echo $emailError; ?>
                    </div>
                    <div class="input-field">
                        <input type="password" class="password" id="password" name="password" placeholder="Créer un mot de passe" required>
                        <i class="uil uil-lock icon"></i>
                    </div>
                    <div id="passwordError" class="error-message" style="color: red;"></div>
                    <br>
                    <div class="radiobox">
                        <label for="permission">Permission:</label>
                        <span style="margin-left: 30px;"></span>
                        <input type="radio" id="admin" name="permission" value="admin" required>
                        <label for="admin">Admin</label>
                        <span style="margin-left: 40px;"></span>
                        <input type="radio" id="utilisateur" name="permission" value="utilisateur" required>
                        <label for="utilisateur">Utilisateur</label>
                    </div>

                    <div class="input-field button">
                       <input type="submit" value="Envoyer">
                    </div>
                </form>
            </div>
        </div>
    </div>

    <script>
        function validateEmail(email) {
            var re = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
            return re.test(email);
        }

        function validateForm() {
            var password = document.getElementById("password").value;
            var email = document.getElementById("email").value;
            var passwordError = document.getElementById("passwordError");
            var emailError = document.getElementById("emailError");

            var isValid = true;

            if (!validateEmail(email)) {
                emailError.textContent = "L'email n'est pas valide.";
                emailError.style.color = "red";
                isValid = false;
            } else {
                emailError.textContent = ""; // Clear the error message if validation passes
            }

            if (password.length < 8 || password.length > 12) {
                passwordError.textContent = "Le mot de passe doit être entre 8 et 12 caractères.";
                passwordError.style.color = "red";
                isValid = false;
            } else {
                passwordError.textContent = ""; // Clear the error message if validation passes
            }

            return isValid;
        }
    </script>

</body>

</html>
