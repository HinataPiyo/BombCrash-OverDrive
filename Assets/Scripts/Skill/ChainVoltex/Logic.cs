namespace Skill.ChainVoltex
{
    using UnityEngine;
    
    /// <summary>
    /// チェイン・ボルテックス： 敵を吸い寄せ、破壊時に周囲を巻き込む連鎖爆発を起こす。
    /// </summary>
    public class Logic : SkillBase
    {
        [SerializeField] Effect effectPrefab;

        void Initialize()
        {
            
        }

        void FireSkill(Data data)
        {
            // エフェクトの生成と初期化
            Effect effect = Instantiate(effectPrefab, data.Center, Quaternion.identity);
            effect.Initialize(data);     // データを渡して初期化
        }
    }
}