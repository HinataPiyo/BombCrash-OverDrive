public interface IEnemyModule
{
    EnemyDataSO.CopyData DataSO { get; }
    MovementType Type { get; }
    void Initialize(EnemyDataSO.CopyData data, float moveSpeed);
    void mUpdate(float deltaTime);
    void SetEnabled(bool enabled);
}

public interface IMoveSpeedEffect
{
    bool IsSlowed { get; }
    void SetMoveSpeedEffect(float percent, bool isSlow);
    void ResetMoveSpeedEffect(float percent, bool isSlow);
}

public interface ICountStopEffect
{
    bool IsCountStop { get; }
    void SetCountStop(bool stop);
}

public interface IExposeEffect
{
    bool IsExposed { get; }
    void SetExposedEffect(float percent, bool exposed);
    void ResetExposeEffect();
}

public interface IAssinShield
{
    bool HasShield { get; }
    void SetShield(bool active);
}


/// <summary>
/// 敵がプレイヤーから影響を受けているかを確認するためのインターフェース
/// </summary>
public interface IPlayerAffectable
{
    bool IsAffectedByPlayer { get; }
    void SetAffectedByPlayer(bool affected);
}

public interface ITimeRewindEffect
{
    void TimeRewind(float time);
}