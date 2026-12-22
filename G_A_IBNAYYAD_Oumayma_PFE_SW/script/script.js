function checkFileType() {
    var releveFile = document.getElementById("releve_de_notes").files[0];
    var resultatsFile = document.getElementById("resultats").files[0];

    var releveFileType = releveFile.type;
    var resultatsFileType = resultatsFile.type;

    if (releveFileType !== "application/pdf" || resultatsFileType !== "application/pdf") {
        alert("Seuls les fichiers PDF sont autorisés.");
        // Réinitialiser les champs de fichier pour que l'utilisateur puisse sélectionner à nouveau
        document.getElementById("releve_de_notes").value = "";
        document.getElementById("resultats").value = "";
    }
}


document.getElementById('filterButton').addEventListener('click', function() {
            const dateFilter = document.getElementById('dateFilter').value;
            window.location.href = `?date=${dateFilter}`;
        });

        document.getElementById('searchInput').addEventListener('input', function() {
            const query = this.value.toLowerCase();
            const rows = document.querySelectorAll('#ajoutsTable tr');

            rows.forEach(row => {
                const cells = row.querySelectorAll('td');
                let match = false;
                cells.forEach(cell => {
                    if (cell.textContent.toLowerCase().includes(query)) {
                        match = true;
                    }
                });
                row.style.display = match ? '' : 'none';
            });
        });

        // Fonction pour filtrer les caractères arabes
        function filterArabic(input) {
            input.value = input.value.replace(/[^\u0600-\u06FF\s]/g, '');
        }
    
