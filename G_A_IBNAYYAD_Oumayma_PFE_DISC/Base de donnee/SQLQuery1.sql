CREATE DATABASE Gs_archivage
go 
use Gs_archivage;
CREATE TABLE login (
    id_user INT PRIMARY KEY,
    email NVARCHAR(255) NOT NULL CHECK (email LIKE '%@%.%') ,
    mdp NVARCHAR(255) NOT NULL,
	permission nvarchar(50) check (permission in('Directeur','Utilisateur'))
	
);
alter table login add Imageutilisateur VARBINARY(MAX)
alter table login drop constraint  perUt
alter table login add  perUt nvarchar(50) check (perUt in('Directeur','Utilisateur'))
ALTER TABLE login
select * from login
drop table login

ADD CONSTRAINT UQ_email UNIQUE (email);
insert into login values(1,'oumayma@gmail.com','azerty@ouma','Directeur');
insert into login values (2,'hala@gmail.com','azerty@hala','Utilisateur');
insert into login values ('labiba@gmail.com','azerty@labiba')
insert into login values ('salama@gmail.com','azerty@salama')
select * from login
DELETE FROM login WHERE email IN ('oumayma@gmail.com', 'azerty@ouma');
DELETE FROM login WHERE email IN ('hala@gmail.com','azerty@hala');
DELETE FROM login WHERE email IN ('labiba@gmail.com','azerty@labiba');
DELETE FROM login WHERE email IN ('kanza@gmail.com','azerty@kanza');
delete  from login
DELETE FROM login WHERE email IN ('salama@gmail.com','12345');

CREATE TABLE Ajouter (
    N_inscription INT PRIMARY KEY,
    ChiffreNationale NVARCHAR(20),
    NomArb NVARCHAR(50),
	Nom NVARCHAR(50),
	DateNaissance DATE,
    DateDepart DATE,
    LieuNaissance NVARCHAR(50),
	NiveauEtude NVARCHAR(50),
    StatutEtudiant NVARCHAR(100) CHECK (StatutEtudiant IN ('Détail', 'Il est titulaire d''un baccalauréat','Il est titulaire d''un Certificat', 'N''a pas rejoint')),
	AideSociale NVARCHAR(50) CHECK (AideSociale IN ('Accordé', 'Pas accordé')),
    DLE NVARCHAR(50) CHECK (DLE IN ('Anglais', 'Espagnol', 'Allemand'))
);
alter table ajouter Add NomArb NVARCHAR(50)
EXEC sp_rename 'Ajouter.Nom', 'NomArb', 'COLUMN';
drop table Ajouter
ALTER TABLE Ajouter DROP COLUMN NomArb;
alter table Ajouter add ImageData VARBINARY(MAX)
select * from Ajouter
delete  from Ajouter
--------------------------
CREATE TABLE Ecole (
    Id INT PRIMARY KEY IDENTITY,
    Ecole NVARCHAR(100),
    Telephone NVARCHAR(20),
    Region NVARCHAR(100),
    Direction NVARCHAR(100)
);
------------------------
CREATE TABLE Attestation (
    Id INT PRIMARY KEY IDENTITY,
    DateEmission DATE 
	id_etudiant INT FOREIGN KEY (id_etudiant) REFERENCES Ajouter(N_inscription)

);
create table creation_eturdient (
								id int primary key identity (1,1),
								id_user int,
								N_inscription int,
								datecreation date default GETDATE(),
								constraint fk_user foreign key (id_user) references login(id_user),
								constraint fk_etu foreign key(N_inscription) references Ajouter(N_inscription) 
)
select*from creation_eturdient
alter table Attestation drop column DateEmission
alter table Attestation add DateEmission date default GETDATE(),
alter table Attestation add id_etudiant INT FOREIGN KEY (id_etudiant) REFERENCES Ajouter(N_inscription)
insert into Attestation(id_etudiant) values(1234);
select * from Attestation
drop table creation_eturdient
--------------------------
CREATE TABLE log_user (
    id_log INT PRIMARY KEY identity(1,1),
    id_user INT,
    date_connexion DATETIME,
    permission nvarchar(50) check (permission in('Directeur','Utilisateur'))
	constraint fk_user_log foreign key (id_user) references login(id_user),

    );
alter table log_user drop column action
alter table log_user add permission nvarchar(20)
select * from log_user
drop table log_user
---------------------------------------------------------------------
CREATE TABLE Dossier (
    ID int primary key identity (1,1),
    NumD nvarchar(20) ,
	N_inscription INT,
    Filiere NVARCHAR(30),
    Annee NVARCHAR(9) CHECK (Annee LIKE '____/____') ,-- Assuming year format: YYYY/YYYY
	CONSTRAINT fk_etudd FOREIGN KEY (N_inscription) REFERENCES Ajouter(N_inscription)
);
drop table Dossier
select * from bulletin
create table bulletin (
						id_bulletin int primary key identity(1,1),
						N_inscription INT,
						bulletin varchar(MAX),
						CONSTRAINT fk_et FOREIGN KEY (N_inscription) REFERENCES Ajouter(N_inscription)

)
---------------------------------------------------------------------
CREATE TABLE Localisation_etudient (
	ID_loc int primary key identity(1,1),
    N_inscription INT,
    NumD INT,
    CONSTRAINT fk_etud FOREIGN KEY (N_inscription) REFERENCES Ajouter(N_inscription),
    CONSTRAINT fk_du FOREIGN KEY (NumD) REFERENCES Dossier(NumD),
);
drop table Localisation_etudient
----------------------------------------------------------------------
-- Ajouter une contrainte unique sur la colonne email
ALTER TABLE login
ADD CONSTRAINT UQ_email UNIQUE (email);

-- Ajouter une contrainte unique sur la colonne mdp
ALTER TABLE login
ADD CONSTRAINT UQ_mdp UNIQUE (mdp);
-- Supprimer la contrainte unique sur la colonne email
ALTER TABLE login
DROP CONSTRAINT UQ_email;

-- Supprimer la contrainte unique sur la colonne mdp
ALTER TABLE login
DROP CONSTRAINT UQ_mdp;
ALTER TABLE login
ALTER COLUMN id_user INT;
ALTER TABLE login
ALTER COLUMN id_user INT IDENTITY(1,1);
ALTER TABLE login
DROP COLUMN id_user;

ALTER TABLE login
ADD id_user INT IDENTITY(1,1);

-- Supprimer la contrainte de clé primaire sur id_user
ALTER TABLE login
DROP CONSTRAINT PK_id_user;

-- Supprimer la colonne id_user
ALTER TABLE login
DROP COLUMN id_user;

-- Ajouter à nouveau la colonne id_user avec auto-incrémentation
ALTER TABLE login
ADD ID INT IDENTITY(1,1) PRIMARY KEY;

EXEC sp_helpconstraint 'login';

ALTER TABLE login
DROP CONSTRAINT PK__login__D2D146374CBD675C;
Drop table login;
-------------------------------------------------------
CREATE TRIGGER trg_log_user
ON login
AFTER INSERT
AS
BEGIN
    INSERT INTO log_user (id_user, date_connexion, action)
    SELECT inserted.id_user, GETDATE(), 'Connexion'
    FROM inserted;
END;
------------------------------------------------------
CREATE TRIGGER trg_Delete_log_user
ON login
AFTER DELETE
AS
BEGIN
    INSERT INTO log_user (id_user, date_connexion, action)
    SELECT deleted.id_user, GETDATE(), 'Suppression'
    FROM deleted;
END;
DROP TRIGGER trg_Delete_log_user;

-------------------------------------------------------
CREATE TRIGGER trg_Delete_log_user
ON login
AFTER DELETE
AS
BEGIN
    -- Supprimer les entrées dans log_user correspondant aux utilisateurs supprimés
    DELETE FROM log_user
    WHERE id_user IN (SELECT id_user FROM deleted);

    -- Insérer une entrée dans log_user pour chaque utilisateur supprimé
    INSERT INTO log_user (id_user, date_connexion, action)
    SELECT deleted.id_user, GETDATE(), 'Suppression'
    FROM deleted;
END;
drop trigger trg_Delete_log_user
CREATE TRIGGER trg_Delete_log_user
ON login
AFTER DELETE
AS
BEGIN
    -- Supprimer les entrées dans log_user correspondant aux utilisateurs supprimés
    DELETE FROM log_user
    WHERE id_user IN (SELECT id_user FROM deleted);
END;
--------------------------------------------------------------------------------------------------------
ALTER TABLE log_user
DROP CONSTRAINT nom_de_votre_contrainte_fk; -- Remplacez "nom_de_votre_contrainte_fk" par le nom de votre contrainte de clé étrangère existante

ALTER TABLE log_user
ADD CONSTRAINT nom_de_votre_contrainte_fk FOREIGN KEY (id_user) REFERENCES login(id_user) ON DELETE CASCADE;
------------------------------------------------------------------------------------------------------------
CREATE PROCEDURE ValidateLogin
    @Email NVARCHAR(100),
    @Password NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;
    
    DECLARE @Permission NVARCHAR(100)

    -- Select permission based on email and password
    SELECT @Permission = permission
    FROM login
    WHERE email = @Email AND mdp = @Password;

    SELECT @Permission AS Permission;
END
drop proc ValidateLogin

----------------------------------------------------------------


