namespace Skill
{
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.InputSystem;

    public class SkillHandler : MonoBehaviour
    {
        [SerializeField] Transform otomo;
        [SerializeField] LogicBase[] skillLogic;        // 全てのスキルのLogicをアタッチしておく配列
        Dictionary<SkillType, LogicBase> SkillLogicMap = new ();
        readonly Dictionary<SkillType, LogicBase> ownedSkills = new (); // プレイヤーが習得しているスキルのタイプとLogicのマップ


        void Awake()
        {
            foreach(LogicBase logic in skillLogic) SkillLogicMap[logic.GetSkillType()] = logic;
        }

        void Start()
        {
            // テスト: 本来はUIでスキルを選択する
            AcquireSkill(SkillType.ChainVoltex);
            AcquireSkill(SkillType.DeadlineSniper);
        }

        /// <summary>
        /// スキルを習得する処理
        /// すでに習得しているスキルを再度習得した場合はレベルアップする
        /// </summary>
        /// <param name="skillType">習得するスキルのタイプ</param>
        public void AcquireSkill(SkillType skillType)
        {
            if(!SkillLogicMap.TryGetValue(skillType, out LogicBase logic)) return;
            if(ownedSkills.TryGetValue(skillType, out LogicBase owend)) 
            {
                owend.LevelUp();
                Debug.Log($"Leveled up skill: {skillType}, Current Level: {owend.Level}");
                return;
            }

            ownedSkills.Add(skillType, logic);
            Debug.Log($"Acquired skill: {skillType}, Current Level: {logic.Level}");
        }

        void Update()
        {
            // クールダウン終了後スキルを自動で発動する処理
            foreach(var kvp in ownedSkills) kvp.Value.UpdateCooldown();

            if(Keyboard.current.digit1Key.isPressed) 
            {
                AcquireSkill(SkillType.ChainVoltex);
                AcquireSkill(SkillType.DeadlineSniper);
            }
        }
    }

}