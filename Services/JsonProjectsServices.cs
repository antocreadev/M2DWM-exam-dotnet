using DataContracts;
using Newtonsoft.Json;
using ServicesContracts;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services
{
    public class JsonProjectsServices : AbstractProjectServices
    {
        public override List<Project>? GetAll()
        {
            var json = File.ReadAllText("projects.json");

            return JsonConvert.DeserializeObject<List<Project>>(json);
        }

        public override void Save(List<Project> projets)
        {
            var json = JsonConvert.SerializeObject(projets);

            File.WriteAllText("projects.json", json);
        }
    }
}
