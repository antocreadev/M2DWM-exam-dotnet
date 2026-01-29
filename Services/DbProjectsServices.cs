using DataContracts;
using Microsoft.Extensions.Logging;
using Services.DataAccessLayer;
using ServicesContracts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class DbProjectsServices : AbstractProjectServices
    {
        public override List<DataContracts.Project>? GetAll()
        {
            using (var context = new EtlContext())
            {
                return context.Projects.Select(@p => new DataContracts.Project() { ProjectId = @p.ProjectId, ProjectName = @p.ProjectName, SourceFileBytes = @p.SourceFileBytes, SourceFileName = @p.SourceFileName, TargetFileName = @p.TargetFileName, Links = getLinks(@p.Links) }).ToList();
            }
        }

        private List<DataContracts.Link>? getLinks(ICollection<DataAccessLayer.Link> links)
        {

            var config = new AutoMapper.MapperConfiguration(cfg => {
                cfg.CreateMap<DataAccessLayer.Link, DataContracts.Link>();
            }, null);

            var mapper = new AutoMapper.Mapper(config);

            return mapper.Map<List<DataContracts.Link>>(links);
        }

        public override void Save(List<DataContracts.Project> projets)
        {
            var config = new AutoMapper.MapperConfiguration(cfg => {
                cfg.CreateMap<DataContracts.Project, DataAccessLayer.Project >();
                cfg.CreateMap<DataContracts.Link, DataAccessLayer.Link>();
            }, null);

            var mapper = new AutoMapper.Mapper(config);

            using (var context = new EtlContext())
            {
                // TODO ajouter en BD la liste des projet
            }
        }
    }
}
