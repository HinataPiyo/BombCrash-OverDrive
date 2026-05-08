namespace Skill.ChainVoltex
{
    using UnityEngine;
    
    /// <summary>
    /// チェイン・ボルテックス： 敵を吸い寄せ、破壊時に周囲を巻き込む連鎖爆発を起こす。
    /// </summary>
    public class Logic : LogicBase
    {
        [SerializeField] Effect effectPrefab;
        [SerializeField] Data data;

        public override SkillType GetSkillType() => data.SkillType;     // データSOからスキルタイプを取得して返す

        void Start() => data.SetUp();  // データの初期化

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
            Vector2 spawnPos = EnemySpawnController.I.SpawnArea.GetRandomPositionWithMargin(data.SpawnMargin);
            // エフェクトの生成と初期化
            Effect effect = Instantiate(effectPrefab);
            effect.Initialize(data, spawnPos);     // データを渡して初期化
        }

        public override void LevelUp()
        {
            if(Level >= SkillBaseSO.MaxLevel) return;   // 既に最大レベルの場合はこれ以上レベルアップできないようにする
            Level++;
            data.SetUp(Level);  // レベルアップに伴うデータの成長を反映させるため、再度SetUp()を呼び出す
        }
    }
}