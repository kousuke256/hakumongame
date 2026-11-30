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

        

        if(oldGDirection == -player.gravityDirection)
        {
            oldGDirection = player.gravityDirection;
            pe.rotationalOffset = Vector2.SignedAngle(Vector2.up, -oldGDirection);
        }
    }
}
