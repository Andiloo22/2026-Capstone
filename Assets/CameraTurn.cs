using UnityEngine;

public class CameraTurn : MonoBehaviour
{
    Rigidbody rb;
    float mousex;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        mousex = Input.GetAxis("Mouse X") * 200f * Time.fixedDeltaTime;
    }
    void FixedUpdate()
    {
        Quaternion turn = Quaternion.Euler(0f, mousex, 0f);

        rb.MoveRotation(rb.rotation * turn);
    }
}
