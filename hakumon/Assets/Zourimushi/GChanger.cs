using Unity.VisualScripting;
using UnityEngine;

public class GChanger : MonoBehaviour
{
    [SerializeField] private Vector2 changeGDirection;

    
    void OnTriggerEnter2D(Collider2D collision)
    {
        if(!collision.gameObject.CompareTag("Player"))
        return;

        Player playerScript = collision.GetComponent<Player>();
        Rigidbody2D rb = collision.gameObject.GetComponent<Rigidbody2D>();
        rb.linearVelocity *= 0.8f;
        if(Vector2.Dot(new Vector2(changeGDirection.y, -changeGDirection.x), rb.linearVelocity) >= 0)
        {
            playerScript.GetComponent<SpriteRenderer>().flipX = false;
        }
        else
        {
            playerScript.GetComponent<SpriteRenderer>().flipX = true;
        }
        playerScript.gravitychange(changeGDirection.normalized);
        Destroy(gameObject);
    }
}
