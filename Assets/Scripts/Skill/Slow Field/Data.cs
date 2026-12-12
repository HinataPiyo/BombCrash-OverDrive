namespace Skill.SlowField
{
    public class Data : SkillBaseSO
    {
        public override SkillType SkillType => SkillType.SlowField;
        public override void SetUp(int skillLevel = 0)
        {
        }

        public override string GetDescriptionByLevel(int skillLevel)
        {
            return "";
        }

    }
}