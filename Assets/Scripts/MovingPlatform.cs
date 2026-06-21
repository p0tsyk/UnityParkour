using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [Header("Точки маршрута")]
    public Transform pointA;
    public Transform pointB;

    [Header("Настройки")]
    public float speed = 1.5f;

    private float timeCount = 0f;
    private Vector3 lastPos;

    public Vector3 platformVelocity { get; private set; }

    void Start()
    {
        lastPos = transform.position;
    }

    void Update()
    {
        timeCount += Time.deltaTime * speed;
        float t = Mathf.PingPong(timeCount, 1f);

        transform.position = Vector3.Lerp(pointA.position, pointB.position, t);

        platformVelocity = (transform.position - lastPos) / Time.deltaTime;
        lastPos = transform.position;
    }
}