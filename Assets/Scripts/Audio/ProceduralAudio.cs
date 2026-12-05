using System;
using System.Collections;
using System.Threading.Tasks;
using UnityEngine;

namespace GTAKhan
{
    /// <summary>
    /// Synthesises the Stage 1 sounds in code so the project needs no audio files yet:
    /// cinematic bass boom, intro theme, menu theme, whoosh and UI clicks.
    /// The Render* methods only touch plain arrays, so they are safe to run on a background thread.
    /// This is placeholder-quality music; replace it with composed tracks in a later stage.
    /// </summary>
    public static class ProceduralAudio
    {
        public const int SampleRate = 22050;
        const float TwoPi = Mathf.PI * 2f;

        static AudioClip boom, whoosh, click, tick;
        public static AudioClip Boom { get { if (boom == null) boom = MakeClip("KhanBoom", RenderBassBoom()); return boom; } }
        public static AudioClip Whoosh { get { if (whoosh == null) whoosh = MakeClip("KhanWhoosh", RenderWhoosh()); return whoosh; } }
        public static AudioClip Click { get { if (click == null) click = MakeClip("KhanClick", RenderBlip(900f, 0.09f, 0.6f)); return click; } }
        public static AudioClip Tick { get { if (tick == null) tick = MakeClip("KhanTick", RenderBlip(1500f, 0.04f, 0.35f)); return tick; } }

        public static AudioClip MakeClip(string name, float[] data)
        {
            AudioClip c = AudioClip.Create(name, data.Length, 1, SampleRate, false);
            c.SetData(data, 0);
            return c;
        }

        /// <summary>Renders on a worker thread, then builds the clip on the main thread.</summary>
        public static IEnumerator MakeAsync(string name, Func<float[]> render, Action<AudioClip> done)
        {
            float[] data = null;
            Exception err = null;
            Task task = Task.Run(() => { try { data = render(); } catch (Exception e) { err = e; } });
            while (!task.IsCompleted) yield return null;
            if (data == null)
            {
                Debug.LogWarning("[Audio] Render failed for " + name + ": " + err);
                done(null);
                yield break;
            }
            done(MakeClip(name, data));
        }

        // ------------------------------------------------------------------ helpers
        static float Smooth(float x) { x = Mathf.Clamp01(x); return x * x * (3f - 2f * x); }
        static float Snap(float freq, float duration) { return Mathf.Round(freq * duration) / duration; }
        static float Semi(float baseFreq, float semis) { return baseFreq * Mathf.Pow(2f, semis / 12f); }

        static void SoftClip(float[] d, float gain)
        {
            float peak = 0.0001f;
            for (int i = 0; i < d.Length; i++) { float a = Mathf.Abs(d[i]); if (a > peak) peak = a; }
            float g = gain / peak;
            for (int i = 0; i < d.Length; i++) d[i] = (float)Math.Tanh(d[i] * g * 1.1);
        }

        static void AddPad(float[] d, float freq, float amp, float start, float attack, float lfoRate, float lfoPhase, float fadeOutLen)
        {
            double inc1 = TwoPi * freq / SampleRate, inc2 = TwoPi * freq * 1.004 / SampleRate;
            double p1 = 0, p2 = 0;
            float duration = d.Length / (float)SampleRate;
            int s0 = Mathf.Max(0, (int)(start * SampleRate));
            for (int i = s0; i < d.Length; i++)
            {
                float t = i / (float)SampleRate;
                float env = Smooth((t - start) / attack) * Smooth((duration - t) / fadeOutLen);
                float lfo = 0.75f + 0.25f * Mathf.Sin(TwoPi * lfoRate * t + lfoPhase);
                p1 += inc1; p2 += inc2;
                d[i] += (float)(Math.Sin(p1) + 0.6 * Math.Sin(p2)) * amp * env * lfo;
            }
        }

        static void AddPluck(float[] d, float start, float freq, float len, float amp)
        {
            int s0 = (int)(start * SampleRate);
            int cnt = (int)(len * SampleRate);
            float w = TwoPi * freq;
            for (int i = 0; i < cnt; i++)
            {
                int idx = s0 + i;
                if (idx < 0) continue;
                if (idx >= d.Length) break;
                float t = i / (float)SampleRate;
                float env = Mathf.Exp(-t * 3.2f) * Mathf.Min(1f, t * 250f);
                float v = Mathf.Sin(w * t)
                        + 0.5f * Mathf.Sin(2f * w * t) * Mathf.Exp(-t * 6f)
                        + 0.25f * Mathf.Sin(3f * w * t) * Mathf.Exp(-t * 9f);
                d[idx] += v * amp * env;
            }
        }

        static void AddKick(float[] d, float start, float amp)
        {
            int s0 = (int)(start * SampleRate);
            int cnt = (int)(0.45f * SampleRate);
            double ph = 0;
            for (int i = 0; i < cnt; i++)
            {
                int idx = s0 + i;
                if (idx < 0) continue;
                if (idx >= d.Length) break;
                float t = i / (float)SampleRate;
                float f = 42f + 110f * Mathf.Exp(-t * 22f);
                ph += TwoPi * f / SampleRate;
                d[idx] += (float)Math.Sin(ph) * Mathf.Exp(-t * 8f) * amp;
            }
        }

        static void AddHat(float[] d, float start, float amp, System.Random rng)
        {
            int s0 = (int)(start * SampleRate);
            int cnt = (int)(0.06f * SampleRate);
            float prev = 0f;
            for (int i = 0; i < cnt; i++)
            {
                int idx = s0 + i;
                if (idx < 0) continue;
                if (idx >= d.Length) break;
                float t = i / (float)SampleRate;
                float n = (float)rng.NextDouble() * 2f - 1f;
                float hp = n - prev; prev = n;
                d[idx] += hp * Mathf.Exp(-t * 70f) * amp;
            }
        }

        static void AddRiser(float[] d, float start, float end, float amp, System.Random rng)
        {
            int s0 = (int)(start * SampleRate);
            int s1 = Mathf.Min(d.Length, (int)(end * SampleRate));
            float lp = 0f;
            double ph = 0;
            for (int i = s0; i < s1; i++)
            {
                float x = (i - s0) / (float)(s1 - s0);
                float n = (float)rng.NextDouble() * 2f - 1f;
                lp += (n - lp) * (0.02f + 0.5f * x);
                float a = 0.03f + 0.97f * x * x;
                float f = 180f * Mathf.Pow(7.5f, x);
                ph += TwoPi * f / SampleRate;
                d[i] += (lp * a * 0.9f + (float)Math.Sin(ph) * 0.12f * x) * amp;
            }
        }

        // ------------------------------------------------------------------ renderers
        public static float[] RenderBassBoom()
        {
            float len = 3.5f;
            int n = (int)(len * SampleRate);
            float[] d = new float[n];
            System.Random rng = new System.Random(3);
            double ph = 0;
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SampleRate;
                float f = 34f + 80f * Mathf.Exp(-t * 9f);
                ph += TwoPi * f / SampleRate;
                float s = Mathf.Sin((float)(ph % TwoPi)) * Mathf.Exp(-t * 1.15f);
                s += 0.5f * Mathf.Sin((float)((ph * 0.5) % TwoPi)) * Mathf.Exp(-t * 0.9f);
                float noise = (float)rng.NextDouble() * 2f - 1f;
                lp += (noise - lp) * 0.08f;
                s += lp * Mathf.Exp(-t * 12f) * 1.2f;
                float tail = Mathf.Clamp01((len - t) / 0.3f);
                d[i] = (float)Math.Tanh(s * 1.6) * 0.9f * tail;
            }
            return d;
        }

        /// <summary>~34 s cinematic cue: pad, Hijaz-scale plucks, heartbeat kicks, hats, riser, and a chord stab at hitTime.</summary>
        public static float[] RenderIntroTheme(float duration, float hitTime)
        {
            int n = (int)(duration * SampleRate);
            float[] d = new float[n];
            System.Random rng = new System.Random(11);

            // Pad: D major-ish drone (D A D F# A) with an Eb (Hijaz colour) entering later.
            float[] pad = { 73.42f, 110.00f, 146.83f, 185.00f, 220.00f };
            for (int v = 0; v < pad.Length; v++)
                AddPad(d, pad[v], 0.075f / (1f + v * 0.25f), 1f, 5f, 0.07f + 0.03f * v, v, 2.5f);
            AddPad(d, 155.56f, 0.05f, 12f, 4f, 0.05f, 1.3f, 2.5f);

            // Hijaz melody (D Eb F# G A Bb C) in eighth notes.
            float[] pattern = { 0, 1, 4, 5, 4, 1, 0, -5, 7, 5, 4, 1, 0, 1, -5, 0 };
            int k = 0;
            for (float t = 5f; t < hitTime - 3.4f; t += 0.375f, k++)
            {
                float semis = pattern[k % pattern.Length];
                AddPluck(d, t, Semi(293.66f, semis), 1.4f, (k % 2 == 0) ? 0.10f : 0.06f);
            }

            // Heartbeat kick from the street shot, hats from the hero shot.
            for (float t = 9f; t < hitTime - 0.2f; t += 0.75f) AddKick(d, t, 0.34f);
            int h = 0;
            for (float t = 14f; t < hitTime - 0.2f; t += 0.375f, h++) AddHat(d, t, (h % 2 == 0) ? 0.10f : 0.06f, rng);

            // Riser into the title, then a gap, then the stab.
            AddRiser(d, hitTime - 3.2f, hitTime - 0.1f, 0.22f, rng);
            AddPluck(d, hitTime, 146.83f, 4.5f, 0.24f);
            AddPluck(d, hitTime, 220.00f, 4.5f, 0.18f);
            AddPluck(d, hitTime, 293.66f, 4.5f, 0.16f);
            AddPluck(d, hitTime, 369.99f, 4.5f, 0.12f);

            SoftClip(d, 0.85f);
            return d;
        }

        /// <summary>Seamless ambient loop for the main menu.</summary>
        public static float[] RenderMenuTheme(float duration)
        {
            int n = (int)(duration * SampleRate);
            float[] d = new float[n];
            System.Random rng = new System.Random(5);
            float[] pad = { 73.42f, 110.00f, 146.83f, 185.00f };
            for (int v = 0; v < pad.Length; v++)
            {
                double inc1 = TwoPi * Snap(pad[v], duration) / SampleRate;
                double inc2 = TwoPi * Snap(pad[v] * 1.004f, duration) / SampleRate;
                float lfoRate = (2 + v) / duration; // whole number of cycles per loop
                double p1 = 0, p2 = 0;
                float amp = 0.08f / (1f + v * 0.3f);
                for (int i = 0; i < n; i++)
                {
                    float t = i / (float)SampleRate;
                    float lfo = 0.7f + 0.3f * Mathf.Sin(TwoPi * lfoRate * t + v);
                    p1 += inc1; p2 += inc2;
                    d[i] += (float)(Math.Sin(p1) + 0.6 * Math.Sin(p2)) * amp * lfo;
                }
            }
            float[] pattern = { 0, 1, 4, 5, 4, 1, 0, -5, 7, 5, 4, 1, 0, 1, -5, 0 };
            int k = 0;
            for (float t = 1.5f; t < duration - 2.5f; t += 0.75f, k++)
            {
                if (k % 4 == 3) continue; // leave breathing space
                AddPluck(d, t, Semi(293.66f, pattern[k % pattern.Length]), 1.6f, (k % 2 == 0) ? 0.09f : 0.055f);
            }
            for (float t = 0f; t < duration - 0.6f; t += 1.5f) AddKick(d, t, 0.16f);
            for (float t = 0.75f; t < duration - 0.2f; t += 1.5f) AddHat(d, t, 0.05f, rng);
            SoftClip(d, 0.8f);
            return d;
        }

        public static float[] RenderWhoosh()
        {
            float len = 1.4f;
            int n = (int)(len * SampleRate);
            float[] d = new float[n];
            System.Random rng = new System.Random(21);
            float lp = 0f;
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SampleRate;
                float x = t / len;
                float bell = Mathf.Sin(Mathf.PI * x);
                bell *= bell;
                float noise = (float)rng.NextDouble() * 2f - 1f;
                lp += (noise - lp) * (0.02f + 0.4f * bell);
                d[i] = lp * bell * 1.6f;
            }
            SoftClip(d, 0.8f);
            return d;
        }

        public static float[] RenderBlip(float freq, float len, float amp)
        {
            int n = (int)(len * SampleRate);
            float[] d = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (float)SampleRate;
                float env = Mathf.Exp(-t / len * 6f) * Mathf.Min(1f, t * 600f);
                d[i] = (Mathf.Sin(TwoPi * freq * t) + 0.4f * Mathf.Sin(TwoPi * freq * 0.5f * t)) * env * amp * 0.6f;
            }
            return d;
        }
    }
}
