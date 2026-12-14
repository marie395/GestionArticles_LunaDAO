-- ============================================================
-- Fichier  : creation_bdd.sql
-- Projet   : GestionArticles_LunaDAO
-- SGBD     : Microsoft SQL Server
-- Rôle     : création de la base GESTION_ARTICLES et de la table ARTICLE
-- ============================================================

-- 1. Création de la base de données
IF DB_ID('GESTION_ARTICLES') IS NULL
    CREATE DATABASE GESTION_ARTICLES;
GO

USE GESTION_ARTICLES;
GO

-- 2. Création de la table ARTICLE
IF OBJECT_ID('dbo.ARTICLE', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.ARTICLE (
        ID            INT IDENTITY(1,1) NOT NULL,
        CODE          VARCHAR(50)       NOT NULL,
        DESIGNATION   VARCHAR(150)      NOT NULL,
        PRIX          DECIMAL(18,2)     NOT NULL,
        DATE_CREATION DATETIME          NOT NULL
            CONSTRAINT DF_ARTICLE_DATE_CREATION DEFAULT (GETDATE()),
        CONSTRAINT PK_ARTICLE      PRIMARY KEY (ID),
        CONSTRAINT CK_ARTICLE_PRIX CHECK (PRIX >= 0)
    );
END
GO

-- 3. Vérification de la structure
SELECT COLUMN_NAME, DATA_TYPE, CHARACTER_MAXIMUM_LENGTH, IS_NULLABLE, COLUMN_DEFAULT
FROM INFORMATION_SCHEMA.COLUMNS
WHERE TABLE_NAME = 'ARTICLE'
ORDER BY ORDINAL_POSITION;
GO
