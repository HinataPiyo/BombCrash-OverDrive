using UnityEngine;

namespace Skill.SlowField
{
    public class Logic : LogicBase
    {
        Data data;

        void Start() => data = GetSkillData<Data>();

        public override void UpdateCooldown() => Cooldown(data);

        // スキル発動
        public override void FireSkill()
        {
            // マージンを考慮してスポーン位置を取得(なるべく内側に生成したいから)
            Vector2 spawnPos = EnemySpawnController.Instance.SpawnArea.GetRandomPositionWithMargin(data.SpawnMargin);
            // エフェクトの生成と初期化
            Effect effect = Instantiate(data.GetEffect<Effect>());
            effect.Initialize(data, CurrentLevel, spawnPos);     // データを渡して初期化
        }
    }
}