using System.Collections.Generic;
using UnityEngine;

public class GripperController : MonoBehaviour
{
    public Animator anim;
    public List<Rigidbody> triggerList = new List<Rigidbody>();

    private void Awake()
    {
        if(anim == null)
        {
            anim = GetComponent<Animator>();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.attachedRigidbody.isKinematic)
            return;

        if (triggerList.Contains(other.attachedRigidbody))
            return;

        triggerList.Add(other.attachedRigidbody);
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.attachedRigidbody.isKinematic)
            return;

        if (!triggerList.Contains(other.attachedRigidbody))
            return;

        triggerList.Remove(other.attachedRigidbody);
    }

    public void TryGrab(bool isGrab)
    {
        anim.SetBool("IsGrab", isGrab);
    }

    public void Grab()
    {
        if (triggerList.Count == 0)
            return;

        triggerList[0].transform.SetParent(transform);
        triggerList[0].isKinematic = true;
    }

    public void Release()
    {
        if (triggerList.Count == 0)
            return;

        triggerList[0].transform.SetParent(null);
        triggerList[0].isKinematic = false;
    }

}
