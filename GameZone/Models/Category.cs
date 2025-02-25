    namespace GameZone.Models
    {
        public class Category : BaseEntity
        {
            #region Properties
            public ICollection<Game> Games { get; set; } = new List<Game>();
            #endregion
        
        }
    }
