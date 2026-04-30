using UnityEngine;

public class BombThrow : MonoBehaviour, IPlayerModule
{
    public PlayerDataSO DataSO { get; private set; }
    public bool IsThrowing { get; private set; } = false;

    float elapsed = 0f;      // 経過時間

    public void Initialize(PlayerDataSO data)
    {
        DataSO = data;
    }

    void Update()
    {
        if (!IsThrowing)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                GameObject bomb = Instantiate(DataSO.bombPrefab, transform.position, Quaternion.identity);
                BombController ctrl = bomb.GetComponent<BombController>();
                ctrl.Initialize(Vector2.zero, DataSO.throwPower);
                IsThrowing = true;
            }
        }
        else
        {
            elapsed += Time.deltaTime;

            if (elapsed >= DataSO.throwDuration)
            {
                IsThrowing = false;
                elapsed = 0f;
            }
        }
    }
}