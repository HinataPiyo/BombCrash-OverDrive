namespace Skill
{
    using System.Collections;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;

    public class SkillHandler : MonoBehaviour, IResultable
    {
        [SerializeField] Transform otomo;
        [SerializeField] LogicBase[] skillLogic;        // 全てのスキルのLogicをアタッチしておく配列[SerializeField] HasSkillIconHandler hasSkillIconHandler;
        [SerializeField] HasSkillIconHandler hasSkillIconHandler;

        [Header("スキル発動時のUI")]
        [SerializeField] IconUI skillIcon_prefab;
        [SerializeField] Transform skillIconParent;
        [SerializeField] Transform otomoPosition;
        [SerializeField] float offsetY = 0.8f;
        Dictionary<SkillType, LogicBase> SkillLogicMap = new();        // 全スキルのマップ
        static readonly Dictionary<SkillType, LogicBase> OwnedSkills = new(); // プレイヤーが習得しているスキルのタイプとLogicのマップ
        static readonly int MaxSkills = 3;
        static readonly WaitForSeconds IconShowDuration = new WaitForSeconds(0.5f);
        ResultManager resultManager;

        int iconShowCount;     // SkillUI用


        public LogicBase[] GetOwnedSkillArray() => OwnedSkills.Values.ToArray();


        void Awake()
        {
            OwnedSkills.Clear();
            for (int i = 0; i < skillLogic.Length; i++)
                SkillLogicMap[skillLogic[i].GetSkillData<SkillBaseSO>().SkillType] = skillLogic[i];
        }

        void Start()
        {
            resultManager = ResultManager.Instance;
            resultManager.OnTotalingResultData += OnResult;
            // DebugMaxOutEvent();     // !テスト
        }

        void DebugMaxOutEvent()
        {
            for(int i = 0; i <= SkillBaseSO.MaxLevel; i++)
            {
                AcquireSkill(SkillType.SlowField);
                AcquireSkill(SkillType.CountSnipe);
                AcquireSkill(SkillType.Expose);
            }
        }

        void OnDestroy()
        {
            if (resultManager != null) resultManager.OnTotalingResultData -= OnResult;
        }

        /// <summary>
        /// スキルを習得する処理
        /// すでに習得しているスキルを再度習得した場合はレベルアップする
        /// </summary>
        /// <param name="skillType">習得するスキルのタイプ</param>
        public void AcquireSkill(SkillType skillType)
        {
            if (!SkillLogicMap.TryGetValue(skillType, out LogicBase logic)) return;

            // 既に持っていればレベルアップ
            if (OwnedSkills.TryGetValue(skillType, out LogicBase owend))
            {
                owend.LevelUp();
                hasSkillIconHandler.UpdateSkillIcons(new List<LogicBase>(OwnedSkills.Values));
                Debug.Log($"Acquired skill: {skillType}, Current Level: {logic.CurrentLevel.Value}");
                return;
            }

            OwnedSkills.Add(skillType, logic);
            hasSkillIconHandler.UpdateSkillIcons(new List<LogicBase>(OwnedSkills.Values));

            Debug.Log($"Acquired skill: {skillType}, Current Level: {logic.CurrentLevel.Value}");
        }

        void Update()
        {
            // クールダウン終了後スキルを自動で発動する処理
            foreach (var kvp in OwnedSkills)
            {
                bool fired = kvp.Value.UpdateCooldown();
                // スキル発動したらアイコン表示
                if(fired) ShowSkillIcon(kvp.Value.GetSkillData<SkillBaseSO>());
            }
        }

        /// <summary>
        /// ランダムにスキルを取得する
        /// </summary>
        public LogicBase[] GetRandomSkills()
        {
            var candidates = new List<LogicBase>();

            // 候補スキルを集める
            foreach (var skill in SkillLogicMap)
            {
                // 既に持ってるか
                bool owned = OwnedSkills.TryGetValue(skill.Key, out LogicBase ownedSkill);

                // 最大レベルなら除外
                if (owned && ownedSkill.CurrentLevel.IsMax()) continue;

                // 最大数なら除外
                if (!owned && OwnedSkills.Count >= MaxSkills) continue;

                // 候補に追加
                candidates.Add(owned ? ownedSkill : skill.Value);
            }

            var selected = new List<LogicBase>();

            // 選択済みスキルが少ない場合はランダムで選ぶ
            while (selected.Count < SkillSelectPanel.MaxSkillCards && candidates.Count > 0)
            {
                // ランダムで選ぶ
                int index = Random.Range(0, candidates.Count);

                // 選んだスキルを追加
                selected.Add(candidates[index]);

                // 候補から削除
                candidates.RemoveAt(index);
            }

            return selected.ToArray();
        }

        public void OnResult()
        {
            ResultManager.Instance.SetSkill(new List<LogicBase>(OwnedSkills.Values));
        }

        public bool HasSkill(SkillType type) => OwnedSkills.ContainsKey(type);

        void ShowSkillIcon(SkillBaseSO skill)
        {
            IconUI icon = Instantiate(skillIcon_prefab, skillIconParent);
            icon.SetIcon(skill.icon);
            icon.PopupAnimation(otomo, new Vector2(0, offsetY * (1f + iconShowCount)));
            iconShowCount++;
            StartCoroutine(ShowIconCoroutine());
        }

        /// <summary>
        /// アイコンを表示して1秒後に消える想定
        /// アイコンが重ならないように表示位置をずらす
        /// </summary>
        IEnumerator ShowIconCoroutine()
        {
            yield return IconShowDuration;
            iconShowCount--;
        }
    }

}