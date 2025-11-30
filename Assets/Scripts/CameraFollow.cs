using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;      
    public Vector3 offset = new Vector3(0, 2, -5);
    public float smoothSpeed = 10f;

    private void LateUpdate()
    {
        Vector3 desiredPos = target.position + target.TransformDirection(offset);
        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);

        transform.LookAt(target);
    }
}
