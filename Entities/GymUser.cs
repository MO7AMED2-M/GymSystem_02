using GymSystem_01.Entities.Enums;

namespace GymSystem_01.Entities
{
    public class GymUser : BaseEntity
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
        public string Phone { get; set; } = default!;
        public DateOnly DateOfBirty { get; set; } 
        public Gender Gender { get; set; }
        public Address Address { get; set; } = default!;

    }
}
