public interface IPlayerModule
{
    UpgradeCalculator Status { get; }
    void Initialize(UpgradeCalculator upgrader);
}