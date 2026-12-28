

using UnityEngine;

public class AirResistanse : MonoBehaviour
{

    [SerializeField] float airResistanceFactor;
    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        
        Vector3 linearVelocity = Vector3.Cross(rb.transform.up, rb.transform.up) * 0.1f;

        rb.AddForce(-rb.linearVelocity.magnitude*rb.linearVelocity * airResistanceFactor);

        //rb.AddForceAtPosition(-linearVelocity.magnitude*linearVelocity*k, new )
    }
}
