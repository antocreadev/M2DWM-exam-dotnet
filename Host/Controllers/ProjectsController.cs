using DataContracts;
using Microsoft.AspNetCore.Mvc;
using Services;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace Host.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectsController : ControllerBase
    {
        private readonly IConfiguration? Configuration;

        public ProjectsController(IConfiguration config)
        {
            Configuration = config;
        }

        // GET: api/<ProjectsController>
        [HttpGet("GetTestCase")]
        public List<Project>? GetTestCase()
        {
            return new List<Project>()
            {
                new Project()
                {
                    ProjectId = 1,
                    ProjectName = "Test 01",
                    SourceFileBytes = null,
                    SourceFileName = "Source1.xlsx",
                    TargetFileName = "Target1.xlsx",
                    Links = new List<Link>()
                    {
                        new Link()
                        {
                            InputFields = null,
                            AssociatedFunctoidName = "Services.Functoids.ConstantFunctoid",
                            OutputFields = new List<Field>()
                            {
                                new Field() { Name="Field01" }
                            }
                        },
                        new Link()
                        {
                            InputFields = new List<Field>()
                            {
                                new Field() { Name="Field01" }
                            },
                            AssociatedFunctoidName = "Services.Functoids.SplitFunctoid",
                            OutputFields = new List<Field>()
                            {
                                new Field() { Name="Field02" },
                                new Field() { Name="Field03" }
                            }
                        }
                    }
                },
                new Project()
                {
                    ProjectId = 2,
                    ProjectName = "Test 02",
                    SourceFileBytes = null,
                    SourceFileName = "Source2.xlsx",
                    TargetFileName = "Target2.xlsx",
                    Links = new List<Link>()
                    {
                        new Link()
                        {
                            InputFields = new List<Field>() { new Field() { Name="Field01" }, new Field() { Name="Field02"} } ,
                            AssociatedFunctoidName = "Services.Functoids.MergeFunctoid",
                            OutputFields = new List<Field>()
                            {
                                new Field() { Name="Field03" }
                            }
                        },
                        new Link()
                        {
                            InputFields = null,
                            AssociatedFunctoidName = "Services.Functoids.SplitFunctoid",
                            OutputFields = new List<Field>()
                            {
                                new Field() { Name="Field01" }
                            }
                        }
                    }
                }
            };
        }

        [HttpGet]
        public List<Project>? Get()
        {
            return Factory.Instance?.GetAll();
        }

        //// GET api/<ProjectsController>/5
        //[HttpGet("{id}")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        // POST api/<ProjectsController>
        [HttpPost]
        public IActionResult Post([FromBody] List<Project> projects)
        {
            if (projects == null || !projects.Any())
                return BadRequest("La liste de projets ne peut pas être vide.");

            var errors = new List<string>();
            for (int i = 0; i < projects.Count; i++)
            {
                var p = projects[i];
                if (string.IsNullOrWhiteSpace(p.ProjectName))
                    errors.Add($"Projet[{i}] : 'ProjectName' est obligatoire.");

                if (p.Links != null)
                {
                    for (int j = 0; j < p.Links.Count; j++)
                    {
                        var link = p.Links[j];
                        if (string.IsNullOrWhiteSpace(link.AssociatedFunctoidName))
                            errors.Add($"Projet[{i}].Links[{j}] : 'AssociatedFunctoidName' est obligatoire et ne peut pas être null.");
                    }
                }
            }

            if (errors.Any())
                return BadRequest(new { message = "Erreurs de validation", errors });

            try
            {
                Factory.Instance?.Save(projects);
                return Ok(new { message = "Projets ajoutés avec succès.", count = projects.Count });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Erreur lors de la sauvegarde.", detail = ex.InnerException?.Message ?? ex.Message });
            }
        }
    }
}
