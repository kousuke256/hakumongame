using UnityEngine;

public class GravityBlock : MonoBehaviour
{
    public Player playerScript;
    public Transform player;
    public Transform rail;
    public float visibleMinX = 0f;
    public float visibleMaxX = 100f;
    public float moveSpeed = 3f;
    private float railHeight;
    private float kotei;
    private float min = -5f;
    private float max = 5f;
    public bool canMove = false;
    private bool tate;
    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        railHeight = rail.localScale.y/2;
        tate = transform.up.x == 0;
        if (tate)
        {
            kotei = rail.position.x;
            max = rail.position.y + railHeight;
            min = rail.position.y - railHeight;
        }
        else
        {
            kotei = rail.position.y;
            max = rail.position.x + railHeight;
            min = rail.position.x - railHeight;
        }
    }

    void FixedUpdate()
    {
        if(!canMove)
        return;

        Vector2 gravityDirection = playerScript.gravityDirection;

        if (tate)
        {
            //  特定の重力にだけ反応する
            if(gravityDirection.y == 0)
            return;
            
            // 重力方向に応じてY座標を動かす
            float newY = rb.position.y + gravityDirection.y * moveSpeed * Time.fixedDeltaTime;

            // 移動範囲を制限する
            newY = Mathf.Clamp(newY, min, max);

            // X座標を固定し、Y座標だけ変更する
            rb.MovePosition(new Vector2(kotei, newY));
        }
        else
        {
            //  特定の重力にだけ反応する
            if(gravityDirection.x == 0)
            return;
            
            // 重力方向に応じてY座標を動かす
            float newX = rb.position.x + gravityDirection.x * moveSpeed * Time.fixedDeltaTime;

            // 移動範囲を制限する
            newX = Mathf.Clamp(newX, min, max);

            // X座標を固定し、Y座標だけ変更する
            rb.MovePosition(new Vector2(newX, kotei));
        }
        
    }

    private void OnBecameVisible()
    {
        Vector2 gravityDirection = playerScript.gravityDirection;
        if (tate)
        {
            if (gravityDirection.y == 1)
            {
                rb.position = new Vector2(kotei, max);
            }
            else if(gravityDirection.y == -1)
            {
                rb.position = new Vector2(kotei, min);
            }
        }
        else
        {
            if (gravityDirection.x == 1)
            {
                rb.position = new Vector2(max, kotei);
            }
            else if(gravityDirection.x == -1)
            {
                rb.position = new Vector2(min, kotei);
            }
        }
        canMove = true;
    }

    private void OnBecameInvisible()
    {
        canMove = false;
    }
}