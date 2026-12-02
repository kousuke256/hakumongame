using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class KillWave : MonoBehaviour
{
    [Header("波の動き")]
    [Min(0.1f)] public float speed = 8f;
    [Min(0.1f)] public float maxRadius = 16f;

    [Header("波の見た目")]
    [Min(8)] public int pointCount = 128;
    [Min(0.01f)] public float width = 0.3f;

    [Header("死亡する重力方向（発射時に敵から受け取る）")]
    public bool KillDirection = true;

    [Header("輪の色")]
    public Color killUpColor = Color.magenta;
    public Color killDownColor = Color.red;
    public Color coreColor = Color.white;
    public LineRenderer coreLine;

    [Header("安全な重力の向きを示す矢印")]
    public SpriteRenderer leftArrow;
    public SpriteRenderer rightArrow;

    [Header("矢印の色")]
    public Color upArrowColor = Color.red;
    public Color downArrowColor = Color.magenta;

    private Player player;
    private BoxCollider2D playerBody;
    private LineRenderer line;

    private float radius;
    private float previousNear;
    private float previousFar;
    private bool hasHit;

    void Awake()
    {
        line = GetComponent<LineRenderer>();

        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = pointCount;
        line.startWidth = line.endWidth = width;

        coreLine.useWorldSpace = false;
        coreLine.loop = true;
        coreLine.positionCount = pointCount;
        coreLine.startWidth = coreLine.endWidth = width / 5f;
        coreLine.startColor = coreLine.endColor = coreColor;

        // 細い芯を外側の輪より手前に表示する
        coreLine.sortingLayerID = line.sortingLayerID;
        coreLine.sortingOrder = line.sortingOrder + 1;

        DrawCircle();
    }

    public void SetPlayer(Player target)
    {
        player = target;
        playerBody = player.GetComponent<BoxCollider2D>();

        Color waveColor = KillDirection ? killDownColor : killUpColor;
        line.startColor = line.endColor = waveColor;

        // 下向き重力で死亡する波なら、上向き重力が安全
        bool safeIsUp = KillDirection;
        Color arrowColor = safeIsUp ? upArrowColor : downArrowColor;

        // 元画像は「→」。PrefabでZを90度回して「↑」にしている
        if (leftArrow != null)
        {
            leftArrow.flipX = !safeIsUp;
            leftArrow.color = arrowColor;
        }

        if (rightArrow != null)
        {
            rightArrow.flipX = !safeIsUp;
            rightArrow.color = arrowColor;
        }

        if (playerBody == null)
        {
            Debug.LogWarning("Player本体にBoxCollider2Dが見つかりません。", player);
            return;
        }

        GetBodyDistances(out previousNear, out previousFar);
    }

    void Update()
    {
        float oldRadius = radius;
        radius = Mathf.Min(radius + speed * Time.deltaTime, maxRadius);

        DrawCircle();

        if (playerBody != null && !hasHit)
        {
            GetBodyDistances(out float near, out float far);

            float halfWidth = width * 0.5f;

            // 前回から今回までの間に、輪のフチが体に触れたか
            bool reachedBody =
                Mathf.Min(previousNear - oldRadius, near - radius) <= halfWidth;

            bool notPastBody =
                Mathf.Max(previousFar - oldRadius, far - radius) >= -halfWidth;

            if (reachedBody && notPastBody)
            {
                // 安全に通過した場合も、同じ波ではもう判定しない
                hasHit = true;

                if ((KillDirection && player.gravityDirection.y < 0f) ||
                    (!KillDirection && player.gravityDirection.y > 0f))
                {
                    player.Deth();
                }
            }

            previousNear = near;
            previousFar = far;
        }

        if (radius >= maxRadius)
            Destroy(gameObject);
    }

    private void GetBodyDistances(out float near, out float far)
    {
        Vector2 center = transform.position;

        // 波の中心から、体の一番近い場所までの距離
        near = Vector2.Distance(center, playerBody.ClosestPoint(center));

        // 波の中心から、体の一番遠い角までの距離
        Vector2 half = playerBody.size * 0.5f;
        far = 0f;

        for (int x = -1; x <= 1; x += 2)
        {
            for (int y = -1; y <= 1; y += 2)
            {
                Vector2 localCorner = playerBody.offset
                    + new Vector2(half.x * x, half.y * y);

                Vector2 corner = playerBody.transform.TransformPoint(localCorner);
                far = Mathf.Max(far, Vector2.Distance(center, corner));
            }
        }
    }

    private void DrawCircle()
    {
        for (int i = 0; i < pointCount; i++)
        {
            float angle = 2f * Mathf.PI * i / pointCount;

            Vector3 point = new Vector3(
                Mathf.Cos(angle) * radius,
                Mathf.Sin(angle) * radius,
                0f
            );

            line.SetPosition(i, point);
            coreLine.SetPosition(i, point);
        }

        // 矢印は輪の左端・右端に付いて広がる
        if (leftArrow != null)
            leftArrow.transform.localPosition = new Vector3(-radius, 0f, 0f);

        if (rightArrow != null)
            rightArrow.transform.localPosition = new Vector3(radius, 0f, 0f);
    }
}