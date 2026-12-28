using UnityEngine;
using static GroundChecker;

[RequireComponent(typeof(AudioSource))]
public class PlayerAudioController : MonoBehaviour
{
    [Header("Floor Material Sounds")]
    [SerializeField] private AudioClip metalFloorSound;

    private GroundChecker groundCheckerScp;
    private AudioSource playerAudio;

    private void Awake()
    {
        groundCheckerScp = GetComponent<GroundChecker>();
        playerAudio = GetComponent<AudioSource>();
    }

    private void OnEnable()
    {
        if (groundCheckerScp != null)
            groundCheckerScp.OnFloorTypeChanged += SetFloorSound;
    }

    private void OnDisable()
    {
        if (groundCheckerScp != null)
            groundCheckerScp.OnFloorTypeChanged -= SetFloorSound;
    }

    void Update()
    {
        CheckMovement();
    }

    private void CheckMovement()
    {
        Vector3 velocity = new Vector3(
            GetComponent<Rigidbody>().linearVelocity.x,
            0f,
            GetComponent<Rigidbody>().linearVelocity.z
        );

        bool isMoving = velocity.magnitude > 0.1f;

        if (groundCheckerScp.OnGround &&
            groundCheckerScp.CurrentFloorType == FloorType.Metal &&
            isMoving)
        {
            if (!playerAudio.isPlaying && metalFloorSound != null)
            {
                playerAudio.clip = metalFloorSound;
                playerAudio.loop = true;
                playerAudio.Play();
            }
        }
        else
        {
            playerAudio.Stop();
        }
    }

    /*--------------------------------------*/

    private void SetFloorSound(FloorType floorType)
    {
        switch (floorType)
        {
            case FloorType.Default:
            case FloorType.Unknown:
                playerAudio.Stop();
                playerAudio.clip = null;
                break;

            case FloorType.Metal:
                if (metalFloorSound == null)
                    return;

                if (playerAudio.clip != metalFloorSound)
                {
                    playerAudio.Stop();
                    playerAudio.clip = metalFloorSound;
                    playerAudio.Play();
                }
                break;
        }
    }
}