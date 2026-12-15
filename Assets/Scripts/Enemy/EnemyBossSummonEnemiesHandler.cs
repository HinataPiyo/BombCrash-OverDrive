using System.Collections.Generic;
using GlobalConstants;
using UnityEngine;

/// <summary>
/// 1. 召喚した敵にshieldを持たせ硬くする(1度の攻撃で壊せるが、逆に考えると必ず1度は攻撃を当てなければいけなくなる
/// 2. 召喚した敵を加速(移動速度増加)させる
/// 3. 召喚した敵をArea内でランダムに移動させる
/// </summary>
public class EnemyBossSummonEnemiesHandler : MonoBehaviour
{
    [SerializeField, Range(0, 1f)] float moveSpeedUpPercent = 0.5f;     // 50%スピード上昇

    EnemyBossController ctrl;
    List<IMoveSpeedEffect> speedUpTargets = new List<IMoveSpeedEffect>();
    List<IAssinShield> shieldTargets = new List<IAssinShield>();



    void Awake()
    {
        ctrl = GetComponent<EnemyBossController>();
    }


#region MoveSpeedUp
    public void ApplyMoveSpeedUp()
    {
        ResetMoveSpeed();

        // IMoveSpeedEffectが実装されているものだけ取得
        foreach(var e in ctrl.summoned)
        {
            if(e == null) continue;
            speedUpTargets.AddRange(e.GetComponents<IMoveSpeedEffect>());
        }

        // 効果を適用
        foreach(var m in speedUpTargets)
        {
            if(Enemy.IsDestroyed(m)) continue;
            m.SetMoveSpeedEffect(moveSpeedUpPercent, false);
        }
    }

    public void ResetMoveSpeed()
    {
        foreach(var m in speedUpTargets)
        {
            if(Enemy.IsDestroyed(m)) continue;
            m.ResetMoveSpeedEffect(moveSpeedUpPercent, false);
        }

        speedUpTargets.Clear();
    }
#endregion

#region Shield
    public void ApplyShield()
    {
        int count = ctrl.GetShieldAssignCountBySummonCount();
        shieldTargets.Clear();
        for(int i = 0; i < count && i < ctrl.summoned.Count; i++)
        {
            EnemyController e = ctrl.summoned[i];
            if(e == null) continue;
            
            IAssinShield s = e.GetComponent<IAssinShield>();
            if(s != null) shieldTargets.Add(s);
        }
        foreach(var s in shieldTargets) s.SetShield(true);
    }

    public void ResetShield() => shieldTargets.Clear();
#endregion
#region RandomWarp
    public void ApplyRandomWarp()
    {
        foreach(var e in ctrl.summoned)
        {
            Vector2 pos = EnemySpawnController.Instance.SpawnArea.GetRandomPositionWithMargin(1f);
            e.RandomPositionWarp(pos);
        }
    }
#endregion

    
}