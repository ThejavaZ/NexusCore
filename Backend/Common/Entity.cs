using System.ComponentModel.DataAnnotations;
using Laranet.EntityFrameworkCore.Conventions;

namespace Backend.Common
{
    public class Entity : IAuditable, ISoftDeletable
    {
        [Key]
        public int Id { get; set; }
        public Guid UUID { get; set; } = Guid.NewGuid();
        [MaxLength(100)]
        public string Name { get; set; } = null!;
        [MaxLength(255)]
        public string? Description { get; set; } = null;
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset? UpdatedAt { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTimeOffset? DeletedAt { get; set; }
    }
}