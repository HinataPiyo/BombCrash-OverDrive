public static class ScrapResource
{
    static int Value = 0;
    public static event System.Action OnChange;
    public static int Get() { return Value; }
    public static void Add(int v) { Value += v; OnChange?.Invoke(); }
    public static void Sub(int v) { Value -= v; OnChange?.Invoke(); }
    public static void Set(int v) { Value = v; OnChange?.Invoke(); }
    public static void Reset() { Value = 0; OnChange?.Invoke(); }
    public static string GetString() { return Value.ToString("#,###"); }
    public static bool Has(int v) { return Value >= v; }

    public static int CalculateGetScrapsByResultScore(int kills, int score, float per)
    {
        return kills + (int)(score * per);
    }
}