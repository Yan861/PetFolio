using PetFolio.Communication.Enums;

namespace PetFolio.Communication.Responses
{
    public class ResponseShortPetJSON
    {
        public int ID { get; set; }
        public string Name { get; set; } = string.Empty;
        public PetType Description { get; set; }
    }
}
