using UnityEngine;

public class Kepler : MonoBehaviour
{
    [Header("焦点1")]
    public Vector3 focus1 = new Vector3(-0.1f, 0, 0);

    [Header("焦点2")]
    public Vector3 focus2 = new Vector3(0, 0, 0);

    [Header("公転周期(秒)")]
    public float orbitalPeriod = 20f;

    [Header("自転周期(秒)")]
    public float rotationPeriod = 5f;

    [Header("自転軸の傾き(度)")]
    [Range(-180f, 180f)]
    public float axialTilt = 23.4f;

    private float a;
    private float b;
    private float c;
    private float theta;

    private Vector3 center;
    private Vector3 xDir;
    private Vector3 zDir;

    // 自転用
    private float rotationAngle = 0f;
    private Vector3 orbitNormal;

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

        if (zDir.sqrMagnitude < 0.0001f)
        {
            Debug.LogError("焦点を結ぶ方向がY軸と平行です");
            enabled = false;
            return;
        }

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

        // 公転面に垂直な方向
        orbitNormal = Vector3.Cross(xDir, zDir).normalized;
    }

    void Update()
    {
        // =========================
        // 公転処理
        // =========================

        if (orbitalPeriod > 0f)
        {
            float e = c / a;

            float r =
                a * (1 - e * e)
                / (1 + e * Mathf.Cos(theta));

            float dTheta =
                (2f * Mathf.PI * a * b)
                / (orbitalPeriod * r * r);

            theta += dTheta * Time.deltaTime;
        }

        float x = a * Mathf.Cos(theta);
        float z = b * Mathf.Sin(theta);

        transform.position =
            center +
            xDir * x +
            zDir * z;


        // =========================
        // 自転処理
        // =========================

        if (Mathf.Abs(rotationPeriod) > 0.0001f)
        {
            float rotationSpeed = 360f / rotationPeriod;

            rotationAngle += rotationSpeed * Time.deltaTime;

            rotationAngle = Mathf.Repeat(rotationAngle, 360f);
        }

        // 公転面に対する自転軸の傾き
        Quaternion tiltRotation =
            Quaternion.AngleAxis(axialTilt, xDir)
            * Quaternion.LookRotation(zDir, orbitNormal);

        // 傾いた自転軸を中心に回転
        Quaternion spinRotation =
            Quaternion.AngleAxis(rotationAngle, Vector3.up);

        transform.rotation = tiltRotation * spinRotation;
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(focus1, 0.3f);

        Gizmos.color = Color.blue;
        Gizmos.DrawSphere(focus2, 0.3f);
    }
}