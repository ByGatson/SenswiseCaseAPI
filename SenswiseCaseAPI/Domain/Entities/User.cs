using SenswiseCaseAPI.Domain.Entities.Common;

namespace SenswiseCaseAPI.Domain.Entities
{

    public class User : BaseEntity
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
    }
}
