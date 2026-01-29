using Flurl;
using Flurl.Http;
using DataContracts;
using Client;

string baseUrl = "http://localhost:5185";

// 1. Créer une liste de projets en dur (graphe complet d'objets)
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
    },
    new Project
    {
        ProjectName = "ETL_Produits",
        SourceFileName = "produits_source.csv",
        TargetFileName = "produits_target.csv",
        SourceFileBytes = Array.Empty<byte>(),
        Links = new List<Link>
        {
            new Link
            {
                AssociatedFunctoidName = "UpperCase",
                InputFields = new List<Field>
                {
                    new Field { Name = "description" }
                },
                OutputFields = new List<Field>
                {
                    new Field { Name = "DESCRIPTION" }
                }
            },
            new Link
            {
                AssociatedFunctoidName = "Split",
                InputFields = new List<Field>
                {
                    new Field { Name = "Adresse" }
                },
                OutputFields = new List<Field>
                {
                    new Field { Name = "Rue" },
                    new Field { Name = "Ville" }
                }
            }
        }
    }
};

// 2. Envoyer les projets via POST avec Flurl.Http
Console.WriteLine("=== POST : Ajout des projets ===");
await baseUrl
    .AppendPathSegment("api/Projects")
    .PostJsonAsync(newProjects);
Console.WriteLine("Projets ajoutés avec succès !");

// 3. Récupérer la liste des projets via GET avec Flurl.Http
Console.WriteLine("\n=== GET : Récupération des projets ===");
var projects = await baseUrl
    .AppendPathSegment("api/Projects")
    .GetJsonAsync<List<Project>>();

// 4. Afficher avec la méthode d'extension
projects.DisplayHierarchy();

Console.WriteLine("Appuyez sur une touche pour quitter...");
Console.ReadKey();
