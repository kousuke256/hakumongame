
using UnityEngine;

// 必要なコンポーネントを自動的に追加する
[RequireComponent(typeof(BoxCollider2D))]
[RequireComponent(typeof(SurfaceEffector2D))]
public class BeltConveyor : MonoBehaviour
{
    [Header("ベルトコンベアの設定")]

    // ベルトコンベアの移動速度
    // Inspectorから変更可能（0以上）
    [Min(0f)]
    public float beltSpeed = 3f;

    // ベルトコンベアの回転方向
    // true  : 時計回り（上面は右、下面は左）
    // false : 反時計回り（上面は左、下面は右）
    public bool clockwise = false;

    // 接触した物体を移動させるコンポーネント
    private SurfaceEffector2D effector;

    // オブジェクトの初期化時に一度だけ実行
    void Awake()
    {
        // Surface Effector 2Dを取得
        effector = GetComponent<SurfaceEffector2D>();

        // Box Collider 2Dを取得
        BoxCollider2D col = GetComponent<BoxCollider2D>();

        // すり抜けないように当たり判定を有効にする
        col.isTrigger = false;

        // ColliderにEffectorの効果を適用する
        col.usedByEffector = true;

        // ベルトの速度にランダムな変化を加えない
        effector.speedVariation = 0f;

        // 物体を移動させる力の倍率を最大にする
        effector.forceScale = 1f;

        // 接触点に力を加える方式を使用しない
        effector.useContactForce = false;

        // 摩擦による影響を使用しない
        effector.useFriction = false;

        // 接触時の跳ね返りを使用しない
        effector.useBounce = false;

        // 初期状態の速度と回転方向を設定
        UpdateBelt();
    }

    // 物理演算の更新ごとに実行
    void FixedUpdate()
    {
        // ベルトの速度と回転方向を更新する
        // ゲーム実行中にInspectorで変更した値も反映する
        UpdateBelt();
    }

    // ベルトの速度と回転方向を設定する処理
    private void UpdateBelt()
    {
        // 時計回りの場合は正の速度
        // 反時計回りの場合は負の速度
        // 重力反転によってベルト自体の回転方向は変えない
        effector.speed = clockwise ? beltSpeed : -beltSpeed;
    }
}
