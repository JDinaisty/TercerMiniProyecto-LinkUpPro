namespace Domain.Entities
{
    /// <summary>
    /// Entidad base de la cual heredan todas las entidades del dominio.
    /// </summary>
    public abstract class BaseEntity
    {
        public required Guid Id { get; set; }
        public required DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
