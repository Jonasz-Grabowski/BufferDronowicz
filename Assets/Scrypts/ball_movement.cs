using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem; 

public class ball_movement : MonoBehaviour
{
    
    public float forwardSpeed = 7_500f;
    public float sidewaySpeed = 10_000f;

    Rigidbody rb;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        float forwardForceMultiplier = forwardSpeed * rb.mass;
        float sidewaysForceMultiplier = sidewaySpeed * rb.mass;
        Vector2 inputMovement = new Vector2();

        if(Keyboard.current.wKey.isPressed) inputMovement.x=1f;
        if(Keyboard.current.sKey.isPressed) inputMovement.x=-1f;

        if(Keyboard.current.dKey.isPressed) inputMovement.y=1f;
        if(Keyboard.current.aKey.isPressed) inputMovement.y=-1f;

        Vector3 ballVelocity = rb.linearVelocity.normalized;
        if(ballVelocity.AlmostZero())
        {
            float x = Random.Range(0f, 1f);
            float y = Random.Range(0f, 1f);
            float z = Random.Range(0f, 1f);
            ballVelocity = new Vector3(x, y, z);
        }
        Vector3 movementForward = ballVelocity * inputMovement.x * forwardForceMultiplier * Time.fixedDeltaTime;
        Vector3 movementSideways = Vector3.Cross(ballVelocity, Vector3.up) * sidewaysForceMultiplier * -inputMovement.y * Time.fixedDeltaTime;
        Vector3 movement = movementForward + movementSideways;
        rb.AddForce(movement);
    }

    
}
