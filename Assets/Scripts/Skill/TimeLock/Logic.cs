using System.Collections.Generic;

namespace Skill.TimeLock
{
    public class Logic : LogicBase
    {
        Data data;

        void Start() => data = GetSkillData<Data>();

        public override void FireSkill()
        {
            int targetCount = data.MultiEffect.GetMultiCount(CurrentLevel.Value);   // 現在のレベルに応じた狙う敵の数を取得
            List<EnemyController> targets = EnemySpawnController.Instance.GetNotCountStopEnemies(targetCount);   // カウントが低い敵を取得
            int count = 0;
            foreach (var target in targets)
            {
                if (target != null)
                {
                    Effect effect = Instantiate(data.GetEffect<Effect>(), target.transform);
                    effect.Initialize(data, CurrentLevel, target.transform);
                }
                count++;
            }
        }
    }
}