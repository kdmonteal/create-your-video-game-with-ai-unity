using UnityEngine;

public class ArepaAnimator : MonoBehaviour
{
    // Converting the name to a number once is faster and safer
    static readonly int Flip = Animator.StringToHash("Flip");

    Animator animator;

    void Awake() { animator = GetComponent<Animator>(); }

    public void PlayFlip()
    {
        animator.SetTrigger(Flip);
    }
}
