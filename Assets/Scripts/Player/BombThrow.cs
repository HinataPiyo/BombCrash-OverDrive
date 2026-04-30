using UnityEngine;

public class BombThrow : MonoBehaviour, IPlayerModule
{
    public PlayerDataSO DataSO { get; private set; }
    public bool IsThrowing { get; private set; } = false;
    [SerializeField] Transform throwPoint;
    [SerializeField] Transform enemySpawnArea;

    System.Action throwAnim;

    float elapsed = 0f;      // 経過時間
    float minY, maxY;

    void Awake()
    {
        float y = enemySpawnArea.localScale.y / 2;
        float offset = enemySpawnArea.position.y;
        minY = offset - y;
        maxY = offset + y;
    }

    public void Initialize(PlayerDataSO data)
    {
        DataSO = data;
    }

    public void Initialize(PlayerDataSO data, System.Action _throwAnim)
    {
        DataSO = data;
        throwAnim = _throwAnim;
    }

    void Update()
    {
        float ver = Input.GetAxisRaw("Vertical");
        Vector3 point = new Vector3(0f, ver, 0f) * DataSO.aimVerticalSpeed * Time.deltaTime;
        // 移動範囲を制限する
        Vector3 nextPos = throwPoint.position + point;
        nextPos.y = Mathf.Clamp(nextPos.y, minY, maxY);
        throwPoint.position = nextPos;

        if (!IsThrowing)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                throwAnim.Invoke();     // 投擲アニメーションを再生
                GameObject bomb = Instantiate(DataSO.bombPrefab, transform.position, Quaternion.identity);
                BombController ctrl = bomb.GetComponent<BombController>();
                ctrl.Initialize(throwPoint.position, DataSO.throwPower, DataSO.explosionPrefab, DataSO.explosionRadius);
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