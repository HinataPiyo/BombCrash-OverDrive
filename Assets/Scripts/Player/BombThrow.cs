using UnityEngine;
using UnityEngine.InputSystem;

public class BombThrow : MonoBehaviour, IPlayerModule
{
    public UpgradeRunCalculator Status { get; private set; }
    public bool IsThrowing { get; private set; } = false;
    [SerializeField] PlayerInput playerInput;
    [SerializeField] Transform throwPoint;
    [SerializeField] Transform enemySpawnArea;
    [SerializeField] BombCooltimeBar cooltimeBar;

    System.Action throwAnim;
    InputAction aimAction;

    float direction;

    float m_aimVerticalSpeed;
    GameObject bombPrefab;
    GameObject explosionPrefab;
    float elapsed = 0f;      // 経過時間
    float minY, maxY;

    void Awake()
    {
        aimAction = playerInput.actions.FindAction("Aim");
        float y = enemySpawnArea.localScale.y / 2;
        float offset = enemySpawnArea.position.y;
        minY = offset - y;
        maxY = offset + y;
    }
    public void Initialize(UpgradeRunCalculator upgrader) { Status = upgrader; }
    public void Initialize(UpgradeRunCalculator upgrader, GameObject bomb,
        GameObject explosion, float aimVerticalSpeed, System.Action throwAnim)
    {
        Status = upgrader;
        m_aimVerticalSpeed = aimVerticalSpeed;
        bombPrefab = bomb;
        explosionPrefab = explosion;
        this.throwAnim = throwAnim;
    }

    void Update()
    {
        if(GameManager.Instance.State != GameState.Playing)
        {
            direction = 0;
            return;
        }
        
        Vector3 point = new Vector3(0f, direction, 0f) * m_aimVerticalSpeed * Time.deltaTime;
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

    public void OnAim(InputValue value)
    {
        direction = value.Get<float>();
    }
}