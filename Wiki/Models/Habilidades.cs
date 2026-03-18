using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Wiki.Models
{
    public class PlayerSkill
    {
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public string IconoPath { get; set; }
        public int CosteEnergia { get; set; }
        public string Tipo { get; set; }
    }
}
