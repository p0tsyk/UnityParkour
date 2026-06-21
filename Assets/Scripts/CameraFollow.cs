using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target; 
    public Vector3 offset = new Vector3(0, 5, -8); 
    public float smoothSpeed = 3f; 

    void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;

        transform.LookAt(target);
    }
}