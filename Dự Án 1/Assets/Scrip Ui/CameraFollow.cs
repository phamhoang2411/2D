using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;       // Nhân vật cần theo dõi
    public float smoothSpeed = 0.125f; // Độ mượt khi camera di chuyển
    public Vector3 offset;         // Khoảng cách giữa camera và nhân vật

    void LateUpdate()
    {
        if (target != null)
        {
            Vector3 desiredPosition = target.position + offset;
            Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
            transform.position = new Vector3(smoothedPosition.x, smoothedPosition.y, transform.position.z);
        }
    }
}
