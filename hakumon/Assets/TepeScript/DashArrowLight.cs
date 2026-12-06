using UnityEngine;

public class DashArrowLight : MonoBehaviour
{
    public SpriteRenderer leftGlow;
    public SpriteRenderer rightGlow;

    [Header("片方だけ光る秒数")]
    [Min(0.01f)] public float lightTime = 0.12f;

    [Header("両方が一緒に光る秒数")]
    [Min(0f)] public float bothTime = 0.10f;

    [Header("両方消えて休む秒数")]
    [Min(0f)] public float pauseTime = 0.12f;

    private float timer;

    void OnEnable()
    {
        timer = 0f;
        ShowLights(true, false);
    }

    void Update()
    {
        float bothEnd = lightTime + bothTime;
        float rightEnd = bothEnd + lightTime;
        float cycle = rightEnd + pauseTime;

        timer = Mathf.Repeat(timer + Time.deltaTime, cycle);

        // 左は最初から、両方点灯の終わりまで光る
        bool leftOn = timer < bothEnd;

        // 右は左より少し遅れて点き、左が消えた後も光る
        bool rightOn = timer >= lightTime && timer < rightEnd;

        ShowLights(leftOn, rightOn);
    }

    void OnDisable()
    {
        ShowLights(false, false);
    }

    private void ShowLights(bool leftOn, bool rightOn)
    {
        if (leftGlow != null) leftGlow.enabled = leftOn;
        if (rightGlow != null) rightGlow.enabled = rightOn;
    }
}