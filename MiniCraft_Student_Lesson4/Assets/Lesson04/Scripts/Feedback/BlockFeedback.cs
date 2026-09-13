using System;
using UnityEngine;

namespace MiniCraft
{
    [DisallowMultipleComponent]
    public sealed class BlockFeedback : MonoBehaviour
    {
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private ParticleSystem particles;

        private AudioClip mineClip;
        private AudioClip placeClip;

        private void Awake()
        {
            mineClip = CreateNoiseClip();
            placeClip = CreateToneClip();
        }

        public void PlayMine(Vector3 position, Color color)
        {
            Emit(position, color, 12);
            Play(mineClip, 0.45f);
        }

        public void PlayPlace(Vector3 position, Color color)
        {
            Emit(position, color, 6);
            Play(placeClip, 0.3f);
        }

        private void Emit(Vector3 position, Color color, int count)
        {
            if (particles == null)
            {
                return;
            }

            particles.transform.position = position;
            var emit = new ParticleSystem.EmitParams
            {
                startColor = color
            };
            particles.Emit(emit, count);
        }

        private void Play(AudioClip clip, float volume)
        {
            if (audioSource != null && clip != null)
            {
                audioSource.PlayOneShot(clip, volume);
            }
        }

        private static AudioClip CreateNoiseClip()
        {
            const int sampleRate = 22050;
            const int sampleCount = 2205;
            var samples = new float[sampleCount];
            var random = new System.Random(731);
            var previous = 0f;

            for (var index = 0; index < sampleCount; index++)
            {
                var noise = (float)(random.NextDouble() * 2.0 - 1.0);
                previous = Mathf.Lerp(previous, noise, 0.35f);
                samples[index] = previous * (1f - index / (float)sampleCount);
            }

            var clip = AudioClip.Create("Mine", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static AudioClip CreateToneClip()
        {
            const int sampleRate = 22050;
            const int sampleCount = 1764;
            var samples = new float[sampleCount];

            for (var index = 0; index < sampleCount; index++)
            {
                var progress = index / (float)sampleCount;
                var frequency = Mathf.Lerp(360f, 220f, progress);
                samples[index] = Mathf.Sin(2f * Mathf.PI * frequency * index / sampleRate)
                    * (1f - progress)
                    * 0.35f;
            }

            var clip = AudioClip.Create("Place", sampleCount, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}
