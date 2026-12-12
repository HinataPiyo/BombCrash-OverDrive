using System;
using UnityEngine;

namespace Skill.SlowField
{
    public class Logic : LogicBase
    {
        Data data;

        void Start()
        {
            data = GetSkillData<Data>();
            data.SetUp();
        }

        public override void UpdateCooldown()
        {
        }

        public override void FireSkill()
        {
        }

        public override void LevelUp()
        {
        }
    }
}