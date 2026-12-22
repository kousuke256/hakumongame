using UnityEngine;

// 必要なコンポーネントを自動的に追加する
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SurfaceEffector2D))]
[RequireComponent(typeof(SpriteRenderer))]
public class BeltConveyor : MonoBehaviour
{
    [Header("ベルトコンベアの設定")]

    // ベルトコンベアの移動速度
    [Min(0f)]
    public float beltSpeed = 3f;

    // true:右向き
    // false:左向き
    public bool clockwise = false;

    // 接触した物体を移動させるコンポーネント
    private SurfaceEffector2D effector;

    // スプライト描画用
    private SpriteRenderer sr;

    void Awake()
    {
        // コンポーネント取得
        effector = GetComponent<SurfaceEffector2D>();
        sr = GetComponent<SpriteRenderer>();

        BoxCollider2D col = GetComponent<BoxCollider2D>();

        // Collider設定
        col.isTrigger = false;
        col.usedByEffector = true;

        // Surface Effector設定
        effector.speedVariation = 0f;
        effector.forceScale = 1f;
        effector.useContactForce = false;
        effector.useFriction = false;
        effector.useBounce = false;

        UpdateBelt();
    }

    void FixedUpdate()
    {
        UpdateBelt();
    }

    private void UpdateBelt()
    {
        // ベルト速度設定
        effector.speed = clockwise ? beltSpeed : -beltSpeed;

        // 画像を左右反転
        sr.flipX = clockwise;
    }
}