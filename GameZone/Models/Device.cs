namespace GameZone.Models
{
    public class Device : BaseEntity
    {
        #region Properties
        [MaxLength(length: 50)]
        public string Icone { get; set; } = string.Empty;
        #endregion
    }
}
