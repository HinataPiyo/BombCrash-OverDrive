using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] PlayerInput playerInput;
    [SerializeField] Transform moveArea;

    [Header("オトモ")]
    [SerializeField] Transform otomo;
    [SerializeField] float otomoMoveSpeed;
    [SerializeField] float otomoOffsetY = 0.2f;
    SpriteRenderer playerSprite;
    SpriteRenderer otomoSprite;
    float minX;
    float maxX;
    float direction;

    UpgradeRunCalculator upgrade;

    void Awake()
    {
        playerSprite = GetComponentInChildren<SpriteRenderer>();
        otomoSprite = otomo.GetComponentInChildren<SpriteRenderer>();

        // 移動範囲をあらかじめ計算
        float halfWidth = moveArea.localScale.x / 2;
        float offsetX = moveArea.position.x;
        minX = offsetX - halfWidth;
        maxX = offsetX + halfWidth;
    }

    void Start()
    {
        upgrade = GameManager.Instance.RunCalculator;
    }

    void Update()
    {
        if (GameManager.Instance.IsGamePaused)
        {
            direction = 0;
            return;
        }

        // 移動量計算(dirが0でないときは移動する)
        float moveAmount = direction * upgrade.GetMoveSpeed() * Time.deltaTime;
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
        if (hor > 0) playerSprite.flipX = true;
        else if (hor < 0) playerSprite.flipX = false;
    }

    void OtomoMove(Vector3 nextPos)
    {
        otomo.position = Vector3.Lerp(otomo.position, nextPos + Vector3.up * otomoOffsetY, otomoMoveSpeed * Time.deltaTime);
        if(otomo.position.x > nextPos.x) otomoSprite.flipX = false;
        else if(otomo.position.x < nextPos.x) otomoSprite.flipX = true;
    }
}




