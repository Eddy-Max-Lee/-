using UnityEngine;

// AudioEvent: plays a clip (or logs) when called by DepartmentTrigger / scene events
public class AudioEventTrigger : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip   clip; // Leave null in MVP – falls back to Debug.Log

    public void PlayAudio()
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
        else
        {
            // Placeholder: no clip assigned yet
            Debug.Log($"[AudioEvent] {gameObject.name} – audio triggered (no clip assigned)");
        }
    }
}
