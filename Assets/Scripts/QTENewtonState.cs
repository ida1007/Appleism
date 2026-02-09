using UnityEngine;

public class QTENewtonState : MonoBehaviour
{
    public Animator animator;

    public void SetState(int state) // 1/2/3
    {
        Debug.Log($"A -> State{state}");
        if (animator != null)
            animator.SetInteger("State", state);
    }
}

