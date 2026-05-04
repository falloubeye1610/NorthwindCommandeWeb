# NorthwindCommandeWeb

Application web de gestion des commandes Northwind développée avec **ASP.NET Core MVC** et **Entity Framework Core**.

---

## Technologies utilisées

| Technologie | Version |
|---|---|
| ASP.NET Core MVC | .NET 10.0 |
| Entity Framework Core | 10.x |
| SQL Server | - |
| Bootstrap | 5.3.2 |
| Bootstrap Icons | 1.11.3 |

---

## Fonctionnalités

- **Liste des commandes** — Affichage de toutes les commandes avec pagination
- **Recherche** — Recherche par numéro de commande ou ID client
- **Détails** — Affichage complet d'une commande avec ses produits
- **Création** — Saisie d'une nouvelle commande
- **Modification** — Mise à jour d'une commande existante
- **Suppression** — Suppression d'une commande avec confirmation

---

## Structure du projet

```
NorthwindCommandeWeb/
├── Controllers/
│   ├── HomeController.cs         # Page d'accueil
│   └── OrdersController.cs       # CRUD des commandes
├── Data/
│   └── NorthwindContext.cs       # Contexte Entity Framework
├── Models/
│   ├── Customer.cs               # Modèle Client
│   ├── Order.cs                  # Modèle Commande
│   ├── OrderDetail.cs            # Modèle Détail commande
│   └── Product.cs                # Modèle Produit
├── Views/
│   ├── Home/
│   │   └── Index.cshtml          # Page d'accueil
│   ├── Orders/
│   │   ├── Index.cshtml          # Liste des commandes
│   │   ├── Details.cshtml        # Détails d'une commande
│   │   ├── Create.cshtml         # Formulaire de création
│   │   ├── Edit.cshtml           # Formulaire de modification
│   │   └── Delete.cshtml         # Confirmation de suppression
│   └── Shared/
│       └── _Layout.cshtml        # Layout principal
├── wwwroot/                      # Fichiers statiques
├── appsettings.json              # Configuration et chaîne de connexion
└── Program.cs                    # Point d'entrée de l'application
```

---

## Prérequis

- [Visual Studio 2022](https://visualstudio.microsoft.com/) ou supérieur
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [SQL Server](https://www.microsoft.com/sql-server) avec la base de données **Northwind**

---

## Installation

### 1. Cloner le projet

```bash
git clone https://github.com/votre-repo/NorthwindCommandeWeb.git
cd NorthwindCommandeWeb
```

### 2. Configurer la chaîne de connexion

Ouvrez `appsettings.json` et modifiez la chaîne de connexion selon votre serveur SQL :

```json
{
  "ConnectionStrings": {
    "NorthwindContext": "Server=VOTRE_SERVEUR;Database=Northwind;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;"
  }
}
```

### 3. Installer les packages NuGet

```powershell
Install-Package Microsoft.EntityFrameworkCore.SqlServer
Install-Package Microsoft.EntityFrameworkCore.Tools
Install-Package Microsoft.VisualStudio.Web.CodeGeneration.Design
```

### 4. Générer les modèles depuis la base Northwind

```powershell
Scaffold-DbContext "Server=VOTRE_SERVEUR;Database=Northwind;Integrated Security=True;TrustServerCertificate=True;Encrypt=False;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Models -Tables Orders,"Order Details",Customers,Products -ContextDir Data -Context NorthwindContext -Force
```

### 5. Lancer l'application

```bash
dotnet run
```

Ou appuyez sur **F5** dans Visual Studio.

---

## Utilisation

Une fois l'application lancée, ouvrez votre navigateur et accédez à :

```
https://localhost:XXXX
```

Cliquez sur le bouton **"Voir les commandes"** pour accéder à la liste des commandes.

### URLs disponibles

| URL | Description |
|---|---|
| `/` | Page d'accueil |
| `/Orders` | Liste des commandes |
| `/Orders/Details/{id}` | Détails d'une commande |
| `/Orders/Create` | Créer une commande |
| `/Orders/Edit/{id}` | Modifier une commande |
| `/Orders/Delete/{id}` | Supprimer une commande |

---

## Architecture MVC

```
Navigateur
    │
    ▼
Controller (OrdersController)
    │
    ├──► Model (Order, OrderDetail, Product)
    │         │
    │         ▼
    │    NorthwindContext (EF Core)
    │         │
    │         ▼
    │    Base de données Northwind (SQL Server)
    │
    └──► View (Razor .cshtml)
              │
              ▼
         Navigateur (HTML)
```

---

## Auteur

Développé dans le cadre d'un TP **Développement .NET — ASP.NET Core MVC**.

---

## Licence

Ce projet est développé à des fins pédagogiques.