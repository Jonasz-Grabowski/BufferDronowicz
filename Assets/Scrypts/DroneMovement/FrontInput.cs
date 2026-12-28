
using UnityEngine;

public class FrontInput : DroneInput
{

    int n = 0;
    public override Vector4 GetPropellerSpeed()
    {
        if(n < 30)
        {
            n++;
            return new Vector4(0.6f, 0.6f, 1, 1);
        }


        return new Vector4(0.8f, 0.8f, 0.8f, 0.8f);
    }
}