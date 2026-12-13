using UnityEngine;

namespace Skill.Mine
{
    public class Logic : LogicBase
    {
        Data data;

        void Start() => data = GetSkillData<Data>();

        public override void FireSkill()
        {
            for(int i = 0; i < data.MultiEffect.GetMultiCount(CurrentLevel.Value); i++)
            {
                Vector3 spawnPos = EnemySpawnController.Instance.SpawnArea.GetRandomPositionWithMargin(data.SpawnMargin);
                Effect effect = Instantiate(data.GetEffect<Effect>(), spawnPos, Quaternion.identity);
                float damage = data.Explosion.ModifiedStrength(GetBaseStrength(), CurrentLevel.Value);
                effect.Initialize(data, CurrentLevel, damage);
            }
        }
    }
}