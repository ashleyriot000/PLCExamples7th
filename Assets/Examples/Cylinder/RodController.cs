using UnityEngine;

public class RodController : MonoBehaviour
{
    public ConfigurableJoint joint;
    public Vector3 forwardPosition;
    public Vector3 reversePosition;

    private bool _isOnForward;
    public bool IsOnForward
    {
        get => _isOnForward;
        set
        {
            if (_isOnForward == value)
                return;

            if(_isOnForward = value)
            {
                if (_isOnReverse == false)
                    joint.targetPosition = forwardPosition;
            }
            else
            {
                if(_isOnReverse == true)
                    joint.targetPosition = reversePosition;
            }
        }
    }

    private bool _isOnReverse;
    public bool IsOnReverse
    {
        get => _isOnReverse;
        set
        {
            if (_isOnReverse == value)
                return;

            if (_isOnReverse = value)
            {
                if (_isOnForward == false)
                    joint.targetPosition = reversePosition;
            }
            else
            {
                if (_isOnForward == true)
                    joint.targetPosition = forwardPosition;
            }
        }
    }
}
