namespace Skill
{
    using System.Collections.Generic;
    using UnityEngine;

    public class SkillHandler : MonoBehaviour
    {
        [SerializeField] Transform otomo;
        [SerializeField] LogicBase[] skillLogic;
        List<LogicBase> hasSkill = new List<LogicBase>();

        void Start()
        {
            // テスト: 本来はUIでスキルを選択する
            hasSkill.Add(skillLogic[0]);
        }

        void Update()
        {
            // クールダウン終了後スキルを自動で発動する処理
            foreach(LogicBase skill in hasSkill) skill.UpdateCooldown();
        }
    }

}