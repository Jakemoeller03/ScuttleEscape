using UnityEngine;

public class AnimationStateChanger : MonoBehaviour
{
    Animator animator;
    public string currentState = "Idle";
    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {

    }


    public void ChangeAnimationState(string newState, float newSpeed = 1, float transitionTime = 0.05f)
    {
        animator.speed = newSpeed;
        if (newState == currentState)
        {
            return;
        }

        animator.CrossFadeInFixedTime(newState, transitionTime);
        currentState = newState;
    }
}
