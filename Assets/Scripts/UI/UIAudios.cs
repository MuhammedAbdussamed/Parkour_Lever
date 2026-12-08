using UnityEngine;

public class UIAudios : MonoBehaviour
{
    [Header("Keypad Audios")]
    [SerializeField] private AudioClip correctPassSound;
    [SerializeField] private AudioClip wrongPassSound;

    private AudioSource uiAudio;

    void Awake()
    {
        uiAudio = GetComponent<AudioSource>();
    }

    #region ----- Functions -----

    public void PlayCorrectPasswordSound()
    {
        uiAudio.PlayOneShot(correctPassSound);
    }

    /*---*/

    public void PlayWrongPasswordSound()
    {
        uiAudio.PlayOneShot(wrongPassSound);
    }

    #endregion

}
