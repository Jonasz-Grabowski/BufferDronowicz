using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour
{
    public float speed = 10f;
    public float m = 0.1f;

    int counter = 0;
    Rigidbody rb;

    Vector3 obrot_px = new Vector3(0f,0f,0f);
    Vector3 obrot_mx = new Vector3(0f,0f,0f);
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector2 lewaGalka = Gamepad.current.leftStick.ReadValue();
        Vector2 prawaGalka = Gamepad.current.rightStick.ReadValue();

        Vector3 AngVel = transform.InverseTransformDirection(rb.angularVelocity);

        float pitch = AngVel.z;
        float yaw = AngVel.y;
        float roll = AngVel.x;

        if(prawaGalka.x>0)
        {
            Vector3 obrot_c = transform.up * Mathf.Abs(prawaGalka.x) * 10f;
            Vector3 pozycja = transform.position + transform.forward;
            rb.AddForceAtPosition(obrot_c - obrot_px, pozycja, ForceMode.VelocityChange);
            obrot_px = obrot_c;
        }
        if(prawaGalka.x<0)
        {
            Vector3 obrot_c = transform.up * Mathf.Abs(prawaGalka.x) * 10f;
            Vector3 pozycja = transform.position - transform.forward;
            rb.AddForceAtPosition(obrot_c - obrot_mx, pozycja, ForceMode.VelocityChange);
            obrot_mx = obrot_c;
        }
        if(prawaGalka.y>(0+m))
        {
            Vector3 obrot = transform.up * prawaGalka.y * 0.1f;
            Vector3 pozycja = transform.position - transform.right;
            rb.AddForceAtPosition(obrot, pozycja, ForceMode.VelocityChange);
        }
        if(prawaGalka.y<(0-m))
        {
            Vector3 obrot = transform.up * Mathf.Abs(prawaGalka.y) * 0.1f;
            Vector3 pozycja = transform.position + transform.right;
            rb.AddForceAtPosition(obrot, pozycja, ForceMode.VelocityChange);
        }
        if(lewaGalka.y>0.1)
        {
            rb.AddForceAtPosition(transform.up * lewaGalka.y * 30, transform.position, ForceMode.Force);
        }
        if(lewaGalka.x>(0+m))
        {
            Vector3 obrot = transform.up * Mathf.Abs(lewaGalka.x) * 0.1f;
            rb.AddRelativeTorque(obrot, ForceMode.VelocityChange);
        }
        if(lewaGalka.x<(0-m))
        {
            Vector3 obrot = transform.up * Mathf.Abs(lewaGalka.x) * 0.1f;
            rb.AddRelativeTorque(-obrot, ForceMode.VelocityChange);
        }
        counter = (counter+1)%2;
    }
    void OnGUI()
    {
        GUI.skin.label.fontSize = 50;

        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(0, 0, 450, 220), Texture2D.whiteTexture);

        GUI.color = Color.white;

        Vector3 localAngularVelocity =
            transform.InverseTransformDirection(rb.angularVelocity);

        GUI.Label(new Rect(10, 10, 300, 60),
            "Pitch: " + localAngularVelocity.z.ToString("F2"));

        GUI.Label(new Rect(10, 80, 300, 60),
            "Yaw: " + localAngularVelocity.y.ToString("F2"));

        GUI.Label(new Rect(10, 150, 300, 60),
            "Roll: " + localAngularVelocity.x.ToString("F2"));
    }
    IEnumerator Delay()
    {
        yield return new WaitForSeconds(1f);
    }
}
