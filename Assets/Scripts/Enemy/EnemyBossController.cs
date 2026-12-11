using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ボス敵の制御クラス
/// 通常の敵のIEnemyModuleを使用し、ランダムに移動する
/// 攻撃方法
/// 1. 周囲にランダムな敵を複数召喚する
/// 2. 召喚した敵のカウント減少
/// 3. 召喚した敵を加速(移動速度増加)させる
/// 4. 召喚した敵をArea内でランダムに移動させる
/// 召喚された敵がいなくなったら再び召喚する
///
/// 召喚数はBossのカウントとにより決定
/// 召喚された敵のDurabilityは、従来の敵強化と同様
/// </summary>
public class EnemyBossController : EnemyController
{
    enum BossState { None = -1, Idle, Summon, CountDown, MoveSpeedUp, RandomMove, Stun }
    [SerializeField] int baseSummonCount = 3;
    [SerializeField] float idleTime = 3f;
    [SerializeField] float stunTime = 5f;
    [SerializeField] float nextActionTime = 2f;
    BossState state = BossState.Idle;
    int stunCounter = 0;
    bool isSummoned = false;
    float actionTimer = 0f;

    BossState[] actionState = { BossState.CountDown, BossState.MoveSpeedUp, BossState.RandomMove };

    List<EnemyController> summoned = new List<EnemyController>();

    public override void Initialize(EnemyDataSO.CopyData _data, int sortingOrder)
    {
        base.Initialize(_data, sortingOrder);
    }

    void ChangeState(BossState newState)
    {
        if (state == newState) return;

        state = newState;
        actionTimer = 0f;
        if (state == BossState.Stun) stunCounter++;
    }

    public override void DeltaTimeUpdate(float deltaTime)
    {
        base.DeltaTimeUpdate(deltaTime);

        if (GameManager.Instance.State != GameState.Playing) return;

        switch (state)
        {
            case BossState.Idle:
                if (!HasLivingSummonedEnemies() && isSummoned)
                {
                    Stun();
                    break;
                }

                actionTimer += deltaTime;
                if (actionTimer < idleTime) break;

                if (!HasLivingSummonedEnemies())
                {
                    ChangeState(BossState.Summon);
                }
                else
                {
                    NextAction();
                }
                break;

            case BossState.Summon:
                SummonEnemies();
                ChangeState(BossState.Idle);
                break;

            case BossState.CountDown:
            case BossState.MoveSpeedUp:
            case BossState.RandomMove:
                if (!HasLivingSummonedEnemies())
                {
                    Stun();
                    break;
                }

                actionTimer += deltaTime;
                if (actionTimer >= nextActionTime) ChangeState(BossState.Idle);
                break;

            case BossState.Stun:
                actionTimer += deltaTime;
                if (actionTimer >= stunTime)
                {
                    isSummoned = false;
                    ChangeState(BossState.Idle);
                }
                break;
        }
    }

    bool HasLivingSummonedEnemies()
    {
        for (int i = summoned.Count - 1; i >= 0; i--)
        {
            if (summoned[i] == null) summoned.RemoveAt(i);
        }

        return summoned.Count > 0;
    }

    /// <summary>
    /// 召喚する敵の数はBossのスタン数に応じて増加する
    /// </summary>
    void SummonEnemies()
    {
        int summonCount = baseSummonCount + stunCounter;
        summoned = EnemySpawnController.Instance.BossOrderSummomEnemies(summonCount);
        isSummoned = true;
    }

    void NextAction()
    {
        ChangeState(actionState[Random.Range(0, actionState.Length)]);
    }

    void Stun()
    {
        ChangeState(BossState.Stun);
    }

    protected override void DieAction()
    {
        EnemySpawnController.Instance.BossKilled();
        base.DieAction();
    }
}