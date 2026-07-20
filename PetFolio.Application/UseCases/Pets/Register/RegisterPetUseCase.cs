using PetFolio.Communication.Requests;
using PetFolio.Communication.Responses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PetFolio.Application.UseCases.Pets.Register
{
    public class RegisterPetUseCase
    {
        public ResponseRegisteredPetJSON Execute(RequestPetJSON request)
        {
            return new ResponseRegisteredPetJSON()
            {
                Id = 7,
                Name = request.Name
            };
        }
    }
}
