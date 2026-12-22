using System.Collections.Generic;
using UnityEngine;

public class GateSwitch : MonoBehaviour
{
    public enum SwitchMode
    {
        押している間だけ,
        一度押したら開いたまま
    }

    [Header("操作するゲート")]
    public Gate targetGate;

    [Header("追加で操作するゲート")]
    public Gate[] additionalGates = new Gate[0];

    [Header("スイッチの動作")]
    public SwitchMode mode = SwitchMode.押している間だけ;

    [Header("スイッチの見た目")]
    public SpriteRenderer switchRenderer;
    public Sprite offSprite;
    public Sprite onSprite;

    [Header("スイッチの効果音")]
    public AudioClip gateOff;

    private AudioSource audioSource;

    private readonly HashSet<Collider2D> contacts =
        new HashSet<Collider2D>();

    private bool latched = false;

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        SetSprite(false);

        // 全ゲートを初期状態にする
        SetAllGates(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActiveAndEnabled || latched) return;

        bool isPlayer =
            other.GetComponentInParent<Player>() != null;

        bool isBox =
            other.GetComponentInParent<PushBox>() != null;

        if (!isPlayer && !isBox) return;

        // 最初の1個が乗った瞬間だけ処理
        if (!contacts.Add(other)) return;

        if (contacts.Count != 1) return;

        if (mode == SwitchMode.一度押したら開いたまま)
        {
            latched = true;
        }

        // 全ゲートを操作する
        bool changed = SetAllGates(true);

        SetSprite(true);

        // ゲートの状態が変わった場合だけ音を鳴らす
        if (changed && audioSource != null && gateOff != null)
        {
            audioSource.PlayOneShot(gateOff);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!contacts.Remove(other)) return;

        if (latched) return;

        if (contacts.Count > 0) return;

        SetAllGates(false);

        SetSprite(false);
    }

    void OnDisable()
    {
        contacts.Clear();

        if (!latched)
        {
            SetAllGates(false);
            SetSprite(false);
        }
    }

    // 登録されているゲートをすべて操作する
    private bool SetAllGates(bool pressed)
    {
        bool changed = false;

        // 元からあるゲート
        if (targetGate != null)
        {
            bool before = targetGate.GateOnOff;

            targetGate.SetSwitchOpen(this, pressed);

            if (before != targetGate.GateOnOff)
            {
                changed = true;
            }
        }

        // 追加のゲート
        foreach (Gate gate in additionalGates)
        {
            if (gate == null) continue;

            bool before = gate.GateOnOff;

            gate.SetSwitchOpen(this, pressed);

            if (before != gate.GateOnOff)
            {
                changed = true;
            }
        }

        return changed;
    }

    // スイッチの画像を変更
    private void SetSprite(bool pressed)
    {
        if (switchRenderer == null) return;

        switchRenderer.sprite =
            pressed ? onSprite : offSprite;
    }
}