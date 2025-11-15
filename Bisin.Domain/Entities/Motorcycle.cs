using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bisin.Domain.Entities
{
    public class Motorcycle
    {
        public int Id { get; set; }
        public string Brand { get; set; } = "";
        public string Model { get; set; } = "";
        public string Color { get; set; } = "";
        public string EngineNumber { get; set; } = "";
        public string ChassisNumber { get; set; } = "";
    }
}
