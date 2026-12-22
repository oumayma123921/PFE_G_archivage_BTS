<?php

// Database connection parameters
$dbHost = "localhost"; // Hostname or IP address of the database server
$dbUsername = "root"; // MySQL username
$dbPassword = ""; // MySQL password
$dbName = "archivagebts"; // Database name

// Create connection
$conn = new mysqli($dbHost, $dbUsername, $dbPassword, $dbName);

// Check connection
if ($conn->connect_error) {
  die("Connection failed: " . $conn->connect_error);
}

// Set character set to UTF-8 for proper encoding of Arabic characters
$conn->set_charset("utf8");
