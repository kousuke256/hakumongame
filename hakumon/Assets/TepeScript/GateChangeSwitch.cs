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

        if (switchRenderer != null)
        {
            switchRenderer.sprite = onSprite;
        }

        if (audioSource != null && switchSound != null)
        {
            audioSource.PlayOneShot(switchSound);
        }
    }

    // 後半の接続先を確認
    private bool CheckPairs()
    {
        if (afterPairs == null || afterPairs.Length == 0)
            return false;

        HashSet<Gate> gates = new HashSet<Gate>();

        for (int i = 0; i < afterPairs.Length; i++)
        {
            GatePair pair = afterPairs[i];

            if (pair == null ||
                pair.gateA == null ||
                pair.gateB == null)
            {
                Debug.LogError(
                    $"After PairsのElement {i}が未設定です",
                    this
                );

                return false;
            }

            if (!gates.Add(pair.gateA))
            {
                Debug.LogError(
                    $"{pair.gateA.name}が重複しています",
                    this
                );

                return false;
            }

            if (!gates.Add(pair.gateB))
            {
                Debug.LogError(
                    $"{pair.gateB.name}が重複しています",
                    this
                );

                return false;
            }
        }

        return true;
    }

    // ゲートの接続を変更
    private void ChangePairs()
    {
        // 古い接続を解除
        foreach (GatePair pair in afterPairs)
        {
            pair.gateA.DisconnectGate();
            pair.gateB.DisconnectGate();
        }

        // 新しい接続を設定
        foreach (GatePair pair in afterPairs)
        {
            pair.gateA.ChangeDestination(pair.gateB);
            pair.gateB.ChangeDestination(pair.gateA);

            // 外側の色
            pair.gateA.lineColor = afterColor;
            pair.gateB.lineColor = afterColor;

            // 中心の色
            pair.gateA.coreColor = afterCoreColor;
            pair.gateB.coreColor = afterCoreColor;
        }
    }

    // 後半の接続をSceneビューに表示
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
                6f, start, end
            );

            UnityEditor.Handles.color = afterCoreColor;

            UnityEditor.Handles.DrawAAPolyLine(
                2f, start, end
            );

#endif
        }
    }
}