using UnityEngine;
using UnityEngine.AI;

public class ThrownStoneSound : MonoBehaviour
{
    public AudioClip impactSound;
    public float attentionRadius = 15f;
    [Tooltip("Loudness of the hit.")]
    [Range(0f, 1f)] public float impactVolume = 1f;
    [Tooltip("Distance (metres) within which the hit plays at full loudness; the camera sits far above, so keep it large.")]
    public float fullVolumeDistance = 12f;
    bool alerted;


    void OnCollisionEnter(Collision collision)
    {
        // Play impact sound: mostly 2D and loud, so it carries up to the camera like the other noises
        if (impactSound != null)
        {
            GameObject s = new GameObject("Stone Hit");
            s.transform.position = transform.position;
            AudioSource src = s.AddComponent<AudioSource>();
            src.clip = impactSound;
            src.volume = impactVolume;
            src.pitch = Random.Range(0.92f, 1.08f);
            src.spatialBlend = 0.35f;
            src.rolloffMode = AudioRolloffMode.Linear;
            src.minDistance = fullVolumeDistance;
            src.maxDistance = fullVolumeDistance * 4f;
            src.Play();
            Destroy(s, impactSound.length / src.pitch + 0.1f);
        }

        // Alert the killer once (first impact). He decides himself whether to go:
        // ignored while chasing, remembered while killing / checking a spot, followed while wandering.
        if (!alerted)
        {
            alerted = true;
            foreach (EnemyVision enemy in FindObjectsByType<EnemyVision>(FindObjectsSortMode.None))
                enemy.HearNoise(transform.position, attentionRadius);
        }

        // Destroy stone object after impact
        Destroy(gameObject, 2f);
    }
}