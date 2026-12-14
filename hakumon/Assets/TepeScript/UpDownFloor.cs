using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class UpDownFloor : MonoBehaviour
{
    [Header("移動方向（上=true、下=false）")]
    public bool moveUp = true;

    [Header("移動する距離")]
    [Min(0f)]
    public float moveDistance = 4f;

    [Header("移動速度")]
    [Min(0f)]
    public float moveSpeed = 2f;

    [Header("乗ってから動き始めるまでの時間")]
    [Min(0f)]
    public float startDelay = 0.2f;

    [Header("目的地で停止する時間")]
    [Min(0f)]
    public float returnDelay = 0.5f;

    private Rigidbody2D rb;

    private Vector2 startPosition;
    private Vector2 targetPosition;

    private bool activated = false;
    private bool returning = false;

    private float timer = 0f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        // 最初の位置を保存
        startPosition = rb.position;

        // 移動先を決める
        if (moveUp)
        {
            targetPosition =
                startPosition + Vector2.up * moveDistance;
        }
        else
        {
            targetPosition =
                startPosition + Vector2.down * moveDistance;
        }
    }

    private void FixedUpdate()
    {
        if (!activated) return;

        // 行きと帰りで待ち時間を変更
        float waitTime = returning ? returnDelay : startDelay;

        if (timer < waitTime)
        {
            timer += Time.fixedDeltaTime;
            return;
        }

        // 行きと帰りで目的地を変更
        Vector2 target = returning
            ? startPosition
            : targetPosition;

        // 一定速度で移動
        Vector2 nextPosition = Vector2.MoveTowards(
            rb.position,
            target,
            moveSpeed * Time.fixedDeltaTime
        );

        rb.MovePosition(nextPosition);

        // 目的地に到着
        if (nextPosition == target)
        {
            timer = 0f;

            if (!returning)
            {
                // 帰りの移動に切り替える
                returning = true;
            }
            else
            {
                // 元の位置に戻ったらリセット
                returning = false;
                
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        // 移動中は再起動しない
        if (activated) return;

        Player player =
            collision.gameObject.GetComponentInParent<Player>();

        if (player == null) return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            // 通常重力で上に乗った
            if (player.gravityDirection.y < 0f &&
                contact.normal.y < -0.5f)
            {
                activated = true;
                return;
            }

            // 反転重力で裏側に乗った
            if (player.gravityDirection.y > 0f &&
                contact.normal.y > 0.5f)
            {
                activated = true;
                return;
            }
        }
    }

    // Sceneビューで移動先を表示
    private void OnDrawGizmosSelected()
    {
        Vector3 start = Application.isPlaying
            ? (Vector3)startPosition
            : transform.position;

        Vector3 direction = moveUp
            ? Vector3.up
            : Vector3.down;

        Vector3 end = start + direction * moveDistance;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(start, end);

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(end, 0.2f);
    }
}