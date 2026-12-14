using UnityEngine;
using UnityEngine.InputSystem;

public class BombThrow : MonoBehaviour
{
    public bool IsThrowing { get; private set; } = false;
    [SerializeField] PlayerInput playerInput;
    [SerializeField] Transform throwPoint;
    [SerializeField] Transform enemySpawnArea;
    [SerializeField] BombCooltimeBar cooltimeBar;

    System.Action throwAnim;

    float direction;

    float m_aimVerticalSpeed;
    GameObject bombPrefab;
    GameObject explosionPrefab;
    float elapsed = 0f;      // 経過時間
    float minY, maxY;

    bool isPressed;
    InputAction bombThrowAction;

    UpgradeRunCalculator upgrade;

    void Awake()
    {
        float y = enemySpawnArea.localScale.y / 2;
        float offset = enemySpawnArea.position.y;
        minY = offset - y;
        maxY = offset + y;
    }

    public void Initialize(GameObject bomb, GameObject explosion, float aimVerticalSpeed, System.Action throwAnim)
    {
        m_aimVerticalSpeed = aimVerticalSpeed;
        bombPrefab = bomb;
        explosionPrefab = explosion;
        this.throwAnim = throwAnim;
    }

    void Start()
    {
        upgrade = GameManager.Instance.RunCalculator;
        bombThrowAction = playerInput.actions.FindAction("BombThrow", true);
        ResultManager.Instance.OnTotalingResultData += OnTimeUp;
    }

    void OnDestroy()
    {
        if(ResultManager.Instance != null)
            ResultManager.Instance.OnTotalingResultData -= OnTimeUp;
    }

    void OnTimeUp()
    {
        IsThrowing = false;
        throwPoint.gameObject.SetActive(false);
    }

    void Update()
    {
        if(GameManager.Instance.IsGamePaused)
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
            if (isPressed || bombThrowAction.IsPressed())
            {
                throwAnim.Invoke();     // 投擲アニメーションを再生
                GameObject bomb = Instantiate(bombPrefab, transform.position, Quaternion.identity);
                BombController ctrl = bomb.GetComponent<BombController>();
                ctrl.Initialize(throwPoint.position, explosionPrefab, upgrade);
                cooltimeBar.SetValue(0f, upgrade.GetThrowDuration());
                IsThrowing = true;
                isPressed = false;
            }
        }
        else
        {
            elapsed += Time.deltaTime;
            cooltimeBar.SetValue(elapsed, upgrade.GetThrowDuration());
            
            if (elapsed >= upgrade.GetThrowDuration())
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