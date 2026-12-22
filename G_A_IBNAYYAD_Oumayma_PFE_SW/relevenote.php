<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <title>Notes de l'étudiant</title>
    <style>
        body {
            font-family: Arial, sans-serif;
            background-color: #f0f0f0;
            margin: 0;
            padding: 0;
        }

        .container {
            max-width: 800px;
            margin: 20px auto;
            padding: 20px;
            background-color: #fff;
            border-radius: 8px;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.1);
        }

        .container h1 {
            color: #255da5;
            text-align: center;
            margin-bottom: 20px;
        }

        form {
            display: flex;
            flex-direction: column;
        }

        label {
            color: #255da5;
            margin-bottom: 5px;
        }

        input[type="text"],
        input[type="number"],
        select {
            width: 100%;
            padding: 8px;
            font-size: 16px;
            border: 1px solid #b0b1b2;
            border-radius: 4px;
            margin-bottom: 10px;
        }

        select {
            background-color: #fff;
        }

        button[type="submit"] {
            background-color: #255da5;
            color: #fff;
            border: none;
            padding: 10px 20px;
            font-size: 18px;
            cursor: pointer;
            border-radius: 4px;
            margin-top: 10px;
        }

        button[type="submit"]:hover {
            background-color: #ff9625;
        }

        table {
            width: 100%;
            border-collapse: collapse;
            margin-bottom: 20px;
        }

        table, th, td {
            border: 1px solid #b0b1b2;
        }

        th, td {
            padding: 8px;
            text-align: left;
        }

        th {
            background-color: #255da5;
            color: white;
        }

        /* Error message style (if needed) */
        .error-message {
            background-color: #ffcccc;
            color: #cc0000;
            padding: 10px;
            margin-bottom: 15px;
            border-radius: 4px;
        }
    </style>
</head>
<body>
    <div class="sidebar">
  <?php
  session_start();
$permission = $_SESSION['permission'];
if ($permission === 'admin') {
    // Inclure le sidebar de l'administrateur
    include 'sidebar-admin.php';
} else {
    // Inclure le sidebar de l'utilisateur normal
    include 'sidebar-user.php';
}
?>

    </div>
    <div class="container">
        <a href="#" onclick="history.back(); return false;">
            <img src="images/en-arriere.png" alt="Retour" />
        </a>
        <h1>Bulletin de Notes</h1>
        <form action="process_notes.php" method="post">
            <label for="etudiant_nom">Nom de l'étudiant:</label>
            <input type="text" name="etudiant_nom" required>

            <label for="filiere">Filière:</label>
            <select name="filiere" id="filiere" required>
                <option value="DSI">Développement des Systèmes d'Information (DSI)</option>
                <option value="TC">Technico-Commerciale (TC)</option>
                <option value="SE">Sciences de l'Environnement (SE)</option>
                <option value="CG">Comptabilité et Gestion (CG)</option>
            </select>

            <div id="notes-container">
                <table>
                    <thead>
                        <tr>
                            <th>Matière</th>
                            <th>CC</th>
                            <th>Examen</th>
                        </tr>
                    </thead>
                    <tbody>
                        <!-- Les champs de notes seront générés par JavaScript -->
                    </tbody>
                </table>
            </div>

            <label for="stage1_note">Stage 1ère Année:</label>
            <input type="number" step="0.01" name="stage1_note" min="0" max="20" required>

            <label for="stage2_note">Stage 2ème Année:</label>
            <input type="number" step="0.01" name="stage2_note" min="0" max="20" required>

            <button type="submit">Générer le PDF</button>
        </form>
    </div>

    <script>
        const notesContainer = document.querySelector('#notes-container tbody');
        const filiereSelect = document.getElementById('filiere');

        const matieres = {
            'DSI': [
                { nom: 'Langue Arabe', id: 'arabe', coef: 10 },
                { nom: 'Langue Française', id: 'francais', coef: 10 },
                { nom: 'Langue Anglaise', id: 'anglais', coef: 10 },
                { nom: 'Techniques de communication', id: 'tsi', coef: 10 },
                { nom: 'Mathématiques', id: 'maths', coef: 15 },
                { nom: 'Développement d’applications informatiques', id: 'dai', coef: 45 },
                { nom: 'Conception d’applications informatiques', id: 'cai', coef: 50 },
                { nom: 'Projet de Fin d\'Études', id: 'pfe', coef: 30, unique: true }
            ],
            'TC': [
                { nom: 'Techniques des sciences industrielles', id: 'tsi', coef: 10 },
                { nom: 'Langue Arabe', id: 'arabe', coef: 10 },
                { nom: 'Langue Française', id: 'francais', coef: 10 },
                { nom: 'Langue Anglaise', id: 'anglais', coef: 10 },
                { nom: 'Espagnole', id: 'espagnole', coef: 10 },
                { nom: 'Communication Professionnelle', id: 'comm_prof', coef: 20 },
                { nom: 'Etude de cas: Economie - Droit -Management', id: 'eco_dt_mgt', coef: 30 },
                { nom: 'Epreuve Technico Commerciale', id: 'epreuve_tc', coef: 40 },
                { nom: 'Management des Activités Technico Commerciale', id: 'matc', coef: 20 },
                { nom: 'Projet de Fin d\'Études', id: 'pfe', coef: 20, unique: true }
            ],
            'SE': [
                { nom: 'Langue Arabe', id: 'arabe', coef: 10 },
                { nom: 'Langue Française', id: 'francais', coef: 10 },
                { nom: 'Langue Anglaise', id: 'anglais', coef: 10 },
                { nom: 'Communication Professionnelle', id: 'cp', coef: 10 },
                { nom: 'Electronique', id: 'elct', coef: 35 },
                { nom: 'Application sur des systèmes électroniques', id: 'ast', coef: 25 },
                { nom: 'Physique appliquée', id: 'pa', coef: 35 },
                { nom: 'Mathématiques', id: 'matc', coef: 15 },
                { nom: 'Projet de Fin d\'Études', id: 'pfe', coef: 30, unique: true }
            ],
            'CG': [
                { nom: 'Langue Arabe', id: 'arabe', coef: 10 },
                { nom: 'Langue Française', id: 'francais', coef: 10 },
                { nom: 'Langue Anglaise', id: 'anglais', coef: 10 },
                { nom: 'Communication Professionnelle (Com_Prof)', id: 'comm_prof', coef: 20 },
                { nom: 'Etude de cas: Economie - Droit - Management (Eco/Dt/Mgt)', id: 'eco_dt_mgt', coef: 30 },
                { nom: 'Production des documents comptables et financiers', id: 'prod_doc', coef: 35 },
                { nom: 'Analyse des documents financiers, analyse et contrôle des coûts', id: 'analyse_doc', coef: 35 },
                { nom: 'Activités professionnelles de synthèse', id: 'act_prof', coef: 20 },
                { nom: 'Informatique de gestion', id: 'info_gestion', coef: 20 }
            ]
        };

        function generateNotesFields(filiere) {
            notesContainer.innerHTML = '';
            matieres[filiere].forEach(matiere => {
                notesContainer.innerHTML += `
                    <tr>
                        <td>${matiere.nom}</td>
                        <td><input type="number" step="0.01" name="notes[${matiere.id}][cc]" min="0" max="20" required></td>
                        <td><input type="number" step="0.01" name="notes[${matiere.id}][ex]" min="0" max="20" required></td>
                    </tr>
                `;
            });
        }

        filiereSelect.addEventListener('change', (e) => {
            generateNotesFields(e.target.value);
        });

        // Génère les champs de notes pour la filière par défaut (DSI)
        generateNotesFields(filiereSelect.value);
    </script>
</body>
</html>
