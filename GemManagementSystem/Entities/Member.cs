using GemManagementSystem.Entities.Enums;

namespace GemManagementSystem.Entities
{
    public class Member:GymUser
    { 
        public string? Photo { get; set; }

        public ICollection<Membership> Plans { get; set; }
    }
}
