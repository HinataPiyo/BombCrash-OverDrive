using UnityEngine;

public class BombThrow : MonoBehaviour, IPlayerModule
{
    public PlayerDataSO DataSO { get; private set; }
    public bool IsThrowing { get; private set; } = false;
    [SerializeField] Transform throwPoint;

    float elapsed = 0f;      // 経過時間

    public void Initialize(PlayerDataSO data)
    {
        DataSO = data;
    }

    void Update()
    {
        float ver = Input.GetAxisRaw("Vertical");
        Vector3 point = new Vector3(0f, ver * DataSO.aimVerticalSpeed * Time.deltaTime, 0f);
        throwPoint.position += point;

        if (!IsThrowing)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                GameObject bomb = Instantiate(DataSO.bombPrefab, transform.position, Quaternion.identity);
                BombController ctrl = bomb.GetComponent<BombController>();
                ctrl.Initialize(throwPoint.position, DataSO.throwPower);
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