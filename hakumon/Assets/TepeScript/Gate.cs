using System.Collections.Generic;
using UnityEngine;

public class Gate : MonoBehaviour
{
    [Header("つながるゲート")]
    public Gate destination;

    [Header("線の太さ")]
    public float width = 0.15f;

    [Header("プレイヤー")]
    public Player player;

    [Header("電気線の色")]
    public Color coreColor = Color.white;
    public Color lineColor = Color.cyan;

    [Header("通電状態")]
    public bool GateOnOff;

    [Header("スイッチを押したら通電する")]
    public bool reverseSwitch = false;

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

    // 押されているスイッチを記録
    private readonly HashSet<GateSwitch> openSwitches =
        new HashSet<GateSwitch>();

    void Start()
    {
        line = GetComponent<LineRenderer>();
        audioSource = GetComponent<AudioSource>();

        line.useWorldSpace = true;
        coreLine.useWorldSpace = true;

        coreLine.sortingLayerID = line.sortingLayerID;
        coreLine.sortingOrder = line.sortingOrder + 1;
    }

    public void SetSwitchOpen(GateSwitch source, bool open)
    {
        // AとBのどちらかにチェックがあれば反転式
        bool reverse = reverseSwitch ||
            (destination != null && destination.reverseSwitch);

        ApplySwitchState(source, open, reverse);

        // 相方にも反映
        if (destination != null && destination != this)
        {
            destination.ApplySwitchState(source, open, reverse);
        }
    }

    private void ApplySwitchState(
        GateSwitch source,
        bool open,
        bool reverse)
    {
        switchControlled = true;

        if (open)
        {
            openSwitches.Add(source);
        }
        else
        {
            openSwitches.Remove(source);
        }

        // スイッチを押したら通電
        if (reverse)
        {
            GateOnOff = openSwitches.Count > 0;
        }
        // スイッチを押したら消灯
        else
        {
            GateOnOff = openSwitches.Count == 0;
        }
    }

    void Update()
    {
        if (destination == null) return;

        Vector3 start = transform.position;
        Vector3 end = destination.transform.position;

        Vector3 center = (start + end) / 2f;

        float length = Vector3.Distance(start, end);

        Vector3 direction = end - start;

        float angle =
            Mathf.Atan2(direction.y, direction.x)
            * Mathf.Rad2Deg;

        Vector2 size = new Vector2(length, width);

        Collider2D[] hits =
            Physics2D.OverlapBoxAll(center, size, angle);

        bool touching = false;

        for (int i = 0; i < hits.Length; i++)
        {
            Collider2D hit = hits[i];

            if (player != null &&
                hit.GetComponentInParent<Player>() == player)
            {
                touching = true;
                break;
            }
        }

        // 通常ゲートは通過後に通電
        if (!switchControlled && wasTouching && !touching)
        {
            GateOnOff = true;

            if (audioSource != null && gateSound != null)
            {
                audioSource.PlayOneShot(gateSound);
            }
        }

        wasTouching = touching;

        // 通電中に接触したら死亡
        if (GateOnOff && touching)
        {
            player.Deth();
        }

        // 電気線の見た目
        int count = Mathf.Max(2, pointCount);

        if (offsets == null || offsets.Length != count)
        {
            offsets = new float[count];
        }

        line.positionCount = count;
        coreLine.positionCount = count;

        Vector3 side = new Vector3(
            -direction.y,
            direction.x,
            0f
        ).normalized;

        if (Time.time >= nextChangeTime)
        {
            int step = Mathf.FloorToInt(
                Time.time / Mathf.Max(0.01f, changeInterval)
            );

            for (int i = 1; i < count - 1; i++)
            {
                if ((i + step) % 2 == 0)
                {
                    offsets[i] = shakeWidth;
                }
                else
                {
                    offsets[i] = -shakeWidth;
                }
            }

            nextChangeTime = Time.time + changeInterval;
        }

        for (int i = 0; i < count; i++)
        {
            float t = (float)i / (count - 1);

            Vector3 point = start + direction * t;

            if (GateOnOff && i > 0 && i < count - 1)
            {
                point += side * offsets[i];
            }

            line.SetPosition(i, point);
            coreLine.SetPosition(i, point);
        }

        line.startWidth = width;
        line.endWidth = width;

        coreLine.startWidth = width / 3f;
        coreLine.endWidth = width / 3f;

        line.enabled = !switchControlled || GateOnOff;
        coreLine.enabled = GateOnOff;

        if (GateOnOff)
        {
            line.startColor = lineColor;
            line.endColor = lineColor;

            coreLine.startColor = coreColor;
            coreLine.endColor = coreColor;
        }
        else
        {
            line.startColor = Color.gray;
            line.endColor = Color.gray;
        }
    }

    // 接続先を変更する
    public void ChangeDestination(Gate newDestination)
    {
        destination = newDestination;

        // 常に通電するゲートとして扱う
        switchControlled = true;
        GateOnOff = true;

        // 変更前の接触情報をリセット
        wasTouching = false;
    }

    public void DisconnectGate()
    {
        // 相方の接続も解除
        if (destination != null &&
            destination.destination == this)
        {
            destination.destination = null;

            if (destination.line != null)
                destination.line.enabled = false;

            if (destination.coreLine != null)
                destination.coreLine.enabled = false;
        }

        // 自分の接続を解除
        destination = null;

        if (line != null)
            line.enabled = false;

        if (coreLine != null)
            coreLine.enabled = false;

        wasTouching = false;
    }

    // 複数の接続先に対応する
    public void AddConnection(
        Gate target,
        Color newLineColor,
        Color newCoreColor)
    {
        // まだ接続先がない場合
        if (destination == null)
        {
            ChangeDestination(target);

            lineColor = newLineColor;
            coreColor = newCoreColor;

            return;
        }

        // すでに接続先がある場合はレーザーを追加
        GameObject obj = new GameObject("ExtraLaser");

        obj.transform.SetParent(transform, false);

        obj.transform.localPosition = Vector3.zero;

        // 外側のレーザー
        LineRenderer extraLine =
            obj.AddComponent<LineRenderer>();

        CopyLineSettings(line, extraLine);

        // 中心のレーザー
        GameObject coreObj = new GameObject("CoreLine");

        coreObj.transform.SetParent(obj.transform, false);

        LineRenderer extraCore =
            coreObj.AddComponent<LineRenderer>();

        CopyLineSettings(coreLine, extraCore);

        // Gateの機能を追加
        Gate extraGate = obj.AddComponent<Gate>();

        extraGate.player = player;
        extraGate.coreLine = extraCore;

        extraGate.width = width;
        extraGate.pointCount = pointCount;
        extraGate.shakeWidth = shakeWidth;
        extraGate.changeInterval = changeInterval;

        extraGate.lineColor = newLineColor;
        extraGate.coreColor = newCoreColor;

        extraGate.ChangeDestination(target);
    }


    // レーザーの描画設定をコピー
    private void CopyLineSettings(
        LineRenderer original,
        LineRenderer copy)
    {
        copy.sharedMaterial = original.sharedMaterial;

        copy.sortingLayerID = original.sortingLayerID;
        copy.sortingOrder = original.sortingOrder;

        copy.useWorldSpace = true;

        copy.numCapVertices = original.numCapVertices;
        copy.numCornerVertices = original.numCornerVertices;

        copy.textureMode = original.textureMode;
        copy.alignment = original.alignment;
        copy.widthCurve = original.widthCurve;
        copy.colorGradient = original.colorGradient;
    }

    private void OnDrawGizmos()
    {
        // 相方が設定されていない場合
        if (destination == null)
        {
            Gizmos.color = Color.magenta;
            Gizmos.DrawWireSphere(transform.position, 0.3f);
            return;
        }

        // ゲートの種類によって色を変更
        if (reverseSwitch || destination.reverseSwitch)
        {
            Gizmos.color = Color.cyan;
        }
        else
        {
            Gizmos.color = Color.red;
        }

        Vector3 start = transform.position;
        Vector3 end = destination.transform.position;

        // ゲート同士を線でつなぐ
        Gizmos.DrawLine(start, end);

        // 接続部分を表示
        Gizmos.DrawWireSphere(start, 0.1f);
        Gizmos.DrawWireSphere(end, 0.1f);
    }

    // 選択したゲートを強調表示
    private void OnDrawGizmosSelected()
    {
        if (destination == null) return;

        Gizmos.color = Color.yellow;

        Vector3 start = transform.position;
        Vector3 end = destination.transform.position;

        Gizmos.DrawLine(start, end);

        Gizmos.DrawWireSphere(start, 0.25f);
        Gizmos.DrawWireSphere(end, 0.25f);

#if UNITY_EDITOR
        UnityEditor.Handles.color = Color.yellow;

        UnityEditor.Handles.DrawAAPolyLine(
            5f,
            start,
            end
        );

        // 相方の名前を表示
        UnityEditor.Handles.Label(
            end + Vector3.up * 0.4f,
            destination.name
        );
#endif
    }
}