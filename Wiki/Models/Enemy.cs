using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Wiki.Models.Wiki.Models;

namespace Wiki.Models
{
    public class Enemy
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public int Health { get; set; }
        public string ImagePath { get; set; }
        public List<HabilidadEnemigo> Abilities { get; set; }
    }
}
