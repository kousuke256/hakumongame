using System.Collections.Generic;
using UnityEngine;

public class Gate : MonoBehaviour
{
    [Header("つながるゲート（AならB、BならAを入れる）")]
    public Gate destination;

    [Header("線の太さ")]
    public float width = 0.15f;

    [Header("プレイヤー")]
    public Player player;

    [Header("電気線の色")]
    public Color coreColor = Color.white;
    public Color lineColor = Color.cyan;

    // true：通電中。false：通れる
    public bool GateOnOff;

    private LineRenderer line;
    public LineRenderer coreLine;

    private bool wasTouching = false;

    public AudioClip gateSound;
    private AudioSource audioSource;

    public int pointCount = 12;
    public float shakeWidth = 0.04f;
    public float changeInterval = 0.06f;

    private float nextChangeTime = 0f;
    private float[] offsets;

    private bool switchControlled = false;

    // このゲートを開けているスイッチを記録する
    private readonly HashSet<GateSwitch> openSwitches = new HashSet<GateSwitch>();

    void Start()
    {
        line = GetComponent<LineRenderer>();
        audioSource = GetComponent<AudioSource>();

        line.useWorldSpace = true;
        coreLine.useWorldSpace = true;
        coreLine.sortingLayerID = line.sortingLayerID;
        coreLine.sortingOrder = line.sortingOrder + 1;
    }

    // 「どのスイッチが」「押されたか、離されたか」を受け取る
    public void SetSwitchOpen(GateSwitch source, bool open)
    {
        ApplySwitchState(source, open);

        // A側を指定したスイッチも、B側を指定したスイッチも、
        // 両端のゲートに同じ情報を伝える
        if (destination != null && destination != this)
        {
            destination.ApplySwitchState(source, open);
        }
    }

    private void ApplySwitchState(GateSwitch source, bool open)
    {
        switchControlled = true;

        if (open)
            openSwitches.Add(source);
        else
            openSwitches.Remove(source);

        // 開けているスイッチが0個のときだけ通電する
        GateOnOff = openSwitches.Count == 0;
    }

    void Update()
    {
        if (destination == null) return;

        Vector3 start = transform.position;
        Vector3 end = destination.transform.position;
        Vector3 center = (start + end) / 2f;
        Vector3 direction = end - start;

        float length = Vector3.Distance(start, end);
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        // 電気線に沿った細長い四角で接触判定
        Vector2 size = new Vector2(length, width);
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, size, angle);

        bool touching = false;

        foreach (Collider2D hit in hits)
        {
            if (player != null && hit.GetComponentInParent<Player>() == player)
            {
                touching = true;
                break;
            }
        }

        // 通常ゲートは、今までどおり通り抜けた後に通電
        if (!switchControlled && wasTouching && !touching)
        {
            GateOnOff = true;

            if (audioSource != null && gateSound != null)
                audioSource.PlayOneShot(gateSound);
        }

        wasTouching = touching;

        if (GateOnOff && touching)
            player.Deth();

        // 電気線の見た目
        int count = Mathf.Max(2, pointCount);

        if (offsets == null || offsets.Length != count)
            offsets = new float[count];

        line.positionCount = count;
        coreLine.positionCount = count;

        Vector3 side = new Vector3(-direction.y, direction.x, 0f).normalized;

        if (Time.time >= nextChangeTime)
        {
            int step = Mathf.FloorToInt(
                Time.time / Mathf.Max(0.01f, changeInterval)
            );

            for (int i = 1; i < count - 1; i++)
                offsets[i] = (i + step) % 2 == 0 ? shakeWidth : -shakeWidth;

            nextChangeTime = Time.time + changeInterval;
        }

        for (int i = 0; i < count; i++)
        {
            float t = (float)i / (count - 1);
            Vector3 point = start + direction * t;

            if (GateOnOff && i > 0 && i < count - 1)
                point += side * offsets[i];

            line.SetPosition(i, point);
            coreLine.SetPosition(i, point);
        }

        line.startWidth = line.endWidth = width;
        coreLine.startWidth = coreLine.endWidth = width / 3f;

        line.enabled = !switchControlled || GateOnOff;
        coreLine.enabled = GateOnOff;

        line.startColor = line.endColor = GateOnOff ? lineColor : Color.gray;
        coreLine.startColor = coreLine.endColor = coreColor;
    }
}