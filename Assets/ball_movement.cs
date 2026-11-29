using UnityEngine;

public class ball_movement : MonoBehaviour
{
    public Rigidbody cameraTrans;
    public float speed = 5f;
    public float vmax = 20f;
    public float jump = 5f;

    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 velocity = cameraTrans.linearVelocity;
        Vector3 direction = new Vector3(velocity.x, 0f, velocity.z);

        Vector3 TorqueAxis = cameraTrans.transform.right*z + cameraTrans.transform.forward*(-x);

        rb.AddTorque(TorqueAxis*speed, ForceMode.Force);

        if(rb.linearVelocity.magnitude > vmax)
        {
            rb.linearVelocity = rb.linearVelocity.normalized * vmax;
        }
    }

    private void OnCollisionStay(Collision kolizja)
    {
        Vector3 JumpDirection = new Vector3(0f,jump, 0f);
        if(Input.GetKey(KeyCode.Space))
        {
            rb.AddForce(JumpDirection, ForceMode.Impulse);
        }
    }
}
