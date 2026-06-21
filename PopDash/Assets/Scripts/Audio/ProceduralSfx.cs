using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// 无音频文件时生成简单提示音
    /// </summary>
    public static class ProceduralSfx
    {
        public static AudioClip CreatePop(float frequency = 880f, float duration = 0.08f)
        {
            return CreateTone(frequency, duration, volume: 0.35f, fadeOut: true);
        }

        public static AudioClip CreateBuzz(float frequency = 180f, float duration = 0.25f)
        {
            return CreateTone(frequency, duration, volume: 0.4f, fadeOut: true, squareWave: true);
        }

        /// <summary>Soft looping ambient bed for background music</summary>
        public static AudioClip CreateAmbientLoop(float loopDuration = 3f)
        {
            int sampleRate = 44100;
            int sampleCount = Mathf.Max(1, Mathf.RoundToInt(sampleRate * loopDuration));
            var clip = AudioClip.Create("AmbientLoop", sampleCount, 1, sampleRate, false);
            var data = new float[sampleCount];

            float[] notes = { 261.63f, 329.63f, 392f, 329.63f };

            for (int i = 0; i < sampleCount; i++)
            {
                float t = i / (float)sampleRate;
                int noteIndex = Mathf.FloorToInt(t / (loopDuration / notes.Length)) % notes.Length;
                float freq = notes[noteIndex];

                float wave = Mathf.Sin(2f * Mathf.PI * freq * t) * 0.55f;
                wave += Mathf.Sin(2f * Mathf.PI * freq * 2f * t) * 0.15f;

                float envelope = 0.12f + 0.04f * Mathf.Sin(2f * Mathf.PI * t / loopDuration);
                data[i] = wave * envelope;
            }

            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip CreateTone(
            float frequency,
            float duration,
            float volume,
            bool fadeOut,
            bool squareWave = false)
        {
            int sampleRate = 44100;
            int sampleCount = Mathf.Max(1, Mathf.RoundToInt(sampleRate * duration));
            var clip = AudioClip.Create("ProceduralTone", sampleCount, 1, sampleRate, false);
            var data = new float[sampleCount];

            for (int i = 0; i < sampleCount; i++)
            {
                float t = i / (float)sampleRate;
                float wave = squareWave
                    ? Mathf.Sign(Mathf.Sin(2f * Mathf.PI * frequency * t))
                    : Mathf.Sin(2f * Mathf.PI * frequency * t);

                float envelope = fadeOut ? 1f - (i / (float)sampleCount) : 1f;
                data[i] = wave * volume * envelope;
            }

            clip.SetData(data, 0);
            return clip;
        }
    }
}
