namespace GameZone.Models
{
    public class Game : BaseEntity
    {
        #region Properties
        [MaxLength(length: 2500)]
        public string Descripotion { get; set; } = string.Empty;

        [MaxLength(length: 500)]
        public String Cover { get; set; } = string.Empty;

        public int CategoryId { get; set; }

        public Category Category { get; set; } = default!;

        // Relation many to many
        public ICollection<GameDevices> Devices { get; set; } = new List<GameDevices>();
        #endregion
    }
}
