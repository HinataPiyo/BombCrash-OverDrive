using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour, IPlayerModule
{
    [SerializeField] Transform moveArea;
    [SerializeField] Transform otomo;
    [SerializeField] float otomoMoveSpeed;
    [SerializeField] float otomoOffsetY = 0.2f;
    SpriteRenderer spriteRenderer;
    float minX;
    float maxX;

    public UpgradeCalculator Status { get; private set; }

    public void Initialize(UpgradeCalculator upgrader)
    {
        Status = upgrader;
    }

    void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        // 移動範囲をあらかじめ計算
        float halfWidth = moveArea.localScale.x / 2;
        float offsetX = moveArea.position.x;
        minX = offsetX - halfWidth;
        maxX = offsetX + halfWidth;
    }

    void Update()
    {
        if(GameManager.Instance.State != GameState.Playing) return;
        
        // 入力方向取得
        float hor = Keyboard.current.leftArrowKey.isPressed ? -1 : Keyboard.current.rightArrowKey.isPressed ? 1 : 0;
        Vector3 dir = new Vector3(hor, 0f, 0f) * Status.GetMoveSpeed() * Time.deltaTime;

        // フリップ
        if (hor > 0) spriteRenderer.flipX = true;
        else if (hor < 0) spriteRenderer.flipX = false;

        // 移動範囲を制限する
        Vector3 nextPos = transform.position + dir;
        nextPos.x = Mathf.Clamp(nextPos.x, minX, maxX);

        // 移動を反映
        transform.position = nextPos;

        otomo.position = Vector3.Lerp(otomo.position, nextPos + Vector3.up * otomoOffsetY, otomoMoveSpeed * Time.deltaTime);
    }
}
