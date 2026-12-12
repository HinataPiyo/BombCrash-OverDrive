namespace GlobalConstants
{
    public class Level
    {
        public int Value { get; private set; } = 0;
        public int Max { get; private set; } = 10;
        public void LevelUp() => Value++;
        public void Reset() => Value = 0;
        public bool IsMax() => Value >= Max;
        public bool IsMin() => Value <= 0;
        public void Decrease() => Value--;
        public void SetMax(int max) => Max = max;
        public void SetValue(int value) => Value = value;
        public Level(int value, int max = 10) { Value = value; Max = max; }
    }
}