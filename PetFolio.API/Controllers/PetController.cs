using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PetFolio.Application.UseCases.Pets.Register;
using PetFolio.Application.UseCases.Pets.GetAll;
using PetFolio.Application.UseCases.Pets.Update;
using PetFolio.Communication.Requests;
using PetFolio.Communication.Responses;
using PetFolio.Application.UseCases.Pets.GetById;

namespace PetFolio.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PetController : ControllerBase
    {
        [HttpPost]
        [ProducesResponseType(typeof(ResponsePetJSON),StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ResponseErrorJSON), StatusCodes.Status400BadRequest)]
        public IActionResult Register([FromBody] RequestPetJSON request)
        {

            var response = new RegisterPetUseCase().Execute(request);

            return Created(string.Empty,response);

            
        }

        [HttpPut]
        [Route("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorJSON), StatusCodes.Status400BadRequest)]
        public IActionResult Update([FromRoute]int id, [FromBody] RequestPetJSON request)
        {
            var useCase= new UpdatePetUseCase();

            useCase.Execute(id, request);
            return NoContent();
        }

        [HttpGet]
        [ProducesResponseType(typeof(ResponseAllPetJSON),StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        public IActionResult GetAll()
        {
            var useCase = new GetAllPetsUseCase();
            var response = useCase.Execute();
            if (response.Pets.Any()) return Ok(response);
            return NoContent();
        }

        [HttpGet]
        [ProducesResponseType(typeof(ResponsePetJSON), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ResponseErrorJSON),StatusCodes.Status404NotFound)]
        [Route("{id}")]
        public IActionResult Get(int id)
        {
            var useCase = new GetPetByIdUseCase();

            var pet = useCase.Execute(id);

            return Ok(pet);
        }

        [HttpDelete]
        [ProducesResponseType( StatusCodes.Status204NoContent)]
        [ProducesResponseType(typeof(ResponseErrorJSON), StatusCodes.Status404NotFound)]
        [Route("{id}")]
        public IActionResult Delete(int id)
        {
            

            

            return NoContent();
        }
    }
}
