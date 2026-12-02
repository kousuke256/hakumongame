using UnityEngine;

public class Killenemy : MonoBehaviour
{
    [Header("プレイヤー")]
    public Player player;

    [Header("発射する波のPrefab")]
    public KillWave wavePrefab;

    [Header("最初の波：ON＝下向き重力で死亡、OFF＝上向き重力で死亡")]
    [SerializeField, InspectorName("Kill Direction")]
    private bool firstKillsDown = false;

    [Header("最初の波を出すまでの秒数")]
    [Min(0f)] public float startDelay = 1f;

    [Header("何秒ごとに波を出すか")]
    [Min(0.1f)] public float interval = 3f;

    [Header("波が1秒で広がる距離")]
    [Min(0.1f)] public float waveSpeed = 8f;

    [Header("波が届く最大半径")]
    [Min(0.1f)] public float waveMaxRadius = 16f;

    private float timer;
    private bool isFirstWave = true;
    private bool nextKillsDown;

    void Awake()
    {
        // この敵のInspector設定を、最初の1発に使う
        nextKillsDown = firstKillsDown;
    }

    void Update()
    {
        if (player == null || wavePrefab == null) return;

        timer += Time.deltaTime;

        float waitTime = isFirstWave ? startDelay : interval;

        if (timer >= waitTime)
        {
            KillWave wave = Instantiate(
                wavePrefab,
                transform.position,
                Quaternion.identity
            );

            wave.speed = waveSpeed;
            wave.maxRadius = waveMaxRadius;

            // 向きを決めてから、波の色と矢印を設定する
            wave.KillDirection = nextKillsDown;
            wave.SetPlayer(player);

            // 次の波だけ逆にする
            nextKillsDown = !nextKillsDown;
            timer = 0f;
            isFirstWave = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        // 敵本体を上から踏んだときはセーフ
        foreach (ContactPoint2D contact in collision.contacts)
        {
            if (contact.normal.y < -0.5f) return;
        }

        if (player != null)
            player.Deth();
    }
}