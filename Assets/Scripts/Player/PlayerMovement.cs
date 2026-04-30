using UnityEngine;

public class PlayerMovement : MonoBehaviour, IPlayerModule
{
    [SerializeField] Transform[] moveRanges;
    SpriteRenderer spriteRenderer;
    float minX;
    float maxX;

    public PlayerDataSO DataSO { get; private set; }

    public void Initialize(PlayerDataSO data)
    {
        DataSO = data;
    }

    void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        // 移動範囲をあらかじめ計算
        minX = Mathf.Min(moveRanges[0].position.x, moveRanges[1].position.x);
        maxX = Mathf.Max(moveRanges[0].position.x, moveRanges[1].position.x);
    }

    void Start()
    {

    }

    void Update()
    {
        // 入力方向取得
        float hor = Input.GetAxisRaw("Horizontal");
        Vector3 dir = new Vector3(hor, 0f, 0f) * DataSO.moveSpeed * Time.deltaTime;

        // フリップ
        if (hor > 0) spriteRenderer.flipX = true;
        else if (hor < 0) spriteRenderer.flipX = false;

        // 移動範囲を制限する
        Vector3 nextPos = transform.position + dir;
        nextPos.x = Mathf.Clamp(nextPos.x, minX, maxX);

        // 移動を反映
        transform.position = nextPos;
    }
}
