# Prompt Agent Claude Code - Examen ETL .NET 9

## Contexte du projet

Solution .NET 9 composée de 5 projets utilisant le pattern Abstract Factory. C'est un ETL qui transforme des CSV via des "functoïds". **La solution ne compile pas actuellement et doit être corrigée.**

## Structure de la solution

```
SolutionExamen/
├── Client/              # Application console cliente (à implémenter avec Flurl.Http)
├── DataContracts/       # Classes de données / DTOs (Project, Link, Field, Functoid)
├── Host/                # Web API ASP.NET Core (port HTTP: 5185)
├── Services/            # Logique métier, accès données (EF Core + SQLite, AutoMapper)
└── ServicesContracts/   # Classe abstraite AbstractProjectServices
```

## Architecture

- **Pattern Abstract Factory** : `Services/Factory.cs` utilise la réflexion pour instancier dynamiquement `DbProjectsServices` ou `JsonProjectsServices` via `appsettings.json`.
- **EF Core + SQLite** : `Services/DataAccessLayer/EtlContext.cs` est le DbContext. La base est dans `Host/Data/etl.db`.
- **AutoMapper** : Utilisé dans `DbProjectsServices` pour mapper entre les entités DAL et les DTOs DataContracts.
- **Scalar** : Interface API accessible à `/scalar` quand le Host tourne en mode Development.

## Schéma de la base de données SQLite

```
Projects (table principale)
├── ProjectId (int, PK, auto-increment)
├── ProjectName (string)
├── SourceFileBytes (byte[])
├── SourceFileName (string)
└── TargetFileName (string)

Links (liens de transformation)
├── LinkId (int, PK, auto-increment)
├── AssociatedFunctoidName (string)
└── ProjectId (int, FK -> Projects)

Fields (champs des liens)
├── FieldId (int, PK, auto-increment)
├── Name (string)
├── LinkIdIfInput (int, FK -> Links, nullable)
└── LinkIdIfOutput (int, FK -> Links, nullable)
```

Un Field est soit un champ d'entrée (LinkIdIfInput non null) soit un champ de sortie (LinkIdIfOutput non null) d'un Link.

## Correspondance DAL <-> DataContracts

| DataContracts                | Services.DataAccessLayer               |
|------------------------------|----------------------------------------|
| `Project.Links`             | `Project.Links`                        |
| `Link.InputFields`          | `Link.FieldLinkIdIfInputNavigations`   |
| `Link.OutputFields`         | `Link.FieldLinkIdIfOutputNavigations`  |
| `Field.Name`                | `Field.Name`                           |
| (pas de FieldId dans DTO)   | `Field.FieldId`                        |

## Erreurs de compilation connues

### 1. CS0029 dans `Services/DbProjectsServices.cs` (méthode `getLinks`, ~ligne 32)

**Problème** : `mapper.Map<DataContracts.Link>(links)` retourne un seul `Link` au lieu d'une `List<Link>`.
**Correction** : Changer en `mapper.Map<List<DataContracts.Link>>(links)`.

### 2. CS1002 dans `Client/Program.cs` (ligne 9)

**Problème** : `Console.ReadLine()` sans point-virgule.
**Correction** : Ajouter `;` → `Console.ReadLine();`

## Problèmes fonctionnels à corriger après compilation

### 3. Chaîne de connexion SQLite (Host/appsettings.json)

La chaîne de connexion pointe vers un chemin Windows (`C:\Users\fcolin\...`). Elle doit être adaptée au chemin local :
```json
"EtlConnectionString": "Data Source=Data/etl.db"
```
Utiliser un chemin relatif pour la portabilité.

### 4. Include() manquants dans EF Core (Services/DbProjectsServices.cs)

La méthode `GetAll()` fait `context.Projects.Select(...)` mais ne charge pas les relations. Il faut ajouter `.Include()` :
```csharp
context.Projects
    .Include(p => p.Links)
        .ThenInclude(l => l.FieldLinkIdIfInputNavigations)
    .Include(p => p.Links)
        .ThenInclude(l => l.FieldLinkIdIfOutputNavigations)
    .Select(...)
```

### 5. Mapping AutoMapper incomplet pour les Fields

Le mapping AutoMapper dans `getLinks` ne configure pas le mapping `Field -> Field` ni le mapping des collections `FieldLinkIdIfInputNavigations -> InputFields` et `FieldLinkIdIfOutputNavigations -> OutputFields`. Il faut :
```csharp
cfg.CreateMap<DataAccessLayer.Field, DataContracts.Field>();
cfg.CreateMap<DataAccessLayer.Link, DataContracts.Link>()
    .ForMember(dest => dest.InputFields, opt => opt.MapFrom(src => src.FieldLinkIdIfInputNavigations))
    .ForMember(dest => dest.OutputFields, opt => opt.MapFrom(src => src.FieldLinkIdIfOutputNavigations));
```

### 6. Méthode `Save()` non implémentée (TODO)

Dans `DbProjectsServices.Save()`, le corps contient un TODO. Il faut implémenter l'ajout en base de données :
```csharp
using (var context = new EtlContext())
{
    var dalProjects = mapper.Map<List<DataAccessLayer.Project>>(projets);
    context.Projects.AddRange(dalProjects);
    context.SaveChanges();
}
```
Le mapping AutoMapper pour Save doit aussi inclure les Fields :
```csharp
cfg.CreateMap<DataContracts.Field, DataAccessLayer.Field>();
```

### 7. OpenAPI / Scalar désactivé dans Host/Program.cs

Les lignes `AddOpenApi()` et `MapOpenApi()` sont commentées. Pour que Scalar fonctionne, il faut les décommenter :
```csharp
builder.Services.AddOpenApi();
// ...
app.MapOpenApi();
```

## Étape Client (Flurl.Http)

### Packages à ajouter
```bash
cd Client
dotnet add package Flurl.Http
```

### Le Client doit aussi référencer DataContracts
```bash
cd Client
dotnet add reference ../DataContracts/DataContracts.csproj
```

### Fonctionnalités à implémenter dans Client/Program.cs

1. **Créer une liste de projets en dur** (graphe complet : Project -> Links -> InputFields/OutputFields)
2. **POST** vers `http://localhost:5185/api/Projects` via Flurl.Http
3. **GET** depuis `http://localhost:5185/api/Projects` via Flurl.Http
4. **Afficher** le résultat avec une méthode d'extension `DisplayHierarchy()`

### Méthode d'extension à créer : `Client/ProjectExtensions.cs`

```csharp
using DataContracts;

namespace Client;

public static class ProjectExtensions
{
    public static void DisplayHierarchy(this IEnumerable<Project> projects)
    {
        foreach (var project in projects)
        {
            Console.WriteLine($"Project: {project.ProjectName}");
            Console.WriteLine($"  ProjectId: {project.ProjectId}");
            Console.WriteLine($"  SourceFileName: {project.SourceFileName}");
            Console.WriteLine($"  TargetFileName: {project.TargetFileName}");

            if (project.Links != null && project.Links.Any())
            {
                Console.WriteLine($"  Links:");
                foreach (var link in project.Links)
                {
                    Console.WriteLine($"    Link:");
                    Console.WriteLine($"      FunctoidName: {link.AssociatedFunctoidName}");

                    if (link.InputFields != null && link.InputFields.Any())
                    {
                        Console.WriteLine($"      InputFields:");
                        foreach (var field in link.InputFields)
                            Console.WriteLine($"        - {field.Name}");
                    }

                    if (link.OutputFields != null && link.OutputFields.Any())
                    {
                        Console.WriteLine($"      OutputFields:");
                        foreach (var field in link.OutputFields)
                            Console.WriteLine($"        - {field.Name}");
                    }
                }
            }
            Console.WriteLine();
        }
    }
}
```

### Program.cs du Client (template)

```csharp
using Flurl.Http;
using DataContracts;
using Client;

string baseUrl = "http://localhost:5185"; // Port depuis launchSettings.json

// 1. Créer des projets
var newProjects = new List<Project>
{
    new Project
    {
        ProjectName = "ETL_Transformation_1",
        SourceFileName = "input.csv",
        TargetFileName = "output.csv",
        SourceFileBytes = Array.Empty<byte>(),
        Links = new List<Link>
        {
            new Link
            {
                AssociatedFunctoidName = "UpperCase",
                InputFields = new List<Field> { new Field { Name = "description" } },
                OutputFields = new List<Field> { new Field { Name = "DESCRIPTION" } }
            }
        }
    }
};

// 2. POST
Console.WriteLine("=== POST: Ajout des projets ===");
await baseUrl.AppendPathSegment("api/Projects").PostJsonAsync(newProjects);
Console.WriteLine("Projets ajoutés !");

// 3. GET
Console.WriteLine("\n=== GET: Récupération des projets ===");
var projects = await baseUrl.AppendPathSegment("api/Projects").GetJsonAsync<List<Project>>();

// 4. Affichage hiérarchique
projects.DisplayHierarchy();

Console.ReadKey();
```

## Commandes utiles

```bash
# Restaurer et compiler
dotnet restore && dotnet build

# Lancer le Host (Web API) - dans un terminal
cd Host && dotnet run

# Lancer le Client - dans un autre terminal (Host doit tourner)
cd Client && dotnet run
```

## Points de vérification

- [ ] La solution compile sans erreur (`dotnet build`)
- [ ] Les routes GET et POST fonctionnent dans Scalar (`http://localhost:5185/scalar`)
- [ ] GET `/api/Projects/GetTestCase` retourne des données de test
- [ ] POST `/api/Projects` sauvegarde en base SQLite
- [ ] GET `/api/Projects` retourne les projets avec leurs Links et Fields
- [ ] Le Client envoie des projets via POST avec Flurl.Http
- [ ] Le Client récupère les projets via GET avec Flurl.Http
- [ ] La méthode d'extension `DisplayHierarchy()` affiche le graphe complet

## Ordre de travail recommandé

1. Corriger les erreurs de compilation (CS0029 + CS1002)
2. Adapter la chaîne de connexion SQLite
3. Décommenter OpenAPI dans Host/Program.cs
4. Corriger les Include() EF Core dans GetAll()
5. Corriger le mapping AutoMapper (getLinks + Save)
6. Implémenter Save() dans DbProjectsServices
7. Tester GET/POST via Scalar
8. Implémenter le Client avec Flurl.Http
