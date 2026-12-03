using UnityEngine;
 
public class AudioCue : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip cueClip;
 
    // Wire this to an interaction event (Select Entered, OnClick, etc.)
    public void PlayCue()
    {
        // UnityEvents still call methods on a disabled component, so the A/B test
        // (unticking the component) only works with this guard.
        if (!isActiveAndEnabled) return;
        if (audioSource == null || cueClip == null) return;
        audioSource.PlayOneShot(cueClip);
    }
}
