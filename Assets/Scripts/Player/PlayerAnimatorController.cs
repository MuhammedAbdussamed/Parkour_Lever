using UnityEngine;

public class PlayerAnimatorController : MonoBehaviour
{
    // Script References
    private PlayerController playerController;
    private PlayerStats playerStats;

    // Components
    private Animator playerAnimator;
    
    void Start()
    {
        playerController = GetComponent<PlayerController>();
        playerStats = GetComponent<PlayerStats>();

        playerAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        SetAnimationState();
    }

    void SetAnimationState()
    {

    }
}
