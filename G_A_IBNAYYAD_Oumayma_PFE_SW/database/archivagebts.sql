-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Hôte : 127.0.0.1
-- Généré le : mer. 26 juin 2024 à 17:41
-- Version du serveur : 10.4.32-MariaDB
-- Version de PHP : 8.2.4

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de données : `archivagebts`
--

-- --------------------------------------------------------

--
-- Structure de la table `certificat`
--

CREATE TABLE `certificat` (
  `id` int(11) NOT NULL,
  `etudiant_id` int(11) DEFAULT NULL,
  `num_certificat` varchar(255) DEFAULT NULL,
  `annee_scolaire` varchar(9) DEFAULT NULL,
  `date_creation` date DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Déchargement des données de la table `certificat`
--

INSERT INTO `certificat` (`id`, `etudiant_id`, `num_certificat`, `annee_scolaire`, `date_creation`) VALUES
(1, 14, '2023/2024/001', '2023/2024', '2024-06-14'),
(2, 14, '2023/2024/002', '2023/2024', '2024-06-14'),
(3, 14, '2023/2024/003', '2023/2024', '2024-06-14'),
(4, 24, '2023/2024/004', '2023/2024', '2024-06-14'),
(5, 14, '2023/2024/005', '2023/2024', '2024-06-14'),
(6, 24, '2023/2024/006', '2023/2024', '2024-06-14'),
(7, 24, '2023/2024/007', '2023/2024', '2024-06-14'),
(8, 24, '2023/2024/008', '2023/2024', '2024-06-14'),
(9, 24, '2023/2024/009', '2023/2024', '2024-06-14'),
(10, 24, '2023/2024/010', '2023/2024', '2024-06-14'),
(11, 24, '2023/2024/011', '2023/2024', '2024-06-14'),
(12, 24, '2023/2024/012', '2023/2024', '2024-06-14'),
(13, 4, '2023/2024/013', '2023/2024', '2024-06-14'),
(14, 24, '2023/2024/014', '2023/2024', '2024-06-14'),
(15, 4, '2023/2024/015', '2023/2024', '2024-06-14'),
(16, 124, '2023/2024/016', '2023/2024', '2024-06-20'),
(17, 124, '2023/2024/017', '2023/2024', '2024-06-21'),
(18, 130, '2023/2024/018', '2023/2024', '2024-06-24'),
(19, 135, '2023/2024/019', '2023/2024', '2024-06-25'),
(20, 132, '2023/2024/020', '2023/2024', '2024-06-25'),
(21, 130, '2023/2024/021', '2023/2024', '2024-06-26'),
(22, 142, '2023/2024/022', '2023/2024', '2024-06-26'),
(23, 142, '2023/2024/023', '2023/2024', '2024-06-26');

-- --------------------------------------------------------

--
-- Structure de la table `etudiant`
--

CREATE TABLE `etudiant` (
  `id` int(11) NOT NULL,
  `cen` varchar(20) NOT NULL,
  `cin` varchar(20) NOT NULL,
  `nom_fr` varchar(100) NOT NULL,
  `prenom_fr` varchar(100) NOT NULL,
  `nom_ar` varchar(100) NOT NULL,
  `prenom_ar` varchar(100) NOT NULL,
  `date_naissance` date NOT NULL,
  `date_depart_ecole` date NOT NULL,
  `lieu_naissance` varchar(100) NOT NULL,
  `niveau_scolaire` varchar(50) NOT NULL,
  `aide_sociale` varchar(50) NOT NULL,
  `statut_eleve` varchar(50) NOT NULL,
  `langues_etrangeres` varchar(255) NOT NULL,
  `user_id` int(11) NOT NULL,
  `filiere` varchar(50) DEFAULT NULL,
  `resultats` varchar(255) DEFAULT NULL,
  `releve_de_notes` varchar(255) DEFAULT NULL,
  `date_ajout` datetime DEFAULT current_timestamp(),
  `code_position` varchar(10) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Déchargement des données de la table `etudiant`
--

INSERT INTO `etudiant` (`id`, `cen`, `cin`, `nom_fr`, `prenom_fr`, `nom_ar`, `prenom_ar`, `date_naissance`, `date_depart_ecole`, `lieu_naissance`, `niveau_scolaire`, `aide_sociale`, `statut_eleve`, `langues_etrangeres`, `user_id`, `filiere`, `resultats`, `releve_de_notes`, `date_ajout`, `code_position`) VALUES
(130, 'n1234568989', 'CD795313', 'Nafea', 'Manal', 'نافع', 'منال', '2024-06-08', '2024-06-19', 'FES', 'BAC', 'accordee', 'valide', 'anglais, espagnol', 23, 'DSI', 'certificat_scolarite_124 (1).pdf', 'certificat_scolarite_124 (1).pdf', '2024-06-22 00:50:14', '003/2024'),
(132, 'n1234587659', 'CD795315', 'lahlou', 'hala', 'لحلو', 'هالة', '2024-06-12', '2024-06-20', 'FES', 'BAC', 'accordee', 'transferer', 'espagnol', 23, 'DSI', 'hala lahlou_DSI.pdf', 'hala lahlou_DSI.pdf', '2024-06-22 17:24:53', '002/2024'),
(133, 'N44665234', 'cd78776', 'Nafea', 'Manal', 'نافع', 'منال', '2024-06-20', '2024-06-03', 'FES', 'BAC', 'accordee', 'redoubler', 'italien', 23, 'TC', 'attes.pdf', 'attes.pdf', '2024-06-22 18:27:41', '004/2024'),
(134, 'N44665775', 'cd78456', 'nafea', 'othman', 'نافع', 'عتمان', '2006-06-15', '2023-06-05', 'FES', 'BAC', 'accordee', 'eliminer', 'espagnol', 23, 'SE', 'Untitled (1).pdf', 'Untitled (1).pdf', '2024-06-22 18:27:41', '005/2024'),
(135, 'N446656665', 'cd7865', 'in ayyad', 'oumaima', 'ابن عياد', 'اميمة', '2004-06-23', '2024-06-12', 'FES', 'BAC', 'accordee', 'transferer', 'allemand', 23, 'CG', 'Untitled (1).pdf', 'Untitled (1).pdf', '2024-06-22 18:27:41', '006/2024'),
(143, 'N132056433', 'CD754321', 'ibnayyad', 'oumaima', 'ابن عياد', 'اميمة', '2004-11-20', '2024-06-25', 'FES', '2eme annee bts', 'accordee', 'transferer', 'anglais, espagnol', 23, 'DSI', 'oumaima ibayyad_DSI.pdf', 'oumaima ibayyad_DSI.pdf', '2024-06-26 16:40:11', '006/2024');

-- --------------------------------------------------------

--
-- Structure de la table `users`
--

CREATE TABLE `users` (
  `id` int(11) NOT NULL,
  `email` varchar(100) NOT NULL,
  `password` varchar(30) NOT NULL,
  `permission` varchar(30) DEFAULT NULL,
  `nom` varchar(80) DEFAULT NULL,
  `prenom` varchar(80) DEFAULT NULL,
  `login_date` datetime DEFAULT NULL,
  `logout_date` datetime DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Déchargement des données de la table `users`
--

INSERT INTO `users` (`id`, `email`, `password`, `permission`, `nom`, `prenom`, `login_date`, `logout_date`) VALUES
(23, 'admin@gmail.com', 'adminadmin', 'admin', 'admin', 'admin', '2024-06-26 16:38:37', '2024-06-26 16:40:37'),
(26, 'manalnafea43@gmail.com', 'azertyui', 'utilisateur', 'Nafea', 'Manal', '2024-06-26 15:16:02', '2024-06-26 15:16:18'),
(33, 'hala@gmail.com', 'azerty12345', 'admin', 'lahlou', 'hala', NULL, NULL);

--
-- Index pour les tables déchargées
--

--
-- Index pour la table `certificat`
--
ALTER TABLE `certificat`
  ADD PRIMARY KEY (`id`),
  ADD KEY `etudiant_id` (`etudiant_id`);

--
-- Index pour la table `etudiant`
--
ALTER TABLE `etudiant`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `cen` (`cen`,`cin`),
  ADD KEY `fk_user_id` (`user_id`);

--
-- Index pour la table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `email` (`email`);

--
-- AUTO_INCREMENT pour les tables déchargées
--

--
-- AUTO_INCREMENT pour la table `certificat`
--
ALTER TABLE `certificat`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=24;

--
-- AUTO_INCREMENT pour la table `etudiant`
--
ALTER TABLE `etudiant`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=144;

--
-- AUTO_INCREMENT pour la table `users`
--
ALTER TABLE `users`
  MODIFY `id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=34;

--
-- Contraintes pour les tables déchargées
--

--
-- Contraintes pour la table `etudiant`
--
ALTER TABLE `etudiant`
  ADD CONSTRAINT `fk_user_id` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
