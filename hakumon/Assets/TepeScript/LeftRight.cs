using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class LeftRightPlatform : MonoBehaviour
{
    [Header("右に移動する距離")]
    [Min(0f)]
    public float moveDistance = 4f;

    [Header("移動速度")]
    [Min(0f)]
    public float moveSpeed = 2f;

    private Rigidbody2D rb;
    private Vector2 leftPosition;
    private bool movingRight = true;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        // 配置した場所を左端にする
        leftPosition = rb.position;
    }

    private void FixedUpdate()
    {
        if (moveDistance <= 0f || moveSpeed <= 0f) return;

        Vector2 rightPosition = leftPosition + Vector2.right * moveDistance;
        Vector2 target = movingRight ? rightPosition : leftPosition;

        Vector2 nextPosition = Vector2.MoveTowards(
            rb.position,
            target,
            moveSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(nextPosition);

        // 右端または左端に着いたら折り返す
        if ((nextPosition - target).sqrMagnitude < 0.000001f)
        {
            movingRight = !movingRight;
        }
    }
}