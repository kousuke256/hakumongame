using UnityEngine;

public class Kepler : MonoBehaviour
{
    [Header("焦点1")]
    public Vector3 focus1 = new Vector3(-5, 0, 0);

    [Header("焦点2")]
    public Vector3 focus2 = new Vector3(5, 0, 0);

    [Header("公転周期(秒)")]
    public float orbitalPeriod = 20f;

    private float a;
    private float b;
    private float c;
    private float theta;

    private Vector3 center;
    private Vector3 xDir;
    private Vector3 zDir;

    void Start()
    {
        center = (focus1 + focus2) * 0.5f;

        Vector3 axis = focus2 - focus1;

        c = axis.magnitude * 0.5f;

        if (c < 0.0001f)
        {
            Debug.LogError("焦点が同じ位置です");
            enabled = false;
            return;
        }

        xDir = axis.normalized;
        zDir = Vector3.Cross(Vector3.up, xDir).normalized;

        float pf1 = Vector3.Distance(transform.position, focus1);
        float pf2 = Vector3.Distance(transform.position, focus2);

        // 現在位置を通る楕円
        a = (pf1 + pf2) * 0.5f;

        if (a <= c)
        {
            Debug.LogError("楕円を構成できません");
            enabled = false;
            return;
        }

        b = Mathf.Sqrt(a * a - c * c);

        Vector3 localPos = transform.position - center;

        float x = Vector3.Dot(localPos, xDir);
        float z = Vector3.Dot(localPos, zDir);

        theta = Mathf.Atan2(z / b, x / a);
    }

    void Update()
    {
        float e = c / a;

        float r =
            a * (1 - e * e)
            / (1 + e * Mathf.Cos(theta));

        float dTheta =
            (2f * Mathf.PI * a * b)
            / (orbitalPeriod * r * r);

        theta += dTheta * Time.deltaTime;

        float x = a * Mathf.Cos(theta);
        float z = b * Mathf.Sin(theta);

        transform.position =
            center +
            xDir * x +
            zDir * z;

        transform.LookAt(focus1);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(focus1, 0.3f);

        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(focus2, 0.3f);
    }
}