using UnityEngine;

public class CameraUpDwn : MonoBehaviour
{
    float rotationX = 0f;
    void Start()
    {
        
    }

    void Update()
    {
        float mouseY = Input.GetAxis("Mouse Y") * 200f * Time.deltaTime;

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f);

        transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
    }
}
