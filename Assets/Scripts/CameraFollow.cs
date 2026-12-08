using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;
    public float minY = 6f;
    public float maxY = 22f;

    void LateUpdate()
    {
        if (target == null) return;
        float targetY = Mathf.Clamp(target.position.y, minY, maxY);
        Vector3 desiredPosition = new Vector3(transform.position.x, targetY, transform.position.z);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}