using UnityEngine;

[CreateAssetMenu(fileName = "ChainDataSO", menuName = "ChainDataSO")]
public class ChainDataSO : BombCharacteristicSO
{
    public int[] chainMaxCount = { 0, 3, 5, 10, 16, 24 };
    public float chainRadius = 1f;
    public GameObject explosionEffectPrefab;

    public override int GetMaxLevel() => chainMaxCount.Length - 1;
}