public interface IPlayerModule
{
    UpgradeRunCalculator Status { get; }
    void Initialize(UpgradeRunCalculator upgrader);
}