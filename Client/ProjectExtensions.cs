using DataContracts;

namespace Client;

public static class ProjectExtensions
{
    public static void DisplayHierarchy(this IEnumerable<Project> projects)
    {
        var projectList = projects.ToList();

        Console.WriteLine();
        Console.WriteLine("========================================================");
        Console.WriteLine("          LISTE DES PROJETS ETL");
        Console.WriteLine($"          Total : {projectList.Count} projet(s)");
        Console.WriteLine("========================================================");

        for (int i = 0; i < projectList.Count; i++)
        {
            var project = projectList[i];
            bool isLast = i == projectList.Count - 1;

            Console.WriteLine();
            Console.WriteLine($"  [{project.ProjectId}] {project.ProjectName}");
            Console.WriteLine("  --------------------------------------------------------");
            Console.WriteLine($"  |  Source : {project.SourceFileName}");
            Console.WriteLine($"  |  Target : {project.TargetFileName}");
            Console.WriteLine($"  |  Bytes  : {(project.SourceFileBytes != null ? $"{project.SourceFileBytes.Length} octets" : "(vide)")}");

            if (project.Links != null && project.Links.Count > 0)
            {
                Console.WriteLine($"  |");
                Console.WriteLine($"  |  Links ({project.Links.Count}) :");

                for (int j = 0; j < project.Links.Count; j++)
                {
                    var link = project.Links[j];
                    bool isLastLink = j == project.Links.Count - 1;
                    string branchLink = isLastLink ? "'" : "|";
                    string continueLink = isLastLink ? " " : "|";

                    Console.WriteLine($"  |  {branchLink}---[ Link {j + 1} ]");
                    Console.WriteLine($"  |  {continueLink}     Functoid : {link.AssociatedFunctoidName ?? "(aucun)"}");

                    // InputFields
                    if (link.InputFields != null && link.InputFields.Count > 0)
                    {
                        Console.WriteLine($"  |  {continueLink}     InputFields ({link.InputFields.Count}) :");
                        foreach (var field in link.InputFields)
                        {
                            Console.WriteLine($"  |  {continueLink}       --> {field.Name}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"  |  {continueLink}     InputFields : (aucun)");
                    }

                    // OutputFields
                    if (link.OutputFields != null && link.OutputFields.Count > 0)
                    {
                        Console.WriteLine($"  |  {continueLink}     OutputFields ({link.OutputFields.Count}) :");
                        foreach (var field in link.OutputFields)
                        {
                            Console.WriteLine($"  |  {continueLink}       <-- {field.Name}");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"  |  {continueLink}     OutputFields : (aucun)");
                    }

                    if (!isLastLink)
                        Console.WriteLine($"  |  |");
                }
            }
            else
            {
                Console.WriteLine($"  |");
                Console.WriteLine($"  |  (aucun link)");
            }

            if (!isLast)
                Console.WriteLine("  |");
        }

        Console.WriteLine();
        Console.WriteLine("========================================================");
    }
}
