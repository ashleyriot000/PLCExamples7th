using UnityEngine;
using UnityEngine.UI;

public class UnitDisplayer : MonoBehaviour
{
    public Text pulseText;
    public Text unitText;

    public void ChangeUnit(float unit)
    {
        unitText.text = $"{unit:F1}mm";
    }

    public void ChangePulse(int pulse)
    {
        pulseText.text = pulse.ToString();
    }

}
