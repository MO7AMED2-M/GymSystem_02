using System.ComponentModel.DataAnnotations.Schema;

namespace GymSystem_01.Entities
{
    public class BaseEntity
    {
        public int Id { get; set; }
        public DateTime UpdatedAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
