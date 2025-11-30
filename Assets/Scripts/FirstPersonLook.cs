using UnityEngine;

public class FirstPersonLook : MonoBehaviour
{
    public float sensitivity = 150f;
    public Transform playerBody;

    float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        // вращение вверх/вниз
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -60f, 60f); // ограничение головы
        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        // поворот тела робота влево/вправо
        playerBody.Rotate(Vector3.up * mouseX);
    }
}
