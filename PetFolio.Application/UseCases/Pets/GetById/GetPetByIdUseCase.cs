using PetFolio.Communication.Enums;
using PetFolio.Communication.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetFolio.Application.UseCases.Pets.GetById
{
    public class GetPetByIdUseCase
    {
        public ResponsePetJSON Execute(int id)
        {

            return new ResponsePetJSON
            {
                Id = 7,
                Name = "Pipoca",
                Desc = PetType.Cat,
                Birthday = new DateTime(year:2025, month:06, day:08)
            };
        }
    }
}
