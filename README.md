# TP2_14E_A26

Taxiturne

## Équipe et répartition des tâches

- **Membre 1** : Hioni Blais Langlois
  Connexion et gestion de session (View, ViewModel, Service, Tests).
- **Membre 2** : Houssem Saiah
  Sélection des courses et des chauffeurs (View, ViewModel, DAL).

- **Membre 3** : Taoufik Lachhab
  Validation et exécution de l'affectation (Service métier, Règles d'affaires, Tests, Interface d'affectation, Refactoring).

## Prérequis

- SDK .NET 9 (voir `global.json`)
- Visual Studio 2022/2026 (17.12 ou plus récent)

## Démarrage

La base de données SQLite est créée automatiquement au premier lancement dans
`%APPDATA%\Taxiturne\Taxiturne.db`, avec quelques utilisateurs de départ.

| Utilisateur | Mot de passe | Rôle           |
| ----------- | ------------ | -------------- |
| hsarrazin   | password123  | Administrateur |
| mtremblay   | password123  | Repartiteur    |
