using UnityEngine;

public class RPMChanger : MonoBehaviour
{
    public ShaftController shaft;

    public void SetRPM(string rpm)
    {
        shaft.SetRPM(float.Parse(rpm));
    }
}
