using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ClinicaVet.Models
{
    public class Consulta
    {
        public int Id { get; set; }
        public int IdAnimal { get; set; }
        public DateTime Data { get; set; }
        public string? Descricao { get; set; }
    }
}


