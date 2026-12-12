 namespace Skill.GravityNova
{
    using UnityEngine;

    /// <summary>
    /// グラビティノヴァ: 敵を引き寄せるスキル
    /// </summary>
    public class Logic : LogicBase
    {
        Data data;

        void Start() => data = GetSkillData<Data>();

        /// <summary>
        /// クールダウンの更新処理
        /// </summary>
        public override void UpdateCooldown() => Cooldown(data);

        /// <summary>
        /// スキルを発動する処理
        /// </summary>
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