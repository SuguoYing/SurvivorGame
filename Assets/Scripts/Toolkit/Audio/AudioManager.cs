
using ToolKit.Pool;
using System.Collections.Generic;
using SurvivorGame;
using ToolKit.Singleton;
using UnityEngine;

namespace ToolKit.Audio
{
    public class AudioManager : PersistentSingleton<AudioManager>, IAudioManager
    {
        public static readonly int BUTTON_CLICK_HASH = "Button Click".GetHashCode();

        [SerializeField] AudioDatabase database;
        [SerializeField] GameObject audioSource;

        public AudioDatabase AudioDatabase => database;

        private PoolComponent<AudioSource> audioSourcePool;
        private List<AudioData> aliveSources = new List<AudioData>();

        private Dictionary<int, SoundContainer> sounds;

        private AudioSave save;

        public float SoundVolume { 
            get => save.SoundVolume;
            set
            {
                save.SoundVolume = value;
                OnSoundVolumeChanged();
            }
        }

        public float MusicVolume
        {
            get => save.MusicVolume;
            set
            {
                save.MusicVolume = value;
                OnMusicVolumeChanged();
            }
        }

        protected override void Awake()
        {
            base.Awake();

            audioSourcePool = new PoolComponent<AudioSource>("audio source", audioSource, 2, null, true);

            gameObject.AddComponent<AudioListener>();

            sounds = new Dictionary<int, SoundContainer>();

            for(int i = 0; i < database.Sounds.Count; i++)
            {
                var sound = database.Sounds[i];
                var hash = sound.Name.GetHashCode();

                if (sounds.ContainsKey(hash))
                {
                    Debug.LogError($"Audio clip with the characterName {sound.Name} has already been added. You should rename one of the entries with this characterName.");
                } else
                {
                    sound.Init();
                    sounds.Add(hash, sound);
                }
            }

            GameController.RegisterAudioManager(this);
        }

        private void Start()
        {
            save = GameController.SaveManager.GetSave<AudioSave>("Audio");
        }

        public AudioSource PlaySound(AudioClip clip, float volume = 1, float pitch = 1)
        {
            var source = audioSourcePool.GetEntity();
            if (source == null)
            {
                Debug.LogWarning("Failed to get AudioSource from pool");
                return null;
            }
            
            source.clip = clip;

            source.loop = false;

            source.pitch = pitch;
            source.volume = volume * save.SoundVolume;

            var data = new AudioData() { source = source, volume = volume };
            aliveSources.Add(data);

            source.Play();

            return source;
        }

        public AudioSource PlaySound(int hash, float volume = 1, float pitch = 1)
        {
            if (sounds.ContainsKey(hash))
            {
                return sounds[hash].Play(false, volume, pitch);
            }

            Debug.LogWarning($"There are no sound with hash {hash} in the AudioDatabase");
            return null;
        }

        public AudioSource PlaySound(AudioClipData clipData, float volume = 1, float pitch = 1)
        {
            var source = audioSourcePool.GetEntity();
            if (source == null)
            {
                Debug.LogWarning("Failed to get AudioSource from pool");
                return null;
            }
            
            source.clip = clipData.AudioClip;

            source.loop = false;

            source.pitch = clipData.Pitch * pitch;
            source.volume = clipData.Volume * save.SoundVolume * volume;

            var data = new AudioData() { source = source, volume = clipData.Volume };
            aliveSources.Add(data);

            source.Play();

            return source;
        }

        public AudioSource PlayMusic(AudioClipData clipData)
        {
            var source = audioSourcePool.GetEntity();
            if (source == null)
            {
                Debug.LogWarning("Failed to get AudioSource from pool");
                return null;
            }
            
            source.clip = clipData.AudioClip;

            source.loop = true;

            source.pitch = clipData.Pitch;
            source.volume = clipData.Volume * save.MusicVolume;

            var data = new AudioData() { source = source, volume = clipData.Volume };
            aliveSources.Add(data);

            source.Play();

            return source;
        }

        public AudioSource PlayMusic(int hash)
        {
            if (sounds.ContainsKey(hash))
            {
                return sounds[hash].Play(true);
            }

            Debug.LogWarning($"There are no sound with hash {hash} in the AudioDatabase");
            return null;
        }

        private void OnSoundVolumeChanged()
        {
            for (int i = 0; i < aliveSources.Count; i++)
            {
                var source = aliveSources[i];
                if (source.source != null && !source.source.loop)
                {
                    source.source.volume = source.volume * save.SoundVolume;
                }
                else if (source.source == null)
                {
                    aliveSources.RemoveAt(i);
                    i--;
                }
            }
        }

        private void OnMusicVolumeChanged()
        {
            for (int i = 0; i < aliveSources.Count; i++)
            {
                var source = aliveSources[i];
                if (source.source != null && source.source.loop)
                {
                    source.source.volume = source.volume * save.MusicVolume;
                }
                else if (source.source == null)
                {
                    aliveSources.RemoveAt(i);
                    i--;
                }
            }
        }

        private void Update()
        {
            for(int i = 0; i < aliveSources.Count; i++)
            {
                if (aliveSources[i].source == null)
                {
                    aliveSources.RemoveAt(i);
                    i--;
                    continue;
                }
                
                if (!aliveSources[i].source.isPlaying && !aliveSources[i].source.loop)
                {
                    aliveSources[i].source.gameObject.SetActive(false);
                    aliveSources.RemoveAt(i);
                    i--;
                }
            }
        }

        public class AudioData
        {
            public AudioSource source;
            public float volume;
        }
    }
}