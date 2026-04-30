using UnityEngine;

[CreateAssetMenu(fileName = "PlayerDataSO", menuName = "Config/PlayerDataSO")]
public class PlayerDataSO : ScriptableObject
{
    public float moveSpeed = 5f;
    public float throwPower = 10f;
}