using UnityEngine;
using System.Collections;

public class CameraMove : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float startDelay = 1f;
    [SerializeField] private float maxY = 50f;
    private Vector3 moveDirection = Vector3.zero;

    void Start()
    {
        StartCoroutine(StartCameraMove());
    }

    void Update()
    {
        transform.position += moveDirection * moveSpeed * Time.deltaTime;

        if (transform.position.y >= maxY)
        {
            moveDirection = Vector3.zero;
            transform.position = new Vector3(transform.position.x, maxY, transform.position.z);
        }
    }

    IEnumerator StartCameraMove()
    {
        yield return new WaitForSeconds(startDelay);

        moveDirection = Vector3.up;
    }
}