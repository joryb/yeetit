using UnityEngine;

namespace YeetItSpaceEdition.Managers
{
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Audio Clips")]
        [SerializeField] private AudioClip launchSound;
        [SerializeField] private AudioClip landSound;
        [SerializeField] private AudioClip winSound;
        [SerializeField] private AudioClip failSound;
        [SerializeField] private AudioClip buttonClickSound;
        [SerializeField] private AudioClip achievementSound;

        private bool isMuted = false;
        private const string MUTE_KEY = "AudioMuted";

        public bool IsMuted => isMuted;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadMuteSetting();
        }

        private void LoadMuteSetting()
        {
            isMuted = PlayerPrefs.GetInt(MUTE_KEY, 0) == 1;
            ApplyMuteSetting();
        }

        private void SaveMuteSetting()
        {
            PlayerPrefs.SetInt(MUTE_KEY, isMuted ? 1 : 0);
            PlayerPrefs.Save();
        }

        public void ToggleMute()
        {
            isMuted = !isMuted;
            ApplyMuteSetting();
            SaveMuteSetting();
        }

        private void ApplyMuteSetting()
        {
            if (musicSource != null)
            {
                musicSource.mute = isMuted;
            }
            if (sfxSource != null)
            {
                sfxSource.mute = isMuted;
            }
        }

        public void PlayLaunchSound()
        {
            PlaySFX(launchSound);
        }

        public void PlayLandSound()
        {
            PlaySFX(landSound);
        }

        public void PlayWinSound()
        {
            PlaySFX(winSound);
        }

        public void PlayFailSound()
        {
            PlaySFX(failSound);
        }

        public void PlayButtonClick()
        {
            PlaySFX(buttonClickSound);
        }

        public void PlayAchievementSound()
        {
            PlaySFX(achievementSound);
        }

        private void PlaySFX(AudioClip clip)
        {
            if (sfxSource != null && clip != null && !isMuted)
            {
                sfxSource.PlayOneShot(clip);
            }
        }

        public void PlayMusic(AudioClip musicClip, bool loop = true)
        {
            if (musicSource == null || musicClip == null) return;

            if (musicSource.clip != musicClip)
            {
                musicSource.clip = musicClip;
                musicSource.loop = loop;
                if (!isMuted)
                {
                    musicSource.Play();
                }
            }
        }

        public void StopMusic()
        {
            if (musicSource != null)
            {
                musicSource.Stop();
            }
        }
    }
}
