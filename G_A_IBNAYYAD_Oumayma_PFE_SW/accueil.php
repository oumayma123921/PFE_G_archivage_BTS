<?php
session_start();
if (!isset($_SESSION['loggedin']) || $_SESSION['loggedin'] !== true) {
    header('Location: login.php');
    exit;
}

$permission = $_SESSION['permission'];
if ($permission === 'admin') {
    include 'admin_accueil.php';
} else {
    include 'user_accueil.php';
}
?>
