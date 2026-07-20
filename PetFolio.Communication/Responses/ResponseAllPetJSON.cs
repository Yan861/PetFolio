using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetFolio.Communication.Responses
{
    public class ResponseAllPetJSON
    {
        public List<ResponseShortPetJSON> Pets { get; set; } = [];
    }
}
