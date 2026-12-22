using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class UpDown : MonoBehaviour
{
    [Header("上に移動する距離")]
    [Min(0f)]
    public float moveDistance = 4f;

    [Header("最大移動速度")]
    [Min(0f)]
    public float moveSpeed = 2f;

    [Header("最大加速度")]
    [Min(0.1f)]
    public float maxAcceleration = 6f;

    private Rigidbody2D rb;
    private Vector2 bottomPosition;
    private float phase = 0f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        bottomPosition = rb.position;
    }

    private void FixedUpdate()
    {
        if (moveDistance <= 0f || moveSpeed <= 0f)
            return;

        float halfDistance = moveDistance / 2f;

        // 速度と加速度が大きくなりすぎないようにする
        float angularSpeed = Mathf.Min(
            moveSpeed / halfDistance,
            Mathf.Sqrt(maxAcceleration / halfDistance)
        );

        phase += angularSpeed * Time.fixedDeltaTime;
        phase = Mathf.Repeat(phase, 2f * Mathf.PI);

        // cosを使って滑らかに往復する
        float height = halfDistance * (1f - Mathf.Cos(phase));

        Vector2 nextPosition =
            bottomPosition + Vector2.up * height;

        rb.MovePosition(nextPosition);
    }
}