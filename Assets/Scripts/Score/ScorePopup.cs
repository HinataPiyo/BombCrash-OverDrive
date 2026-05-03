using TMPro;
using UnityEngine;

public class ScorePopup : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI scoreText;
    public void Initialize(int score)
    {
        Color color = GetColorByScore(score);
        scoreText.colorGradient = new VertexGradient(color, color, Color.white, Color.white);
        scoreText.text = score.ToString();
    }

    Color GetColorByScore(int score)
    {
        if (score >= ScoreCalculator.MaxScore) return Color.red;
        else if (score >= ScoreCalculator.MaxScore * 0.75) return Color.orange;
        else if (score >= ScoreCalculator.MaxScore * 0.5) return Color.yellow;
        else if (score >= ScoreCalculator.MaxScore * 0.25) return Color.green;
        else return Color.gray;
    }
}