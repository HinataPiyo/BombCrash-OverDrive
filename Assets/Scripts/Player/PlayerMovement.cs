using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour, IPlayerModule
{
    [SerializeField] PlayerInput playerInput;
    [SerializeField] Transform moveArea;
    [SerializeField] Transform otomo;
    [SerializeField] float otomoMoveSpeed;
    [SerializeField] float otomoOffsetY = 0.2f;
    SpriteRenderer spriteRenderer;
    InputAction moveAction;
    float minX;
    float maxX;
    float direction;

    public UpgradeRunCalculator Status { get; private set; }

    public void Initialize(UpgradeRunCalculator upgrader)
    {
        Status = upgrader;
    }

    void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        moveAction = playerInput.actions.FindAction("Move");

        // 移動範囲をあらかじめ計算
        float halfWidth = moveArea.localScale.x / 2;
        float offsetX = moveArea.position.x;
        minX = offsetX - halfWidth;
        maxX = offsetX + halfWidth;
    }

    void Update()
    {
        if (GameManager.Instance.State != GameState.Playing)
        {
            direction = 0;
            return;
        }

        // 移動量計算(dirが0でないときは移動する)
        float moveAmount = direction * Status.GetMoveSpeed() * Time.deltaTime;
        Vector3 nextPos = transform.position + Vector3.right * moveAmount;
        nextPos.x = Mathf.Clamp(nextPos.x, minX, maxX);

        OtomoMove(nextPos);
        transform.position = nextPos;
        Flip(direction);
    }

    public void OnMove(InputValue value)
    {
        if (GameManager.Instance.State != GameState.Playing) return;

        // 1D Axis なので float（-1 ～ +1）
        direction = value.Get<float>();
    }

    void Flip(float hor)
    {
        if (hor > 0) spriteRenderer.flipX = true;
        else if (hor < 0) spriteRenderer.flipX = false;
    }

    void OtomoMove(Vector3 nextPos)
    {
        otomo.position = Vector3.Lerp(otomo.position, nextPos + Vector3.up * otomoOffsetY, otomoMoveSpeed * Time.deltaTime);
    }
}




