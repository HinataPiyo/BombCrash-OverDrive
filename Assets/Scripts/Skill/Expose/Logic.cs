using System;
using System.Collections.Generic;
using UnityEngine;

namespace Skill.Expose
{
    public class Logic : LogicBase
    {
        Data data;

        void Start() => data = GetSkillData<Data>();

        public override void FireSkill()
        {
            List<EnemyController> targets = EnemySpawnController.Instance.GetAllEnemies();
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