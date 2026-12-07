using UnityEngine;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour
{
    public float speed = 10f;
    public float m = 0.1f;
    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 lewaGalka = Gamepad.current.leftStick.ReadValue();
        Vector2 prawaGalka = Gamepad.current.rightStick.ReadValue();

        if(prawaGalka.x>(0+m))
        {
            Vector3 obrot = transform.up * Mathf.Abs(prawaGalka.x) * speed;
            Vector3 pozycja = transform.position + transform.forward;
            rb.AddForceAtPosition(obrot, pozycja, ForceMode.Force);
        }
        if(prawaGalka.x<(0-m))
        {
            Vector3 obrot = transform.up * Mathf.Abs(prawaGalka.x) * speed;
            Vector3 pozycja = transform.position - transform.forward;
            rb.AddForceAtPosition(obrot, pozycja, ForceMode.Force);
        }
        if(prawaGalka.y>(0+m))
        {
            Vector3 obrot = transform.up * prawaGalka.y * speed;
            Vector3 pozycja = transform.position - transform.right;
            rb.AddForceAtPosition(obrot, pozycja, ForceMode.Force);
        }
        if(prawaGalka.y<(0-m))
        {
            Vector3 obrot = transform.up * Mathf.Abs(prawaGalka.y) * speed;
            Vector3 pozycja = transform.position + transform.right;
            rb.AddForceAtPosition(obrot, pozycja, ForceMode.Force);
        }
        if(lewaGalka.y>0.1)
        {
            rb.AddForceAtPosition(transform.up * lewaGalka.y * 50, transform.position, ForceMode.Force);
        }
        if(lewaGalka.x>(0+m))
        {
            Vector3 obrot = transform.up * Mathf.Abs(lewaGalka.x) * speed;
            rb.AddRelativeTorque(obrot, ForceMode.Force);
        }
        if(lewaGalka.x<(0-m))
        {
            Vector3 obrot = transform.up * Mathf.Abs(lewaGalka.x) * speed;
            rb.AddRelativeTorque(-obrot, ForceMode.Force);
        }
    }
}
