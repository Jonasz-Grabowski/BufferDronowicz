using UnityEngine;

public class StaticInput : DroneInput
{

    public override Vector4 GetPropellerSpeed()
    {
    
        return new Vector4(2, 2, 2, 2);
    }
}