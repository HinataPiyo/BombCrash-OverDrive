namespace Skill
{
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    public class SkillHandler : MonoBehaviour, IResultable
    {
        [SerializeField] Transform otomo;
        [SerializeField] LogicBase[] skillLogic;        // 全てのスキルのLogicをアタッチしておく配列[SerializeField] HasSkillIconHandler hasSkillIconHandler;
        [SerializeField] HasSkillIconHandler hasSkillIconHandler;
        Dictionary<SkillType, LogicBase> SkillLogicMap = new();        // 全スキルのマップ
        static readonly Dictionary<SkillType, LogicBase> OwnedSkills = new(); // プレイヤーが習得しているスキルのタイプとLogicのマップ


        List<SkillType> randomSelected = new();

        public LogicBase[] GetOwnedSkillArray() => OwnedSkills.Values.ToArray();


        void Awake()
        {
            OwnedSkills.Clear();
            foreach (LogicBase logic in skillLogic) SkillLogicMap[logic.GetSkillData().SkillType] = logic;
        }

        void Start()
        {
            // テスト: 本来はUIでスキルを選択する
            // AcquireSkill(SkillType.ChainVoltex);
            // AcquireSkill(SkillType.DeadlineSniper);

            ResultManager.Instance.OnTotalingResultData += OnResult;
            hasSkillIconHandler.UpdateSkillIcons(new List<LogicBase>(OwnedSkills.Values));
        }

        /// <summary>
        /// スキルを習得する処理
        /// すでに習得しているスキルを再度習得した場合はレベルアップする
        /// </summary>
        /// <param name="skillType">習得するスキルのタイプ</param>
        public void AcquireSkill(SkillType skillType)
        {
            if (!SkillLogicMap.TryGetValue(skillType, out LogicBase logic)) return;
            if (OwnedSkills.TryGetValue(skillType, out LogicBase owend)) { owend.LevelUp(); return; }

            OwnedSkills.Add(skillType, logic);
            hasSkillIconHandler.UpdateSkillIcons(new List<LogicBase>(OwnedSkills.Values));
            
            Debug.Log($"Acquired skill: {skillType}, Current Level: {logic.Level}");
        }

        void Update()
        {
            // クールダウン終了後スキルを自動で発動する処理
            foreach (var kvp in OwnedSkills) kvp.Value.UpdateCooldown();

            // if(Keyboard.current.digit1Key.isPressed) 
            // {
            //     AcquireSkill(SkillType.ChainVoltex);
            //     AcquireSkill(SkillType.DeadlineSniper);
            // }
        }

        /// <summary>
        /// ランダムにスキルを取得する
        /// </summary>
        public LogicBase[] GetRandomSkills()
        {
            // ランダム選択
            for (int i = 0; i < SkillSelectPanel.MaxSkillCards; i++)
            {
                // もし、最大回数よりスキルの数が少なかったら抜ける
                var keys = new List<SkillType>(SkillLogicMap.Keys);
                if (keys.Count <= i) break;
                SkillType t = keys[Random.Range(0, keys.Count)];
                while (randomSelected.Contains(t)) t = keys[Random.Range(0, keys.Count)];        // 重複回避
                randomSelected.Add(t);
            }

            var ret = randomSelected.ConvertAll(t => SkillLogicMap[t]).ToArray();
            randomSelected.Clear();
            return ret;
        }

        public void OnResult()
        {
            ResultManager.Instance.SetSkill(new List<LogicBase>(OwnedSkills.Values));
        }
    }

}