using System;
using UnityEngine;

namespace Skill.SlowField
{
    public class Logic : LogicBase
    {
        Data data;

        void Start() => data = GetSkillData<Data>();

        public override void UpdateCooldown() => Cooldown(data);

        public override void FireSkill()
        {
        }
    }
}