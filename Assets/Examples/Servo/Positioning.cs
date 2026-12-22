using UnityEngine;
using UnityEngine.UI;

public class Positioning : MonoBehaviour
{
    public ServoAmp amp;
    public InputField field;

    public void Go()
    {
        amp.Positioning(int.Parse(field.text));
    }

}
