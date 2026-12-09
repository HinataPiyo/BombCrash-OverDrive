public interface IPlayerModule
{
    UpgradeRunCalculator Upgrade { get; }
    void Initialize(UpgradeRunCalculator upgrader);
}