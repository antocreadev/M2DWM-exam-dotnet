using DataContracts;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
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
                var dalProjects = context.Projects
                    .Include(p => p.Links)
                        .ThenInclude(l => l.FieldLinkIdIfInputNavigations)
                    .Include(p => p.Links)
                        .ThenInclude(l => l.FieldLinkIdIfOutputNavigations)
                    .ToList();

                return dalProjects.Select(p => new DataContracts.Project()
                {
                    ProjectId = p.ProjectId,
                    ProjectName = p.ProjectName,
                    SourceFileBytes = p.SourceFileBytes,
                    SourceFileName = p.SourceFileName,
                    TargetFileName = p.TargetFileName,
                    Links = getLinks(p.Links)
                }).ToList();
            }
        }

        private List<DataContracts.Link>? getLinks(ICollection<DataAccessLayer.Link> links)
        {
            var config = new AutoMapper.MapperConfiguration(cfg => {
                cfg.CreateMap<DataAccessLayer.Field, DataContracts.Field>();
                cfg.CreateMap<DataAccessLayer.Link, DataContracts.Link>()
                    .ForMember(dest => dest.InputFields, opt => opt.MapFrom(src => src.FieldLinkIdIfInputNavigations))
                    .ForMember(dest => dest.OutputFields, opt => opt.MapFrom(src => src.FieldLinkIdIfOutputNavigations));
            }, NullLoggerFactory.Instance);

            var mapper = new AutoMapper.Mapper(config);

            return mapper.Map<List<DataContracts.Link>>(links);
        }

        public override void Save(List<DataContracts.Project> projets)
        {
            var config = new AutoMapper.MapperConfiguration(cfg => {
                cfg.CreateMap<DataContracts.Project, DataAccessLayer.Project>();
                cfg.CreateMap<DataContracts.Link, DataAccessLayer.Link>()
                    .ForMember(dest => dest.FieldLinkIdIfInputNavigations, opt => opt.MapFrom(src => src.InputFields))
                    .ForMember(dest => dest.FieldLinkIdIfOutputNavigations, opt => opt.MapFrom(src => src.OutputFields));
                cfg.CreateMap<DataContracts.Field, DataAccessLayer.Field>();
            }, NullLoggerFactory.Instance);

            var mapper = new AutoMapper.Mapper(config);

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
                        foreach (var f in link.FieldLinkIdIfInputNavigations)
                            f.FieldId = 0;
                        foreach (var f in link.FieldLinkIdIfOutputNavigations)
                            f.FieldId = 0;
                    }
                }
                context.Projects.AddRange(dalProjects);
                context.SaveChanges();
            }
        }
    }
}
