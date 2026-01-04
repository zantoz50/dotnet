namespace LearnDotNet.Domain.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTimeOffset CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public DateTimeOffset? LastUpdatedAt { get; set; }
        public string LastUpdatedBy { get; set; }
    }
}
