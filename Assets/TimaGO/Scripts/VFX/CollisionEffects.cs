using TimaGO.Audio;
using UnityEngine;

namespace TimaGO.VFX
{
    public sealed class CollisionEffects : MonoBehaviour
    {
        public ParticleSystem sparkPrefab;
        public float minImpactSpeed = 6f;
        public float hapticImpactSpeed = 9f;
        public float cooldown = 0.18f;
        float nextTime;

        void OnCollisionEnter(Collision collision)
        {
            if (Time.time < nextTime) return;
            float impact = collision.relativeVelocity.magnitude;
            if (impact < minImpactSpeed) return;
            nextTime = Time.time + cooldown;
            if (sparkPrefab != null)
            {
                var fx = Instantiate(sparkPrefab, collision.GetContact(0).point, Quaternion.identity);
                fx.Play();
                Destroy(fx.gameObject, 2f);
            }
            AudioManager.Instance?.PlayCrash();
#if UNITY_IOS || UNITY_ANDROID
            if (impact >= hapticImpactSpeed) Handheld.Vibrate();
#endif
        }
    }
}
