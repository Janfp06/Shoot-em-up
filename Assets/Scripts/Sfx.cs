using System;
using System.Collections.Generic;
using UnityEngine;

public enum SfxType { Shoot, OrbShoot, Hit, PlayerHurt, Explosion, BossLand, Throw }

// Efectos de sonido generados por código. No hace falta ningún archivo de audio.
// Uso: Sfx.Play(SfxType.Shoot, 0.4f);
public static class Sfx
{
    const int Rate = 44100;
    static readonly Dictionary<SfxType, AudioClip> clips = new Dictionary<SfxType, AudioClip>();
    static AudioSource source;

    public static void Play(SfxType type, float volume =1f)
    {
        if (source == null)
        {
            var go = new GameObject("Sfx");
            UnityEngine.Object.DontDestroyOnLoad(go);
            source = go.AddComponent<AudioSource>();
            source.playOnAwake = false;
        }

        if (!clips.TryGetValue(type, out var clip) || clip == null)
        {
            clip = Build(type);
            clips[type] = clip;
        }
        source.PlayOneShot(clip, volume);
    }

    static AudioClip Build(SfxType type)
    {
        switch (type)
        {
            case SfxType.Shoot: return Tone("Shoot", 0.12f, 900f, 300f, 0.5f, 0f, 6f);
            case SfxType.OrbShoot: return Tone("OrbShoot", 0.16f, 500f, 1000f, 0f, 0f, 4f);
            case SfxType.Hit: return Tone("Hit", 0.08f, 220f, 110f, 0f, 0.6f, 9f);
            case SfxType.PlayerHurt: return Tone("PlayerHurt", 0.35f, 420f, 110f, 1f, 0.15f, 3f);
            case SfxType.BossLand: return Tone("BossLand", 0.45f, 90f, 35f, 0f, 0.5f, 5f, 0.12f);
            case SfxType.Throw: return Noise("Throw", 0.28f, 0.05f, 0.5f, 2f, true);
            default: return Noise("Explosion", 0.7f, 0.04f, 0.04f, 3.5f, false);
        }
    }

    // Tono con barrido de frecuencia + algo de ruido y caída exponencial.
    // wave: 0 = seno, 0.5 = mezcla, 1 = cuadrada.  lowpass > 0 suaviza el sonido.
    static AudioClip Tone(string name, float duration, float f0, float f1, float wave, float noise, float decay, float lowpass = 0f)
    {
        int n = (int)(Rate * duration);
        var data = new float[n];
        var rng = new System.Random(name.GetHashCode());
        float phase = 0f, lp = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / n;
            float f = Mathf.Lerp(f0, f1, t);
            phase += 2f * Mathf.PI * f / Rate;
            float sine = Mathf.Sin(phase);
            float square = sine >= 0f ? 1f : -1f;
            float s = Mathf.Lerp(sine, square, wave);
            s += ((float)rng.NextDouble() * 2f - 1f) * noise;
            if (lowpass > 0f) { lp += lowpass * (s - lp); s = lp * 3f; }
            float env = Mathf.Exp(-decay * t) * Mathf.Clamp01(i / 80f);
            data[i] = Mathf.Clamp(s * env * 0.6f, -1f, 1f);
        }
        return MakeClip(name, data);
    }

    // Ruido filtrado. whoosh = true: sube el brillo (silbido); false: retumbo grave (explosión).
    static AudioClip Noise(string name, float duration, float lowStart, float lowEnd, float decay, bool whoosh)
    {
        int n = (int)(Rate * duration);
        var data = new float[n];
        var rng = new System.Random(name.GetHashCode());
        float lp = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = (float)i / n;
            float a = Mathf.Lerp(lowStart, lowEnd, t);
            float x = (float)rng.NextDouble() * 2f - 1f;
            lp += a * (x - lp);
            float env = whoosh ? Mathf.Sin(Mathf.PI * t) : Mathf.Exp(-decay * t);
            env *= Mathf.Clamp01(i / 80f);
            float gain = whoosh ? 3f : 5f;
            data[i] = Mathf.Clamp(lp * gain * env, -1f, 1f);
        }
        return MakeClip(name, data);
    }

    static AudioClip MakeClip(string name, float[] data)
    {
        var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
