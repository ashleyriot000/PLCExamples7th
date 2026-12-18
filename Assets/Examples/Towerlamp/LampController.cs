using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;

public class LampController : MonoBehaviour
{
    public MeshRenderer meshRenderer;

    private bool _isOn = false;
    public bool IsOn
    {
        get => _isOn;
        set
        {
            if (_isOn == value)
                return;
            
            if (_isOn = value)
                meshRenderer.material.EnableKeyword("_EMISSION");
            else
                meshRenderer.material.DisableKeyword("_EMISSION");
        }
    }

    private void Start()
    {
        if(meshRenderer == null)
            meshRenderer = GetComponent<MeshRenderer>();

        if(meshRenderer != null)
        {
            if (_isOn)
                meshRenderer.material.EnableKeyword("_EMISSION");
            else
                meshRenderer.material.DisableKeyword("_EMISSION");
        }
    }

}
