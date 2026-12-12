using System;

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

    public static class Enemy
    {
        /// <summary>
        /// 破棄されているかの確認
        /// </summary>
        /// <param name="effect">確認する対象</param>
        /// <returns>破棄されているか</returns>
        public static bool IsDestroyed(IMoveSpeedEffect effect)
        {
            return effect == null || effect is UnityEngine.Object unityObject && unityObject == null;
        }
    }
}