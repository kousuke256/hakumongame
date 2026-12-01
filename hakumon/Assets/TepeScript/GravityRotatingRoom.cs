using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]

public class GravityRotatingRoom : MonoBehaviour

{

    public Player player;

    public SpriteRenderer arrowLight;

    [Range(1f, 8f)] public float arrowBrightness = 2f;

    [Header("90度回るのにかかる秒数")]

    [Min(0.05f)] public float turnTime = 0.5f;

    [Header("右回転true,左回転false")]

    public bool RorL = true;

    private Rigidbody2D rb;

    private float currentAngle;

    private float targetAngle;


    void Awake()

    {

        rb = GetComponent<Rigidbody2D>();

        currentAngle = rb.rotation;

        targetAngle = currentAngle;

        if (arrowLight != null)
        {
            arrowLight.material.SetColor(
                "_BaseColor",
                new Color(arrowBrightness, arrowBrightness, arrowBrightness, 1f)
            );
        }

    }

    void OnEnable()

    {

        if (player != null)

            player.OnGravityFlipped += OnFlip;

    }

    void OnDisable()

    {



        if (player != null)

            player.OnGravityFlipped -= OnFlip;

    }

    void OnFlip()

    {
        if (RorL)
        {
            targetAngle -= 90f;
        }
        else
        {
            targetAngle += 90f;
        }

    }

    void FixedUpdate()

    {

        if (arrowLight != null)
            arrowLight.enabled = currentAngle != targetAngle;

        if (currentAngle == targetAngle) return;

        float speed = 90f / turnTime;

        currentAngle = Mathf.MoveTowards(

            currentAngle, targetAngle, speed * Time.fixedDeltaTime

        );

        rb.MoveRotation(currentAngle);

    }

}
