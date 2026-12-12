using System;
using UnityEngine;

namespace Skill.Expose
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