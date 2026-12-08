using UnityEngine;
using UnityEngine.InputSystem;

public class BombThrow : MonoBehaviour, IPlayerModule
{
    public UpgradeCalculator Status { get; private set; }
    public bool IsThrowing { get; private set; } = false;
    [SerializeField] Transform throwPoint;
    [SerializeField] Transform enemySpawnArea;
    [SerializeField] BombCooltimeBar cooltimeBar;

    System.Action throwAnim;

    float m_aimVerticalSpeed;
    GameObject bombPrefab;
    GameObject explosionPrefab;
    float elapsed = 0f;      // 経過時間
    float minY, maxY;

    void Awake()
    {
        float y = enemySpawnArea.localScale.y / 2;
        float offset = enemySpawnArea.position.y;
        minY = offset - y;
        maxY = offset + y;
    }
    public void Initialize(UpgradeCalculator upgrader) { Status = upgrader; }
    public void Initialize(UpgradeCalculator upgrader, GameObject bomb,
        GameObject explosion, float aimVerticalSpeed, System.Action throwAnim)
    {
        Status = upgrader;
        m_aimVerticalSpeed = aimVerticalSpeed;
        bombPrefab = bomb;
        explosionPrefab = explosion;
        this.throwAnim = throwAnim;

        cooltimeBar.SetValue(Status.GetThrowDuration(), Status.GetThrowDuration());
    }

    void Update()
    {
        if(GameManager.Instance.State != GameState.Playing) return;
        
        float ver = Keyboard.current.upArrowKey.isPressed ? 1 : Keyboard.current.downArrowKey.isPressed ? -1 : 0;
        Vector3 point = new Vector3(0f, ver, 0f) * m_aimVerticalSpeed * Time.deltaTime;
        // 移動範囲を制限する
        Vector3 nextPos = throwPoint.position + point;
        nextPos.y = Mathf.Clamp(nextPos.y, minY, maxY);
        throwPoint.position = nextPos;

        if (!IsThrowing)
        {
            if (Keyboard.current.spaceKey.isPressed)
            {
                throwAnim.Invoke();     // 投擲アニメーションを再生
                GameObject bomb = Instantiate(bombPrefab, transform.position, Quaternion.identity);
                BombController ctrl = bomb.GetComponent<BombController>();
                ctrl.Initialize(throwPoint.position, explosionPrefab, Status);
                cooltimeBar.SetValue(0f, Status.GetThrowDuration());
                IsThrowing = true;
            }
        }
        else
        {
            elapsed += Time.deltaTime;
            cooltimeBar.SetValue(elapsed, Status.GetThrowDuration());
            
            if (elapsed >= Status.GetThrowDuration())
            {
                IsThrowing = false;
                elapsed = 0f;
            }
        }
    }
}