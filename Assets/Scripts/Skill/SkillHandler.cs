using UnityEngine;

public class SkillHandler : MonoBehaviour
{
    [SerializeField] Transform otomo;
    [SerializeField] Skill.LogicBase[] skillLogic;

    [ContextMenu("Test Fire Skill")]
    void TestFireSkill()
    {
        foreach(Skill.LogicBase logic in skillLogic)
        {
            logic.FireSkill();
        }
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            TestFireSkill();
        }
    }
}