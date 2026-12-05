namespace MudSharp.GameItems.Interfaces
{
    public delegate void PowerEvent();

    public interface IConsumePower : IGameItemComponent
    {
        double PowerConsumptionInWatts { get; }
        void OnPowerCutIn();
        void OnPowerCutOut();
    }

    /// <summary>
    /// Supplies the requested draw for endpoints whose actual consumption falls when power is cut.
    /// </summary>
    public interface IReportPowerDemand
    {
        double RequestedPowerInWatts { get; }
    }

    public static class PowerDemandExtensions
    {
        public static double GetRequestedPowerInWatts(this IConsumePower consumer)
        {
            return consumer is IReportPowerDemand endpoint
                ? endpoint.RequestedPowerInWatts
                : consumer.PowerConsumptionInWatts;
        }
    }
}
