using GemManagementSystem.Entities.Enums;

namespace GemManagementSystem.Entities
{
    public class Trainer:GymUser
    {
        public  Speciality Speciality { get; set; }

        public ICollection<Session> Sessions { get; set; }

    }
}
