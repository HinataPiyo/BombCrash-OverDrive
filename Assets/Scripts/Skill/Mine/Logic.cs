using System;
using UnityEngine;

namespace Skill.Mine
{
    public class Logic : LogicBase
    {
        Data data;

        void Start() => data = GetSkillData<Data>();

        public override void FireSkill()
        {
        }
    }
}