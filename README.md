# Examen ETL .NET 9 - Solution - Anthony Menghi


# Capture d'ecran solution

GET /api/Projects
![alt text](p1.png)

POST /api/Projects
![alt text](p2.png)

Méthode d'extension pour afficher la liste des projets (graphe complet avec toutes les propriétés affichées hiérarchiquement = indentation, dans la fenêtre console du client)

![alt text](p3.png)
## Description du projet

Solution .NET 9 composée de 5 projets utilisant le pattern **Abstract Factory**. C'est un ETL (Extract-Transform-Load) qui transforme des CSV via des "functoïds".

### Structure de la solution

```
SolutionExamen/
├── Client/              # Application console (Flurl.Http)
├── DataContracts/       # Classes de données (DTOs)
├── Host/                # Web API ASP.NET Core
├── Services/            # Logique métier + accès données (EF Core + SQLite)
└── ServicesContracts/   # Classe abstraite des services
```

---

## Etape 1 : Correction des erreurs de compilation

Au départ, le projet **ne compilait pas**. Deux erreurs empêchaient la compilation :

### Erreur CS0029 — `Services/DbProjectsServices.cs`

**Problème :** La méthode `getLinks()` retournait un objet unique au lieu d'une liste.

```csharp
// AVANT (erreur CS0029)
return mapper.Map<DataContracts.Link>(links);

// APRES (corrigé)
return mapper.Map<List<DataContracts.Link>>(links);
```

`mapper.Map<DataContracts.Link>(links)` retourne un seul `Link`, alors que le type de retour de la méthode est `List<DataContracts.Link>`. Il fallait passer `List<DataContracts.Link>` comme type générique au `Map`.

### Erreur CS1002 — `Client/Program.cs`

**Problème :** Il manquait un point-virgule à la fin de la ligne.

```csharp
// AVANT (erreur CS1002)
Console.ReadLine()

// APRES (corrigé)
Console.ReadLine();
```

---

## Etape 2 : Correction des routes GET et POST

Après compilation, les routes `GET /api/Projects` et `POST /api/Projects` retournaient des erreurs 500. Plusieurs corrections ont été nécessaires :

### 2.1 — Activation d'OpenAPI pour Scalar

Dans `Host/Program.cs`, les lignes OpenAPI étaient commentées. Scalar a besoin d'OpenAPI pour fonctionner.

```csharp
// AVANT (commenté)
//builder.Services.AddOpenApi();
//app.MapOpenApi();

// APRES (décommenté)
builder.Services.AddOpenApi();
app.MapOpenApi();
```

Il a aussi fallu ajouter le package NuGet correspondant :

```bash
cd Host
dotnet add package Microsoft.AspNetCore.OpenApi --version 9.0.1
```

> **Important :** La version 9.x est requise pour .NET 9. La version 10.x n'est pas compatible.

### 2.2 — Chaîne de connexion SQLite

Dans `Host/appsettings.json`, le chemin de la base SQLite était en dur vers un poste Windows spécifique.

```json
// AVANT
"EtlConnectionString": "Data Source=C:\\Users\\fcolin\\source\\repos\\SolutionExamen\\Host\\Data\\etl.db"

// APRES (chemin relatif, portable)
"EtlConnectionString": "Data Source=Data/etl.db"
```

### 2.3 — Configuration du DbContext sans injection de dépendances

La `Factory` crée `DbProjectsServices` par réflexion, qui instancie `new EtlContext()` directement (sans DI). Le DbContext n'avait donc pas de provider configuré.

Ajout de `OnConfiguring` dans `Services/DataAccessLayer/EtlContext.cs` :

```csharp
protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
{
    if (!optionsBuilder.IsConfigured)
    {
        var configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
            .Build();

        var connectionString = configuration.GetConnectionString("EtlConnectionString");
        optionsBuilder.UseSqlite(connectionString);
    }
}
```

### 2.4 — Include() manquants pour EF Core (GET)

La méthode `GetAll()` ne chargeait pas les relations (Links, Fields). Sans `.Include()`, EF Core ne charge que l'entité principale.

```csharp
// AVANT
context.Projects.Select(p => ...).ToList();

// APRES
context.Projects
    .Include(p => p.Links)
        .ThenInclude(l => l.FieldLinkIdIfInputNavigations)
    .Include(p => p.Links)
        .ThenInclude(l => l.FieldLinkIdIfOutputNavigations)
    .ToList();
```

### 2.5 — Mapping AutoMapper incomplet

Le mapping ne configurait pas les Fields ni la correspondance entre les noms de propriétés DAL et DataContracts.

```csharp
// AVANT
cfg.CreateMap<DataAccessLayer.Link, DataContracts.Link>();

// APRES
cfg.CreateMap<DataAccessLayer.Field, DataContracts.Field>();
cfg.CreateMap<DataAccessLayer.Link, DataContracts.Link>()
    .ForMember(dest => dest.InputFields, opt => opt.MapFrom(src => src.FieldLinkIdIfInputNavigations))
    .ForMember(dest => dest.OutputFields, opt => opt.MapFrom(src => src.FieldLinkIdIfOutputNavigations));
```

### 2.6 — Implémentation de Save() (POST)

La méthode `Save()` contenait un `// TODO`. Elle a été implémentée avec remise à zéro des IDs pour laisser SQLite les auto-générer :

```csharp
using (var context = new EtlContext())
{
    var dalProjects = mapper.Map<List<DataAccessLayer.Project>>(projets);
    foreach (var p in dalProjects)
    {
        p.ProjectId = 0;
        foreach (var link in p.Links)
        {
            link.LinkId = 0;
            link.ProjectId = 0;
            foreach (var f in link.FieldLinkIdIfInputNavigations) f.FieldId = 0;
            foreach (var f in link.FieldLinkIdIfOutputNavigations) f.FieldId = 0;
        }
    }
    context.Projects.AddRange(dalProjects);
    context.SaveChanges();
}
```

### 2.7 — AutoMapper 16 et NullLoggerFactory

AutoMapper 16 exige un `ILoggerFactory` en second paramètre du constructeur `MapperConfiguration`. Passer `null` provoquait une `NullReferenceException`.

```csharp
// AVANT (crash)
var config = new AutoMapper.MapperConfiguration(cfg => { ... }, null);

// APRES
var config = new AutoMapper.MapperConfiguration(cfg => { ... }, NullLoggerFactory.Instance);
```

### 2.8 — Validation dans le contrôleur

Ajout d'une validation dans `POST /api/Projects` pour retourner des messages clairs au lieu de stack traces :

```csharp
[HttpPost]
public IActionResult Post([FromBody] List<Project> projects)
{
    // Validation : liste non vide, ProjectName obligatoire, AssociatedFunctoidName obligatoire
    // Try/catch avec messages clairs en cas d'erreur base de données
}
```

---

## Etape 3 : Développement du Client avec Flurl.Http

### 3.1 — Ajout des dépendances

```bash
cd Client
dotnet add package Flurl.Http
dotnet add reference ../DataContracts/DataContracts.csproj
```

### 3.2 — Création d'une liste de projets en dur et envoi via POST

Dans `Client/Program.cs`, une liste de projets avec un graphe complet (Project -> Links -> InputFields/OutputFields) est créée en dur puis envoyée à l'API :

```csharp
using Flurl;
using Flurl.Http;
using DataContracts;

string baseUrl = "http://localhost:5185";

var newProjects = new List<Project>
{
    new Project
    {
        ProjectName = "ETL_Clients",
        SourceFileName = "clients_source.csv",
        TargetFileName = "clients_target.csv",
        SourceFileBytes = Array.Empty<byte>(),
        Links = new List<Link>
        {
            new Link
            {
                AssociatedFunctoidName = "Concatenate",
                InputFields = new List<Field>
                {
                    new Field { Name = "Prenom" },
                    new Field { Name = "Nom" }
                },
                OutputFields = new List<Field>
                {
                    new Field { Name = "NomComplet" }
                }
            }
        }
    }
};

// POST
await baseUrl.AppendPathSegment("api/Projects").PostJsonAsync(newProjects);
```

> **Note :** Il faut importer `using Flurl;` en plus de `using Flurl.Http;` car dans Flurl.Http 4.x, `AppendPathSegment` est une extension de `Flurl.Url`, pas de `string` directement.

### 3.3 — Récupération des projets via GET

```csharp
var projects = await baseUrl
    .AppendPathSegment("api/Projects")
    .GetJsonAsync<List<Project>>();
```

### 3.4 — Méthode d'extension pour l'affichage hiérarchique

Fichier `Client/ProjectExtensions.cs` : une méthode d'extension `DisplayHierarchy()` sur `IEnumerable<Project>` affiche le graphe complet avec une arborescence :

```
========================================================
          LISTE DES PROJETS ETL
          Total : 3 projet(s)
========================================================

  [1] ETL_Clients
  --------------------------------------------------------
  |  Source : clients_source.csv
  |  Target : clients_target.csv
  |  Bytes  : 0 octets
  |
  |  Links (2) :
  |  |---[ Link 1 ]
  |  |     Functoid : Concatenate
  |  |     InputFields (2) :
  |  |       --> Prenom
  |  |       --> Nom
  |  |     OutputFields (1) :
  |  |       <-- NomComplet
  |  |
  |  '---[ Link 2 ]
  |        Functoid : UpperCase
  |        InputFields (1) :
  |          --> Email
  |        OutputFields (1) :
  |          <-- EMAIL

========================================================
```

Utilisation dans `Program.cs` :

```csharp
projects.DisplayHierarchy();
```

---

## Comment lancer le projet

### Prerequis

- **.NET 9 SDK** : [https://dotnet.microsoft.com/download/dotnet/9.0](https://dotnet.microsoft.com/download/dotnet/9.0)
- Un terminal (PowerShell, Terminal macOS, ou bash Linux)

Verifier l'installation :

```bash
dotnet --version
# Doit afficher 9.x.x
```

### Etape 1 : Restaurer et compiler

```bash
cd SolutionExamen
dotnet restore
dotnet build
```

### Etape 2 : Adapter la chaîne de connexion (si necessaire)

Le fichier `Host/appsettings.json` utilise un chemin relatif qui fonctionne sur tous les OS :

```json
"EtlConnectionString": "Data Source=Data/etl.db"
```

Si la base de données n'est pas trouvée, adapter le chemin :

| OS | Exemple de chemin absolu |
|---|---|
| **Windows** | `Data Source=C:\\chemin\\vers\\Host\\Data\\etl.db` |
| **macOS/Linux** | `Data Source=/chemin/vers/Host/Data/etl.db` |

### Etape 3 : Lancer le Host (Web API)

Dans un **premier terminal** :

```bash
cd Host
dotnet run
```

Le serveur demarre sur `http://localhost:5185`.

- Interface Scalar (documentation API) : [http://localhost:5185/scalar](http://localhost:5185/scalar)
- Routes disponibles :
  - `GET /api/Projects` — Tous les projets
  - `GET /api/Projects/GetTestCase` — Données de test
  - `POST /api/Projects` — Ajouter des projets

### Etape 4 : Lancer le Client

Dans un **second terminal** (le Host doit tourner) :

```bash
cd Client
dotnet run
```

Le client va :
1. Envoyer les projets en dur via POST
2. Recuperer tous les projets via GET
3. Afficher le graphe complet dans la console

---

## Fichiers modifies

| Fichier | Modification |
|---|---|
| `Client/Program.cs` | Point-virgule + implementation complete avec Flurl.Http |
| `Client/Client.csproj` | Ajout Flurl.Http + reference DataContracts |
| `Client/ProjectExtensions.cs` | **Nouveau** — Methode d'extension `DisplayHierarchy()` |
| `Services/DbProjectsServices.cs` | Correction AutoMapper, Include(), implementation Save() |
| `Services/DataAccessLayer/EtlContext.cs` | Ajout `OnConfiguring` pour SQLite |
| `Host/Program.cs` | Activation OpenAPI |
| `Host/Host.csproj` | Ajout package Microsoft.AspNetCore.OpenApi |
| `Host/appsettings.json` | Chemin SQLite relatif |
| `Host/Controllers/ProjectsController.cs` | Validation + gestion d'erreurs sur POST |
# M2DWM-exam-dotnet
