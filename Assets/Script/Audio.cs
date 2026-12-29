using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;

    public AudioClip BGM;
    public AudioClip Jump;
    public AudioClip BoostJump;
    public AudioClip BreakRock;
    public AudioClip HitObstacle;

    private void Start()
    {
        if (musicSource != null && BGM != null)
        {
            musicSource.clip = BGM;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlaySFX(AudioClip clip)
    {
        if (SFXSource == null) return;
        AudioClip toPlay = clip != null ? clip : Jump;
        if (toPlay != null)
        {
            SFXSource.PlayOneShot(toPlay);
        }
    }

    public void PlayJump()
    {
        PlaySFX(Jump);
    }

    public void PlayBoost()
    {
        PlaySFX(BoostJump != null ? BoostJump : Jump);
    }

    public void PlayBreak()
    {
        if (SFXSource != null && BreakRock != null)
        {
            SFXSource.PlayOneShot(BreakRock);
        }
    }

    public void PlayHit()
    {
        if (SFXSource != null && HitObstacle != null)
        {
            SFXSource.PlayOneShot(HitObstacle);
        }
    }
}
