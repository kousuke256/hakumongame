using UnityEngine;
using System.Collections;

public class MovePoint : MonoBehaviour
{
    [SerializeField] private float startDelay = 1f;
    [SerializeField] private float[] moveSpeed;
    [SerializeField] private Vector2[] point;
    private Vector3 targetPoint;
    private Vector3 moveDirection = Vector3.zero;
    private int index;
    private float z;

    void Start()
    {
        index = point.Length;
        z = transform.position.z;
        targetPoint = new Vector3(point[0].x, point[0].y, z);
        StartCoroutine(StartCameraMove());
    }

    void Update()
    {
        if(index == point.Length)
        return;

        Debug.Log(index +""+ transform.position);

        // 目標地点に向かって移動
        transform.position = Vector3.MoveTowards(transform.position, targetPoint, moveSpeed[index] * Time.deltaTime);

        if ((Vector2)transform.position == point[index])
        {
            index++;
            targetPoint = new Vector3(point[index].x, point[index].y, z);
        }
    }

    IEnumerator StartCameraMove()
    {
        yield return new WaitForSeconds(startDelay);

        index = 0;
    }
}