<?php
require 'vendor/autoload.php';

use PhpOffice\PhpSpreadsheet\Spreadsheet;
use PhpOffice\PhpSpreadsheet\Writer\Xlsx;

$host = 'localhost';
$db = 'archivagebts';
$user = 'root';
$pass = '';
$charset = 'utf8mb4';

$dsn = "mysql:host=$host;dbname=$db;charset=$charset";
$options = [
    PDO::ATTR_ERRMODE            => PDO::ERRMODE_EXCEPTION,
    PDO::ATTR_DEFAULT_FETCH_MODE => PDO::FETCH_ASSOC,
    PDO::ATTR_EMULATE_PREPARES   => false,
];

try {
    $pdo = new PDO($dsn, $user, $pass, $options);
} catch (\PDOException $e) {
    throw new \PDOException($e->getMessage(), (int)$e->getCode());
}

$stmt = $pdo->query('SELECT * FROM etudiant');
$etudiants = $stmt->fetchAll();

$spreadsheet = new Spreadsheet();
$sheet = $spreadsheet->getActiveSheet();

// Entêtes des colonnes sans 'id' et 'error'
$columns = [
    'cen', 'cin', 'nom_fr', 'prenom_fr', 'nom_ar', 'prenom_ar', 
    'date_naissance', 'date_depart_ecole', 'lieu_naissance', 'niveau_scolaire', 
    'aide_sociale', 'statut_eleve', 'langues_etrangeres', 'user_id', 
    'filiere', 'resultats', 'releve_de_notes', 'date_ajout'
];
$columnIndex = 1;
foreach ($columns as $column) {
    $sheet->setCellValueByColumnAndRow($columnIndex, 1, $column);
    $columnIndex++;
}

// Données des étudiants sans 'id' et 'error'
$rowIndex = 2;
foreach ($etudiants as $etudiant) {
    $columnIndex = 1;
    foreach ($etudiant as $key => $value) {
        if ($key !== 'id' && $key !== 'error') { // Exclure les colonnes 'id' et 'error'
            $sheet->setCellValueByColumnAndRow($columnIndex, $rowIndex, $value);
            $columnIndex++;
        }
    }
    $rowIndex++;
}

$writer = new Xlsx($spreadsheet);
$filename = 'etudiants.xlsx';

header('Content-Type: application/vnd.openxmlformats-officedocument.spreadsheetml.sheet');
header('Content-Disposition: attachment;filename="' . $filename . '"');
header('Cache-Control: max-age=0');
$writer->save('php://output');
exit;
?>
