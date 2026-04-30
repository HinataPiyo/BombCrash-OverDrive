public interface IPlayerModule
{
    PlayerDataSO DataSO { get; }
    void Initialize(PlayerDataSO data);
}