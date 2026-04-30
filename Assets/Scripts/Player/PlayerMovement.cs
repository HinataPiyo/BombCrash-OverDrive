using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] Transform[] moveRanges;
    SpriteRenderer spriteRenderer;
    float minX;
    float maxX;

    void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        minX = Mathf.Min(moveRanges[0].position.x, moveRanges[1].position.x);
        maxX = Mathf.Max(moveRanges[0].position.x, moveRanges[1].position.x);
    }

    void Start()
    {

    }

    void Update()
    {
        float hor = Input.GetAxisRaw("Horizontal");
        Vector3 dir = new Vector3(hor, 0f, 0f) * moveSpeed * Time.deltaTime;
        if (hor > 0) spriteRenderer.flipX = true;
        else if (hor < 0) spriteRenderer.flipX = false;

        Vector3 nextPos = transform.position + dir;
        nextPos.x = Mathf.Clamp(nextPos.x, minX, maxX);

        transform.position = nextPos;
    }
}
