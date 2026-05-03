using UnityEngine;

public class ChainLine : MonoBehaviour
{
    [SerializeField] LineRenderer line;
    int maxChainCount = 0;

    /// <summary>
    /// チェーン爆発の線を描画するために必要な位置数を確保する
    /// </summary>
    /// <param name="requiredIndex">必要な位置のインデックス</param>
    void EnsureLinePositionCapacity(int requiredIndex)
    {
        if (line.positionCount <= requiredIndex)
        {
            line.positionCount = requiredIndex + 1;
        }
    }

    void Update()
    {
        // フェードアウトする
        Color startColor = line.startColor;
        startColor.a -= Time.deltaTime; // アルファ値を減少させ
        line.startColor = startColor;
        line.endColor = startColor; // 終点の色も同様に減少させる
        if (startColor.a <= 0)
        {
            Destroy(gameObject);
        }
    }

    public void Initialize(int _maxChainCount, Vector3 position)
    {
        maxChainCount = _maxChainCount;
        line.useWorldSpace = true;
        line.positionCount = 1;
        line.SetPosition(0, position);
    }

    public void SetLinePosition(int index, Vector3 position)
    {
        if (index <= maxChainCount)
        {
            EnsureLinePositionCapacity(index);
            line.SetPosition(index, position);
        }
    }
}