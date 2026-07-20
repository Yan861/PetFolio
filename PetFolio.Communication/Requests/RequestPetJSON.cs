using PetFolio.Communication.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetFolio.Communication.Requests
{
    public class RequestPetJSON
    {
        public string Name { get; set; } = string.Empty;
        public DateTime BirthDay { get; set; }
        public PetType Type { get; set; }
    }
}
