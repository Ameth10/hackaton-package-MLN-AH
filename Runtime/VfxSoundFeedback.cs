using System;
using UnityEngine;

namespace MLNFeedbacks
{
    [Serializable, FeedbackName("VFX + Sound", "VFX et son")]
    public class VfxSoundFeedback : Feedback
    {
        [Header("VFX")]
        [Tooltip("Prefab de particules (optionnel).")]
        public ParticleSystem vfxPrefab;

        [Tooltip("Décalage des particules par rapport à l'objet.")]
        public Vector3 vfxOffset = Vector3.zero;

        [Header("Son")]
        [Tooltip("Son à jouer (optionnel).")]
        public AudioClip sound;

        [Range(0f, 1f)] public float volume = 1f;

        [Tooltip("Variation aléatoire de la hauteur du son.")]
        [Range(0f, 0.5f)] public float pitchVariation = 0.1f;

        [NonSerialized] AudioSource _audioSource;

        protected override void OnStart()
        {
            if (vfxPrefab != null)
            {
                ParticleSystem vfx = UnityEngine.Object.Instantiate(vfxPrefab, transform.position + vfxOffset, Quaternion.identity);
                vfx.Play();
                UnityEngine.Object.Destroy(vfx.gameObject, vfx.main.duration + vfx.main.startLifetime.constantMax);
            }

            if (sound != null)
            {
                if (_audioSource == null && !transform.TryGetComponent(out _audioSource))
                {
                    _audioSource = transform.gameObject.AddComponent<AudioSource>();
                    _audioSource.playOnAwake = false;
                }

                _audioSource.pitch = 1f + UnityEngine.Random.Range(-pitchVariation, pitchVariation);
                _audioSource.PlayOneShot(sound, volume);
            }
        }

        protected override void Animate(float value) { }

        protected override void ResetState() { }
    }
}
