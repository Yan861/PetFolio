using PetFolio.Communication.Enums;

namespace PetFolio.Communication.Responses
{
    public class ResponsePetJSON
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Birthday { get; set; }

        public PetType Desc { get; set; }
    }
}
