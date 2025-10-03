# 💳 Gestionnaire de Comptes Bancaires – Version Blazor WebAssembly

Ce projet est né d’un **exercice OpenClassrooms** visant à créer une application bancaire en **C# console**.  
L’application initiale permettait de gérer un **compte courant** et un **compte épargne** depuis la ligne de commande, avec dépôt, retrait et suivi des transactions.  

Par la suite, j’ai transformé cette application **from scratch** en une **application web moderne** en utilisant **Blazor WebAssembly**, afin de proposer une interface graphique interactive et responsive.

---

## 🚀 Fonctionnalités

### Version console (originale)
- Afficher les informations du titulaire : nom, numéro de compte, solde.  
- Consulter le solde du compte courant et du compte épargne.  
- Effectuer un dépôt ou un retrait sur chaque compte.  
- Sauvegarder l’historique des transactions dans un fichier texte `transactions.txt`.  

### Version Blazor WebAssembly (actuelle)
- Interface web interactive avec **cartes pour chaque compte**.  
- Affichage en temps réel du **solde** et des **dernières transactions**.  
- Dépôt et retrait directement via des **boutons cliquables**.  
- Historique des transactions avec horodatage.  
- Bouton pour **télécharger toutes les transactions** (fonctionnalité préparée pour JS interop).  

---

## 🖥️ Technologies utilisées

- **Langage** : C#  
- **Framework** : .NET 8/9 / Blazor WebAssembly  
- **UI/UX** : HTML, CSS, Blazor Components  
- **Paradigme** : Programmation orientée objet (POO)  
- **Stockage** : `List<string>` pour l’historique des transactions  

---

## 📂 Structure du projet Blazor

```
📦 BanqueBlazorApp
 ┣ 📂 Models
 ┃   ┣ 📜 CompteBancaire.cs
 ┣ 📂 Pages
 ┃   ┣ 📜 Index.razor
 ┃   ┗ 📜 Banque.razor  
 ┣ 📂 Shared
 ┃   ┣ 📜 MainLayout.razor
 ┃   ┗ 📜 NavMenu.razor    
 ┣ 📂 wwwroot
 ┃   ├ 📂 css
         └ 📜 app.css
 ┃   └ 📜 index.html
 ┣ 📜 App.razor
 ┣ 📜 Program.cs
 ┗ 📜 README.md
```

---

## ▶️ Installation et exécution

1. **Cloner le projet** :  
   ```bash
   git clone https://github.com/clementbourguet/BankAccount-C-project.git
   cd BankAccount-C-project
   ```

2. **Restaurer les dépendances et lancer l’application** :  
   ```bash
   dotnet run
   ```

3. Ouvrir le navigateur sur l’URL affichée (`https://localhost:5000` par défaut) pour accéder à l’interface web.

---

## 📖 Concepts illustrés

- ✅ Héritage : `CompteCourant` et `CompteEpargne` héritent de `CompteBancaire`.  
- ✅ Constructeurs et propriétés : encapsulation des données (solde, titulaire, numéro de compte).  
- ✅ Listes (`List<string>`) : stockage de l’historique des transactions.  
- ✅ Blazor Components & Data Binding : interface interactive avec mise à jour dynamique des soldes.  
- ✅ Gestion des événements : boutons Déposer/Retirer et notifications de succès ou d’erreur.  

---

## ✨ Améliorations possibles

- Ajouter la gestion des intérêts pour le compte épargne.  
- Implémenter un système multi-utilisateurs avec authentification.  
- Permettre plusieurs comptes par utilisateur.  
- Exporter l’historique en **CSV** ou **JSON**.  
- Ajouter des notifications visuelles ou graphiques pour le solde et les transactions.  

---

## 📜 Licence

Projet libre et open-source – vous pouvez l’utiliser, le modifier et le partager librement.