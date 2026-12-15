using UnityEngine;
using System.Collections.Generic;

public class GateChangeSwitch : MonoBehaviour
{
    [System.Serializable]
    public class GatePair
    {
        public Gate gateA;
        public Gate gateB;
    }

    [Header("スイッチを押した後の接続先")]
    public GatePair[] afterPairs;

    [Header("後半のレーザーの色")]
    public Color afterColor = Color.magenta;
    public Color afterCoreColor = Color.white;

    [Header("スイッチの見た目")]
    public SpriteRenderer switchRenderer;

    public Sprite offSprite;
    public Sprite onSprite;

    [Header("効果音")]
    public AudioClip switchSound;

    [Header("後半の接続をプレビュー")]
    public bool showAfter = true;

    private AudioSource audioSource;

    private bool activated = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        if (switchRenderer != null)
        {
            switchRenderer.sprite = offSprite;
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (activated) return;

        bool isPlayer =
            other.GetComponentInParent<Player>() != null;

        bool isBox =
            other.GetComponentInParent<PushBox>() != null;

        if (!isPlayer && !isBox) return;

        if (!CheckPairs()) return;

        activated = true;

        ChangePairs();

        // スイッチの画像変更
        if (switchRenderer != null)
        {
            switchRenderer.sprite = onSprite;
        }

        // 効果音
        if (audioSource != null && switchSound != null)
        {
            audioSource.PlayOneShot(switchSound);
        }
    }

    // 接続設定の確認
    private bool CheckPairs()
    {
        if (afterPairs == null || afterPairs.Length == 0)
        {
            return false;
        }

        for (int i = 0; i < afterPairs.Length; i++)
        {
            GatePair pair = afterPairs[i];

            // 未設定の確認
            if (pair == null ||
                pair.gateA == null ||
                pair.gateB == null)
            {
                Debug.LogError(
                    $"Element {i}に未設定のGateがあります",
                    this
                );

                return false;
            }

            // 自分自身への接続だけ禁止
            if (pair.gateA == pair.gateB)
            {
                Debug.LogError(
                    $"Element {i}で同じGate同士を接続しています",
                    this
                );

                return false;
            }
        }

        return true;
    }

    // 接続の切り替え
    private void ChangePairs()
    {
        HashSet<Gate> gates = new HashSet<Gate>();

        // 使用するゲートを集める
        foreach (GatePair pair in afterPairs)
        {
            gates.Add(pair.gateA);
            gates.Add(pair.gateB);
        }

        // 前半の接続を解除
        foreach (Gate gate in gates)
        {
            gate.DisconnectGate();
        }

        // 同じペアの二重描画を防ぐ
        HashSet<(Gate, Gate)> connected =
            new HashSet<(Gate, Gate)>();

        // 後半の接続を作成
        foreach (GatePair pair in afterPairs)
        {
            Gate a = pair.gateA;
            Gate b = pair.gateB;

            if (connected.Contains((a, b)) ||
                connected.Contains((b, a)))
            {
                continue;
            }

            connected.Add((a, b));

            // 1本のレーザーにつき片側から描画・判定
            a.AddConnection(
                b,
                afterColor,
                afterCoreColor
            );
        }
    }

    // Sceneビューで後半の接続を確認
    private void OnDrawGizmosSelected()
    {
        if (!showAfter || afterPairs == null) return;

        foreach (GatePair pair in afterPairs)
        {
            if (pair == null) continue;

            if (pair.gateA == null ||
                pair.gateB == null) continue;

            Vector3 start = pair.gateA.transform.position;
            Vector3 end = pair.gateB.transform.position;

            Gizmos.color = afterColor;

            Gizmos.DrawWireSphere(start, 0.15f);
            Gizmos.DrawWireSphere(end, 0.15f);

#if UNITY_EDITOR

            UnityEditor.Handles.color = afterColor;

            UnityEditor.Handles.DrawAAPolyLine(
                6f,
                start,
                end
            );

            UnityEditor.Handles.color = afterCoreColor;

            UnityEditor.Handles.DrawAAPolyLine(
                2f,
                start,
                end
            );

#endif
        }
    }
}