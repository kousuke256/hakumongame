using System.Collections.Generic;
using UnityEngine;

public class GateSwitch : MonoBehaviour
{
    public enum SwitchMode
    {
        押している間だけ,
        一度押したら開いたまま
    }

    [Header("開けたいゲート（AかBの片方だけ入れる）")]
    public Gate targetGate;

    [Header("スイッチの動作")]
    public SwitchMode mode = SwitchMode.押している間だけ;

    [Header("スイッチの見た目")]
    public SpriteRenderer switchRenderer;
    public Sprite offSprite;
    public Sprite onSprite;

    public AudioClip gateOff;
    private AudioSource audioSource;

    // このスイッチに乗っているプレイヤーや箱のCollider
    private readonly HashSet<Collider2D> contacts = new HashSet<Collider2D>();

    private bool latched = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        SetSprite(false);

        // 「自分はまだ押されていない」とゲートに伝える
        if (targetGate != null)
            targetGate.SetSwitchOpen(this, false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActiveAndEnabled || targetGate == null || latched) return;

        bool isPlayer = other.GetComponentInParent<Player>() != null;
        bool isBox = other.GetComponentInParent<PushBox>() != null;

        if (!isPlayer && !isBox) return;

        // このスイッチに最初の1個が乗った瞬間だけ処理する
        if (!contacts.Add(other) || contacts.Count != 1) return;

        bool wasPowered = targetGate.GateOnOff;

        if (mode == SwitchMode.一度押したら開いたまま)
            latched = true;

        // 別のスイッチがすでに開けていても、自分が押されたことは伝える
        targetGate.SetSwitchOpen(this, true);
        SetSprite(true);

        // 電気線が実際に消えたときだけ音を鳴らす
        if (wasPowered && audioSource != null && gateOff != null)
            audioSource.PlayOneShot(gateOff);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!contacts.Remove(other)) return;
        if (latched || contacts.Count > 0) return;

        ReleaseSwitch();
    }

    void OnDisable()
    {
        contacts.Clear();

        // 押している間だけのスイッチが無効化されたら、押下を解除
        if (!latched)
            ReleaseSwitch();
    }

    private void ReleaseSwitch()
    {
        if (targetGate != null)
            targetGate.SetSwitchOpen(this, false);

        SetSprite(false);
    }

    private void SetSprite(bool pressed)
    {
        if (switchRenderer != null)
            switchRenderer.sprite = pressed ? onSprite : offSprite;
    }
}