using UnityEngine;

public class GentryController : MonoBehaviour
{
    public Animator anim;

    private void Start()
    {
        if(anim == null)
            anim = GetComponent<Animator>();
    }

    public void StartOPR()
    {
        anim.SetTrigger("OPR");
    }

    public void StartPositioning(int positionNum)
    {
        anim.SetTrigger("Positioning");
        anim.SetInteger("PID", positionNum);
    }
}
