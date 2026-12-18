using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ボス敵の制御クラス
/// 通常の敵のIEnemyModuleを使用し、ランダムに移動する
/// 攻撃方法
/// 1. 周囲にランダムな敵を複数召喚する
/// 2. 召喚した敵にshieldを持たせ硬くする(1度の攻撃で壊せるが、逆に考えると必ず1度は攻撃を当てなければいけなくなる)
/// 3. 召喚した敵を加速(移動速度増加)させる
/// 4. 召喚した敵をArea内でランダムに移動させる
/// 召喚された敵がいなくなったら再び召喚する
///
/// 召喚数はbaseSummonCountにより決定
/// 召喚された敵のDurabilityは、従来の敵強化と同様
/// </summary>
public class EnemyBossController : EnemyController
{
    enum BossState { None = -1, Idle, Move, Summon, Action }
    enum ActionType { None = -1, AssinShield, SpeedUp, RandomWarp, Max}
    [SerializeField] int baseSummonCount = 3;
    [SerializeField] float idleTime = 1f;
    [SerializeField] float actionDuration = 1f;
    [SerializeField] float nextActionTime = 2f;

    [SerializeField] int[] shieldAssignCount = { 1, 1, 2, 2, 3 };
    public int GetShieldAssignCountBySummonCount() 
    {
        // 敵の数が想定数より多ければ最後の値を使う
        if(summonCount >= shieldAssignCount.Length) summonCount = shieldAssignCount.Length - 1;
        return shieldAssignCount[summonCount];
    }
    BossState state = BossState.Idle;
    ActionType action = ActionType.None;
    int summonCount;

    EnemyBossSummonEnemiesHandler handler;
    float actionTimer = 0f;

    static readonly MovementType[] movementTypes =
    {
        MovementType.UpDown,
        MovementType.LeftRight,
        MovementType.Bounce
    };

    [field: SerializeField] public List<EnemyController> summoned = new List<EnemyController>();
    IEnemyModule[] movementModules;

    public override void Initialize(EnemyDataSO.CopyData _data, int sortingOrder)
    {
        base.Initialize(_data, sortingOrder);
        movementModules = GetComponents<IEnemyModule>();
        handler = GetComponent<EnemyBossSummonEnemiesHandler>();
        BossMovementStop();
    }

    void ChangeState(BossState newState)
    {
        if (state == newState) return;
        state = newState;

        actionTimer = 0f;
    }

    public override void DeltaTimeUpdate(float deltaTime)
    {
        base.DeltaTimeUpdate(deltaTime);

        if (GameManager.Instance.IsGamePaused) return;
        switch (state)
        {
            case BossState.Idle:
                actionTimer += deltaTime;
                if (actionTimer < idleTime) break;

                BossMovement();
                ChangeState(BossState.Move);
                break;

            case BossState.Move:
                actionTimer += deltaTime;
                if (actionTimer >= nextActionTime)
                {
                    BossMovementStop();
                    if (!HasLivingSummonedEnemies())
                    {
                        ChangeState(BossState.Summon);
                    }
                    else
                    {
                        NextAction();
                    }
                }
                break;

            case BossState.Summon:
                SummonEnemies();
                ChangeState(BossState.Idle);
                break;

            case BossState.Action:
                // 行動中の処理
                if (!HasLivingSummonedEnemies())
                {
                    ResetActionEffect();
                    ChangeState(BossState.Idle);
                    break;
                }

                actionTimer += deltaTime;
                // 行動時間が経過したら待機へ（Animationのため）
                if (actionTimer >= actionDuration)
                {
                    ResetActionEffect();        // 行動効果をリセット
                    ChangeState(BossState.Idle);
                }
                break;
        }
    }

    /// <summary>
    /// 召喚した敵が生きているか
    /// </summary>
    bool HasLivingSummonedEnemies()
    {
        for (int i = summoned.Count - 1; i >= 0; i--)
        {
            if (summoned[i] == null) summoned.RemoveAt(i);
        }

        return summoned.Count > 0;
    }

    /// <summary>
    /// 設定された数の敵を召喚する
    /// </summary>
    void SummonEnemies()
    {
        anim.SetTrigger("BossAction");
        int summonAmount = baseSummonCount + summonCount;
        summonAmount = EnemySpawnController.Instance.GetBossSummonCount(
            baseSummonCount,
            summonCount,
            data.bossSpawnCount,
            data.bossElapsedTime);
        summoned = EnemySpawnController.Instance.BossOrderSummomEnemies(summonAmount);
        summonCount++;
    }

    /// <summary>
    /// 召喚した敵の動きを制御する処理を決める
    /// </summary>
    void NextAction()
    {
        // randomに次の行動を決める
        action = (ActionType)Random.Range(0, (int)ActionType.Max);

        switch(action)
        {
            case ActionType.AssinShield:
                handler.ApplyShield();
                break;
            case ActionType.SpeedUp:
                handler.ApplyMoveSpeedUp();
                break;
            case ActionType.RandomWarp:
                handler.ApplyRandomWarp();
                break;
        }

        anim.SetTrigger("BossAction");
        ChangeState(BossState.Action);
    }

    /// <summary>
    /// NextActionで適用した効果をリセットする
    /// </summary>
    void ResetActionEffect()
    {
        switch(action)
        {
            case ActionType.AssinShield:
                handler.ResetShield();
                break;
            case ActionType.SpeedUp:
                handler.ResetMoveSpeed();
                break;
        }

        action = ActionType.None;
    }

    protected override void DieAction()
    {
        ResetActionEffect();
        EnemySpawnController.Instance.BossKilled();
        base.DieAction();
    }

    /// <summary>
    /// MovementTypeからランダムな組み合わせを選んでボスに適用する
    /// </summary>
    void BossMovement()
    {
        // ランダムに移動タイプを選ぶ
        int movementMask = Random.Range(1, 1 << movementTypes.Length);
        MovementType selectedMovement = MovementType.Idle;

        // 選ばれた移動タイプを決定
        for (int i = 0; i < movementTypes.Length; i++)
        {
            if ((movementMask & (1 << i)) != 0)
                selectedMovement |= movementTypes[i];
        }

        data.moveType = selectedMovement;
        modules.Clear();        // 前のモジュールをクリア

        // 選ばれたモジュールを有効化
        foreach (IEnemyModule module in movementModules)
        {
            bool isSelected = selectedMovement.HasFlag(module.Type);        // モジュールが選ばれたか
            module.SetEnabled(isSelected);      // 選ばれた場合のみ有効化

            if (!isSelected) continue;

            module.Initialize(data, Random.Range(data.moveSpeedMin, data.moveSpeedMax));
            modules.Add(module);
        }
    }

    void BossMovementStop()
    {
        data.moveType = MovementType.Idle;
        modules.Clear();

        foreach (IEnemyModule module in movementModules)
        {
            module.SetEnabled(false);
        }
    }
}