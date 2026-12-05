using System.Collections;
using UnityEngine;

namespace GTAKhan
{
    /// <summary>
    /// Three channels: music (fades), sound effects, and voice (dialogue). Volumes follow GameSettings.
    /// Created automatically by GameBootstrap and kept alive between scenes.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        AudioSource music, sfx, voice;
        float musicFade = 1f;
        Coroutine musicRoutine;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(this); return; }
            Instance = this;
            music = MakeSource("Music"); music.loop = true;
            sfx = MakeSource("SFX");
            voice = MakeSource("Voice");
        }

        AudioSource MakeSource(string n)
        {
            GameObject go = new GameObject(n);
            go.transform.SetParent(transform, false);
            AudioSource s = go.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.spatialBlend = 0f;
            return s;
        }

        void Update()
        {
            float master = GameSettings.MasterVolume;
            music.volume = master * GameSettings.MusicVolume * musicFade;
            sfx.volume = master * GameSettings.SfxVolume;
            voice.volume = master * GameSettings.VoiceVolume;
        }

        // ------------------------------------------------------------------ music
        public void PlayMusic(AudioClip clip, float fadeIn = 1f, bool loop = true)
        {
            if (clip == null) return;
            if (musicRoutine != null) StopCoroutine(musicRoutine);
            musicRoutine = StartCoroutine(MusicRoutine(clip, fadeIn, loop));
        }

        public void StopMusic(float fadeOut = 0.5f)
        {
            if (musicRoutine != null) StopCoroutine(musicRoutine);
            musicRoutine = StartCoroutine(StopRoutine(fadeOut));
        }

        IEnumerator MusicRoutine(AudioClip clip, float fadeIn, bool loop)
        {
            while (music.isPlaying && musicFade > 0.01f)
            {
                musicFade = Mathf.MoveTowards(musicFade, 0f, Time.unscaledDeltaTime / 0.4f);
                yield return null;
            }
            music.Stop();
            music.clip = clip;
            music.loop = loop;
            musicFade = 0f;
            music.Play();
            while (musicFade < 1f)
            {
                musicFade = Mathf.MoveTowards(musicFade, 1f, Time.unscaledDeltaTime / Mathf.Max(0.05f, fadeIn));
                yield return null;
            }
        }

        IEnumerator StopRoutine(float fadeOut)
        {
            while (musicFade > 0f)
            {
                musicFade = Mathf.MoveTowards(musicFade, 0f, Time.unscaledDeltaTime / Mathf.Max(0.05f, fadeOut));
                yield return null;
            }
            music.Stop();
        }

        // ------------------------------------------------------------------ sfx / voice
        public void PlaySfx(AudioClip clip, float volume = 1f)
        {
            if (clip != null) sfx.PlayOneShot(clip, volume);
        }

        public void PlayClick() { PlaySfx(ProceduralAudio.Click, 0.8f); }

        /// <summary>Plays a dialogue line and returns its length in seconds (used by the subtitle system in a later stage).</summary>
        public float PlayVoice(AudioClip clip)
        {
            if (clip == null) return 0f;
            voice.Stop();
            voice.clip = clip;
            voice.Play();
            return clip.length;
        }

        public void StopVoice() { voice.Stop(); }
        public bool IsVoicePlaying { get { return voice.isPlaying; } }
    }
}
