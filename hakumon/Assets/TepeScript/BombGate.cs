using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class BombGate : MonoBehaviour
{
    [Header("プレイヤー")]
    public Player player;

    [Header("このゲートで起動するボム（複数OK）GateAのみでOK")]
    public Bomb[] bombs;

    [Header("ゲートの相方")]
    public BombGate destination;

    [Header("ゲートの見た目")]
    [Min(0.01f)] public float width = 0.35f;       // 四角全体の太さ
    [Min(0.001f)] public float borderWidth = 0.035f; // ふちの太さ
    public LineRenderer borderLine;

    [Header("ゲートの色")]
    public Color beforeColor = new Color(0.65f, 1f, 0.15f); // 黄緑
    public Color afterColor = new Color(1f, 0.25f, 0.2f);   // 赤

    [Header("中の濃さ（0で透明、1で不透明）")]
    [Range(0f, 1f)] public float fillAlpha = 0.18f;

    private LineRenderer line;
    private bool activated;

    void Awake()
    {
        // 親のLineRenderer：四角の中を塗る
        line = GetComponent<LineRenderer>();
        line.useWorldSpace = true;
        line.loop = false;
        line.positionCount = 2;
        line.numCapVertices = 0;

        // 子のLineRenderer：四角のふちを描く
        if (borderLine != null)
        {
            borderLine.useWorldSpace = true;
            borderLine.loop = true;
            borderLine.positionCount = 4;
            borderLine.sortingLayerID = line.sortingLayerID;
            borderLine.sortingOrder = line.sortingOrder + 1;
        }

        SetGateColor(beforeColor);
    }

    void Update()
    {
        if (destination == null)
        {
            line.enabled = false;
            if (borderLine != null) borderLine.enabled = false;
            return;
        }

        Vector3 start = transform.position;
        Vector3 end = destination.transform.position;
        Vector2 direction = end - start;

        DrawGate(start, end, direction);

        // 起動後もゲートは表示し続ける。接触判定だけ終了する
        if (activated || player == null) return;

        Vector2 center = (start + end) * 0.5f;
        Vector2 size = new Vector2(direction.magnitude, width);
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, angle);

        foreach (Collider2D hit in hits)
        {
            if (hit.GetComponentInParent<Player>() != player) continue;

            activated = true;
            SetGateColor(afterColor);

            // 登録したボムを、同じフレームで全部起動する
            foreach (Bomb bomb in bombs)
            {
                if (bomb != null)
                    bomb.countStarting();
            }

            break;
        }
    }

    void DrawGate(Vector3 start, Vector3 end, Vector2 direction)
    {
        // 太い半透明の線で中を塗る
        line.enabled = true;
        line.startWidth = line.endWidth = width;
        line.SetPosition(0, start);
        line.SetPosition(1, end);

        if (borderLine == null) return;

        // ゲートに対して直角の方向。斜めに置いてもふちが揃う
        Vector3 along = new Vector3(direction.x, direction.y, 0f).normalized;
        Vector3 side = new Vector3(-along.y, along.x, 0f);

        float thickness = Mathf.Min(borderWidth, width, direction.magnitude);
        Vector3 offset = side * ((width - thickness) * 0.5f);
        Vector3 inset = along * (thickness * 0.5f);

        borderLine.enabled = true;
        borderLine.startWidth = borderLine.endWidth = thickness;
        borderLine.SetPosition(0, start + inset + offset);
        borderLine.SetPosition(1, end - inset + offset);
        borderLine.SetPosition(2, end - inset - offset);
        borderLine.SetPosition(3, start + inset - offset);
    }

    void SetGateColor(Color color)
    {
        // 中は同じ色を薄く、ふちはくっきり表示する
        Color fill = new Color(color.r, color.g, color.b, fillAlpha);
        line.startColor = line.endColor = fill;

        if (borderLine != null)
        {
            Color border = new Color(color.r, color.g, color.b, 1f);
            borderLine.startColor = borderLine.endColor = border;
        }
    }
}