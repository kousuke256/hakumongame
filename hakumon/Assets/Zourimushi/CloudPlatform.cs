using UnityEngine;
using UnityEngine.AI;

public class CloudPlatform : MonoBehaviour
{
    public Player player;
    private Vector2 oldGDirection; 
    private PlatformEffector2D pe;
    void Start()
    {
        oldGDirection  = -transform.up;
        pe = GetComponent<PlatformEffector2D>();
    }

    // Update is called once per frame
    void Update()
    {        
        if(oldGDirection == player.gravityDirection)
        return;

        oldGDirection = player.gravityDirection;
        if((Vector2)transform.up == oldGDirection || (Vector2)transform.up == -oldGDirection)
        {
            pe.rotationalOffset = Vector2.SignedAngle(transform.up, -oldGDirection);
        }
    }
}
