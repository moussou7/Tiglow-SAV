-- =====================================================
-- Script de création de la base SAV (SQLite)
-- À exécuter dans DB Browser for SQLite, sur une base vide
-- =====================================================

-- Activation des clés étrangères pour SQLite
PRAGMA foreign_keys = ON;

-- 1. Table Client
CREATE TABLE Client (
    id INTEGER PRIMARY KEY AUTOINCREMENt,
    nom TEXT NOT NULL,
    prenom TEXT NOT NULL,
    email TEXT UNIQUE NOT NULL,
    motDePasse TEXT NOT NULL,
    telephone TEXT
);

-- 2. Table Admin (un admin est un client qui a aussi une ligne ici)
CREATE TABLE Admin (
    id INTEGER PRIMARY KEY,
    id_service TEXT NOT NULL,
    FOREIGN KEY (id) REFERENCES Client(id) ON DELETE CASCADE
);

-- 3. Table Commandes
CREATE TABLE Commandes (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    dateDeCommandes TEXT NOT NULL,
    statut TEXT NOT NULL,
    montantTotal REAL NOT NULL,
    id_client INTEGER NOT NULL,
    FOREIGN KEY (id_client) REFERENCES Client(id) ON DELETE CASCADE
);

-- 4. Table Produits
CREATE TABLE Produits (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    nom TEXT NOT NULL,
    description TEXT,
    prix REAL NOT NULL
);

-- 5. Table LigneCommande (association entre Commandes et Produits)
CREATE TABLE LigneCommande (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    quantite INTEGER NOT NULL,
    prixUnitaire REAL NOT NULL,
    id_commande INTEGER NOT NULL,
    id_produit INTEGER NOT NULL,
    FOREIGN KEY (id_commande) REFERENCES Commandes(id) ON DELETE CASCADE,
    FOREIGN KEY (id_produit) REFERENCES Produits(id) ON DELETE RESTRICT
);

-- 6. Table Ticket
CREATE TABLE Ticket (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    sujet TEXT NOT NULL,
    dateCreation TEXT NOT NULL,
    statut TEXT NOT NULL,
    id_client INTEGER NOT NULL,
    FOREIGN KEY (id_client) REFERENCES Client(id) ON DELETE CASCADE
);

-- 7. Table Message (associé à un Ticket, envoyé par un client ou un admin)
CREATE TABLE Message (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    contenue TEXT NOT NULL,
    dateEnvoie TEXT NOT NULL,
    id_ticket INTEGER NOT NULL,
    id_expediteur INTEGER NOT NULL,
    FOREIGN KEY (id_ticket) REFERENCES Ticket(id) ON DELETE CASCADE,
    FOREIGN KEY (id_expediteur) REFERENCES Client(id) ON DELETE CASCADE
);

-- 8. Table Retour
CREATE TABLE Retour (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    dateCreation TEXT NOT NULL,
    motif TEXT NOT NULL,
    statut TEXT NOT NULL,
    id_commande INTEGER NOT NULL,
    id_admin INTEGER,
    FOREIGN KEY (id_commande) REFERENCES Commandes(id) ON DELETE CASCADE,
    FOREIGN KEY (id_admin) REFERENCES Admin(id) ON DELETE SET NULL
);

-- 9. Table Etiquette (générée quand un retour est accepté)
CREATE TABLE Etiquette (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    dateGeneration TEXT NOT NULL,
    id_retour INTEGER UNIQUE NOT NULL,
    FOREIGN KEY (id_retour) REFERENCES Retour(id) ON DELETE CASCADE
);

-- 10. Table Remboursement
CREATE TABLE Remboursement (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    montant REAL NOT NULL,
    dateTraitement TEXT NOT NULL,
    statut TEXT NOT NULL,
    id_retour INTEGER UNIQUE NOT NULL,
    FOREIGN KEY (id_retour) REFERENCES Retour(id) ON DELETE CASCADE
);

-- =====================================================
-- Données de test
-- Les mots de passe sont en clair ici : l'application les remplace
-- automatiquement par une empreinte BCrypt à la première connexion.
-- =====================================================

-- Admin : admin@sav.com / 1234
INSERT INTO Client (nom, prenom, email, motDePasse, telephone) VALUES ('Admin', 'Test', 'admin@sav.com', '1234', '0600000000');
INSERT INTO Admin (id, id_service) VALUES (1, 'SAV');

-- Client : marie@test.com / 1234
INSERT INTO Client (nom, prenom, email, motDePasse) VALUES ('Dupont', 'Marie', 'marie@test.com', '1234');

-- Produits
INSERT INTO Produits (nom, description, prix) VALUES ('Brume parfumée', 'Brume corps 250 ml', 15.90);
INSERT INTO Produits (nom, description, prix) VALUES ('Crème mains', 'Crème hydratante 50 ml', 8.50);

-- Commandes de Marie (id client = 2)
INSERT INTO Commandes (dateDeCommandes, statut, montantTotal, id_client) VALUES ('2026-10-01', 'Livrée', 32.90, 2);
INSERT INTO Commandes (dateDeCommandes, statut, montantTotal, id_client) VALUES ('2026-10-08', 'En cours', 8.50, 2);

-- Contenu des commandes
INSERT INTO LigneCommande (quantite, prixUnitaire, id_commande, id_produit) VALUES (1, 15.90, 1, 1);
INSERT INTO LigneCommande (quantite, prixUnitaire, id_commande, id_produit) VALUES (2, 8.50, 1, 2);
INSERT INTO LigneCommande (quantite, prixUnitaire, id_commande, id_produit) VALUES (1, 8.50, 2, 2);