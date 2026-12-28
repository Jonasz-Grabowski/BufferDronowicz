
using UnityEngine;

public class DronePhysics : MonoBehaviour
{
    private DroneInput input;
    [SerializeField] private Transform propellerFL;
    [SerializeField] private Transform propellerFR;
    [SerializeField] private Transform propellerBR;
    [SerializeField] private Transform propellerBL;

    [SerializeField] private float propellerSpeed;
    [SerializeField] private float angularVelocityFactor;

    private Rigidbody drone;
    void Start()
    {
        drone = GetComponent<Rigidbody>();
        input = new FrontInput();
    }

    void FixedUpdate()
    {
        Vector4 inputV = input.GetPropellerSpeed();

        drone.AddForceAtPosition(drone.transform.up.normalized * inputV.x * propellerSpeed, propellerFL.position);
        drone.AddForceAtPosition(drone.transform.up.normalized * inputV.y * propellerSpeed, propellerFR.position);
        drone.AddForceAtPosition(drone.transform.up.normalized * inputV.z * propellerSpeed, propellerBR.position);
        drone.AddForceAtPosition(drone.transform.up.normalized * inputV.w * propellerSpeed, propellerBL.position);


        drone.angularVelocity = drone.transform.up.normalized * angularVelocityFactor * (inputV.x + inputV.z - inputV.y - inputV.w);
    }
}
