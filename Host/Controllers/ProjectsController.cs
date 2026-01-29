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
        public void Post([FromBody] List<Project> projects)
        {
            Factory.Instance?.Save(projects);
        }
    }
}
