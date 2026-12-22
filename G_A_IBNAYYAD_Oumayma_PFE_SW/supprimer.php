<?php
if (isset($_GET['id'])) {
    $id = $_GET['id'];

    include 'db_connect.php';

    $sql = "DELETE FROM etudiant WHERE id='$id'";

    if ($conn->query($sql) === TRUE) {
        header("Location:ajouts.php");
        exit();
    } else {
        echo "Erreur: " . $sql . "<br>" . $conn->error;
    }

    $conn->close();
}
?>
