using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class KillWave : MonoBehaviour
{
    [Header("波の動き")]
    [Min(0.1f)] public float speed = 8f;
    [Min(0.1f)] public float maxRadius = 16f;

    [Header("波の見た目")]
    [Min(8)] public int pointCount = 64;
    [Min(0.01f)] public float width = 0.12f;

    [Header("どっち向きの時に死亡するか（下＝true、上＝false）")]
    public bool KillDirection = true;

    public Color killUpColor = new Color(1f, 0.2f, 0.55f);
    public Color killDownColor = Color.cyan;
    public Color coreColor = Color.white;
    public LineRenderer coreLine;

    // 追加：波の左右に表示する矢印
    [Header("安全な重力の向きを示す矢印")]
    public SpriteRenderer leftArrow;
    public SpriteRenderer rightArrow;

    public Color upArrowColor = Color.cyan;
    public Color downArrowColor = new Color(1f, 0.2f, 0.55f);

    private Player player;
    private LineRenderer line;
    private BoxCollider2D playerBody;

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

        coreLine.sortingLayerID = line.sortingLayerID;
        coreLine.sortingOrder = line.sortingOrder + 1;

        DrawCircle();
    }

    public void SetPlayer(Player target)
    {
        player = target;
        playerBody = player.GetComponent<BoxCollider2D>();

        Color color = KillDirection ? killDownColor : killUpColor;
        line.startColor = line.endColor = color;

        // 追加：下向きで死亡する波なら「↑が安全」
        // 元画像は白い「↑」。下を示すときだけ上下反転する
        bool safeIsUp = KillDirection;
        Color arrowColor = safeIsUp ? upArrowColor : downArrowColor;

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
            Debug.LogWarning("Playerに体用のBoxCollider2Dが見つかりません", player);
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

            bool reachedBody =
                Mathf.Min(previousNear - oldRadius, near - radius) <= halfWidth;

            bool notPastBody =
                Mathf.Max(previousFar - oldRadius, far - radius) >= -halfWidth;

            if (reachedBody && notPastBody)
            {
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
        {
            Destroy(gameObject);
        }
    }

    private void GetBodyDistances(out float near, out float far)
    {
        Vector2 center = transform.position;

        // 波の中心から体の一番近い場所まで
        near = Vector2.Distance(center, playerBody.ClosestPoint(center));

        // 波の中心から体の一番遠い角まで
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

        // 追加：矢印を輪の左端と右端に合わせる
        if (leftArrow != null)
            leftArrow.transform.localPosition = new Vector3(-radius, 0f, 0f);

        if (rightArrow != null)
            rightArrow.transform.localPosition = new Vector3(radius, 0f, 0f);
    }
}