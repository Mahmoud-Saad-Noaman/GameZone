namespace GameZone.Models
{
    public class GameDevices
    {
        #region Properties
        public int GameId { get; set; }
        public Game Game { get; set; } = default!;

        public int DeviceId { get; set; }
        public Device Device { get; set; } = default!;
        #endregion
    }
}
