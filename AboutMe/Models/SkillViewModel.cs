using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AboutMe.Models
{
    public class SkillViewModel
    {
        public List<frontend> Frontendskills { get; set; }
        public List<backend> Backendskills { get; set; }
        public List<Development> DevelopmentTools { get; set; }
        public List<Professional> Professionalskill { get; set; }
    }
}