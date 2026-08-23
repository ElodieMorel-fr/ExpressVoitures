# ExpressVoitures

Ce dépôt contient le prototype du site web de gestion du stock de la concession automobile **Express Voitures**


## Fonctionnalités
### 1. Inventaire : 
- Consultation de la liste des voitures
- Consultation du détail d'une voiture
- Ajout, modification et suppression d'une voiture

### 2. Gestion des annonces : 
- Consultation de la liste des annonces
- Consultation du détail d'une annonce
- Publication et retrait d'une annonce
- Modification et suppression d'une annonce

### 3. Paramétrage : 
- Ajout, modification et suppression d'une marque
- Ajout, modification et suppression d'un modèle
- Ajout, modification et suppression d'une finition

## Identification
L'utilisateur suivant permet d'accéder à l'administration du site.
- **Email :** jacques@email.fr  
- **Mot de passe :** EV2026@Jacques   

Cet utilisateur a été créé uniquement pour tester le prototype!  
L'administration des utilisateurs n'a pas été prévue : seules la connexion et la déconnexion sont possibles.


## Authentification
Un utilisateur **non connecté** peut uniquement consulter la liste des annonces, ainsi que le détail de chacune d'elles en cliquant sur la photo.  
Tout le reste du site nécessite une authentification avec un **utilisateur** possédant le rôle **administrateur**.


## Modèle Conceptuel de Données (MCD)
- Le [MCD métier](docs/MCD_Metier.pdf) est en français et utilise un vocabulaire accessible au client, non technique.
- Le [MCD technique](docs/MCD_Technique.pdf) a servi de base à la création du modèle de données et à la génération des migrations Entity Framework.


## Architecture
- **Projet application** : ASP.NET Core Web App (Model-View-Controller)
- **Projet de test** : xUnit Test Project
- **Authentification** : Identity 
- **Base de données**  : SQL-Server
- **ORM** : Entity Framework Core (Code First + Migrations)
- **Langage** : C#


## Auteur & Développeur
Elodie MOREL  
Projet réalisé dans le cadre de la formation OpenClassrooms **Développeur d'application back-end .NET**  
Projet n°5
