using UnityEngine;

// EffectEvent: plays a sparkle ParticleSystem at the given world position
public class EffectEventTrigger : MonoBehaviour
{
    public ParticleSystem sparkleEffect; // Assign in Inspector; null = Debug.Log only

    public void PlayEffect(Vector3 worldPosition)
    {
        if (sparkleEffect != null)
        {
            sparkleEffect.transform.position = worldPosition;
            sparkleEffect.Play();
            Debug.Log($"[EffectEvent] Sparkle played at {worldPosition}");
        }
        else
        {
            Debug.Log($"[EffectEvent] Sparkle triggered at {worldPosition} (no ParticleSystem assigned)");
        }
    }
}
