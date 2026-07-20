using PetFolio.Communication.Enums;
using PetFolio.Communication.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetFolio.Application.UseCases.Pets.GetAll
{
    public class GetAllPetsUseCase
    {
        public ResponseAllPetJSON Execute()
        {
            var Pets = new List<ResponseShortPetJSON>()
            {
                new ResponseShortPetJSON
                {
                    ID = 1,
                    Description =PetType.Cat,
                    Name = "Y"
                }
               
            };
            var resp = new ResponseAllPetJSON();
            resp.Pets = Pets;
            return resp;
        }
    }
}
