using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class remove : StateMachineBehaviour
{
    public float fadeTime = 1f;
    private float fadeDelayElapsed = 0f;
    public float fadeDelay = 0.0f;
    private float time = 0;
    SpriteRenderer spr;
    GameObject ga;
    Color startcolor;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        spr = animator.GetComponent<SpriteRenderer>();
        startcolor = spr.color;
        ga = animator.gameObject;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if(fadeDelay >fadeDelayElapsed)
        {
            fadeDelayElapsed += Time.deltaTime;
        }
        else
        {
            time += Time.deltaTime;
            float newAlpha = (1 - time / fadeTime) * startcolor.a;
            spr.color = new Color(startcolor.r, startcolor.g, startcolor.b, newAlpha);
            if (time > fadeTime)
            {
                Destroy(ga);
            }
        }
        
    }

}
