using System.Collections.Generic;
using ToolKit.Easing;
using ToolKit.Singleton;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

namespace ToolKit.AudioFramework
{
    public class AudioManager : PersistentSingleton<AudioManager>
    {
        [Header("Settings")]
        public LiteAudioSettingsSO SettingsSO;

        [Header("Pool")]
        [Tooltip("对象池大小，应约等于同时播放的最大音效数量")]
        public int PoolSize = 10;
        [Tooltip("对象池是否可以动态扩展")]
        public bool PoolCanExpand = true;

        private LiteAudioPool _pool;
        private List<AudioSound> _sounds;
        private Dictionary<int, int> _soundIndexMap; 
        private Dictionary<AudioClip, List<int>> _clipIndexMap;
        private Dictionary<AudioSource, IEasingCoroutine> _fadeCoroutines;
        private Dictionary<LiteAudioTrack, IEasingCoroutine> _fadeTrackCoroutines;
        private AudioSound _tempSound;

        protected override void Awake()
        {
            base.Awake();
            Initialize();
        }

        private void Start()
        {
            if (SettingsSO != null && SettingsSO.Settings.AutoLoad)
            {
                SettingsSO.LoadSettings();
            }
        }

        private void Initialize()
        {
            _pool = new LiteAudioPool();
            _sounds = new List<AudioSound>();
            _soundIndexMap = new Dictionary<int, int>();
            _clipIndexMap = new Dictionary<AudioClip, List<int>>();
            _pool.FillPool(PoolSize, transform);
            _fadeCoroutines = new Dictionary<AudioSource, IEasingCoroutine>();
            _fadeTrackCoroutines = new Dictionary<LiteAudioTrack, IEasingCoroutine>();
            _tempSound = new AudioSound();
        }

        #region PlaySound

        public AudioSource PlaySound(int hashCode, LiteAudioPlayOptions options)
        {
            return null;
        } 

        public AudioSource PlaySound(AudioClip clip, LiteAudioPlayOptions options)
        {
            return PlaySoundInternal(clip, options);
        }

        public AudioSource PlaySound(AudioClip clip, LiteAudioTrack track = LiteAudioTrack.Sfx,
            Vector3 location = default, bool loop = false, float volume = 1f, int id = 0,
            bool fade = false, float fadeInitialVolume = 0f, float fadeDuration = 1f,
            bool persistent = false, AudioSource recycleSource = null, AudioMixerGroup audioGroup = null,
            float pitch = 1f, float spatialBlend = 0f)
        {
            var options = LiteAudioPlayOptions.Default;
            options.Track = track;
            options.Location = location;
            options.Loop = loop;
            options.Volume = volume;
            options.ID = id;
            options.Fade = fade;
            options.FadeInitialVolume = fadeInitialVolume;
            options.FadeDuration = fadeDuration;
            options.Persistent = persistent;
            options.RecycleSource = recycleSource;
            options.AudioGroup = audioGroup;
            options.Pitch = pitch;
            options.SpatialBlend = spatialBlend;
            return PlaySoundInternal(clip, options);
        }

        private AudioSource PlaySoundInternal(AudioClip clip, LiteAudioPlayOptions options)
        {
            if (clip == null) return null;

            AudioSource source = options.RecycleSource;

            if (source == null)
            {
                source = _pool.GetAvailableSource(PoolCanExpand, transform);
                if (source != null && !options.Loop)
                {
                    StartCoroutine(_pool.AutoDisableSource(
                        clip.length / Mathf.Max(Mathf.Abs(options.Pitch), 0.001f), source, clip,
                        options.DoNotAutoRecycleIfNotDonePlaying, options.PlaybackTime, options.PlaybackDuration));
                }
            }

            if (source == null)
            {
                var go = new GameObject("LiteAudio_" + clip.name);
                SceneManager.MoveGameObjectToScene(go, gameObject.scene);
                source = go.AddComponent<AudioSource>();
            }

            ConfigureSource(source, clip, options);

            if (options.AttachToTransform != null)
            {
                source.transform.SetParent(options.AttachToTransform);
                source.transform.localPosition = Vector3.zero;
            }

            source.Play();

            if (!options.Loop && options.RecycleSource == null)
            {
                float delay = options.PlaybackDuration > 0 ? options.PlaybackDuration : clip.length - options.PlaybackTime;
                Destroy(source.gameObject, delay);
            }

            if (options.Fade)
            {
                FadeSound(source, options.FadeDuration, options.FadeInitialVolume, options.Volume, options.FadeCurve);
            }

            if (options.SoloTrack)
            {
                MuteTrack(options.Track, true);
                source.mute = false;
                if (options.AutoUnSoloOnEnd)
                {
                    StartCoroutine(UnmuteTrackDelayed(options.Track, clip.length));
                }
            }
            else if (options.SoloAllTracks)
            {
                MuteAllTracks(true);
                source.mute = false;
                if (options.AutoUnSoloOnEnd)
                {
                    StartCoroutine(UnmuteAllTracksDelayed(clip.length));
                }
            }

            TrackSound(source, options);

            return source;
        }

        private void ConfigureSource(AudioSource source, AudioClip clip, LiteAudioPlayOptions options)
        {
            source.transform.position = options.Location;
            source.clip = clip;
            
            float finalPitch = Mathf.Max(options.Pitch, 0.001f);
            source.pitch = finalPitch;
            
            source.spatialBlend = options.SpatialBlend;
            source.panStereo = options.PanStereo;
            source.loop = options.Loop;
            source.bypassEffects = options.BypassEffects;
            source.bypassListenerEffects = options.BypassListenerEffects;
            source.bypassReverbZones = options.BypassReverbZones;
            source.priority = options.Priority;
            source.reverbZoneMix = options.ReverbZoneMix;
            source.dopplerLevel = options.DopplerLevel;
            source.spread = options.Spread;
            source.rolloffMode = options.RolloffMode;
            source.minDistance = options.MinDistance;
            source.maxDistance = options.MaxDistance;
            source.time = options.PlaybackTime;
            source.volume = options.Volume;

            if (SettingsSO != null)
            {
                var group = SettingsSO.GetMixerGroup(options.Track);
                if (options.AudioGroup != null)
                {
                    group = options.AudioGroup;
                }
                source.outputAudioMixerGroup = group;
            }
        }

        private void TrackSound(AudioSource source, LiteAudioPlayOptions options)
        {
            _tempSound.ID = options.ID;
            _tempSound.Track = options.Track;
            _tempSound.Source = source;
            _tempSound.Persistent = options.Persistent;
            _tempSound.PlaybackTime = options.PlaybackTime;
            _tempSound.PlaybackDuration = options.PlaybackDuration;

            bool found = false;
            for (int i = 0; i < _sounds.Count; i++)
            {
                if (_sounds[i].Source == source)
                {
                    UpdateSoundIndexMaps(i, options.ID, clip: null, oldId: _sounds[i].ID);
                    _sounds[i] = _tempSound;
                    found = true;
                    break;
                }
            }

            if (!found)
            {
                int newIndex = _sounds.Count;
                _sounds.Add(_tempSound);
                AddToIndexMaps(newIndex, options.ID, source.clip);
            }
        }

        private void AddToIndexMaps(int index, int id, AudioClip clip)
        {
            if (id != 0) _soundIndexMap[id] = index;
            
            if (clip != null)
            {
                if (!_clipIndexMap.ContainsKey(clip))
                    _clipIndexMap[clip] = new List<int>();
                _clipIndexMap[clip].Add(index);
            }
        }

        private void UpdateSoundIndexMaps(int index, int id, AudioClip clip, int oldId = 0, AudioClip oldClip = null)
        {
            if (oldId != 0 && oldId != id && _soundIndexMap.TryGetValue(oldId, out var oldIdx) && oldIdx == index)
                _soundIndexMap.Remove(oldId);
            
            if (id != 0) _soundIndexMap[id] = index;

            if (oldClip != null && oldClip != clip && _clipIndexMap.TryGetValue(oldClip, out var list))
            {
                list.Remove(index);
                if (list.Count == 0) _clipIndexMap.Remove(oldClip);
            }

            if (clip != null)
            {
                if (!_clipIndexMap.ContainsKey(clip))
                    _clipIndexMap[clip] = new List<int>();
                
                if (!_clipIndexMap[clip].Contains(index))
                    _clipIndexMap[clip].Add(index);
            }
        }

        private void RemoveFromIndexMaps(int index, AudioSound sound)
        {
            if (sound.ID != 0 && _soundIndexMap.TryGetValue(sound.ID, out var idx) && idx == index)
                _soundIndexMap.Remove(sound.ID);

            if (sound.Source != null && sound.Source.clip != null && _clipIndexMap.TryGetValue(sound.Source.clip, out var list))
            {
                list.Remove(index);
                if (list.Count == 0) _clipIndexMap.Remove(sound.Source.clip);
            }
        }

        #endregion

        #region SoundControls

        public void PauseSound(AudioSource source) => source?.Pause();
        public void ResumeSound(AudioSource source) => source?.Play();
        public void StopSound(AudioSource source) => source?.Stop();

        public void FreeSound(AudioSource source)
        {
            if (source == null) return;
            
            StopFadeSound(source);
            source.Stop();
            
            for (int i = _sounds.Count - 1; i >= 0; i--)
            {
                if (_sounds[i].Source == source)
                {
                    RemoveFromIndexMaps(i, _sounds[i]);
                    _sounds.RemoveAt(i);
                    break;
                }
            }
            
            if (!_pool.FreeSound(source))
            {
                Destroy(source.gameObject);
            }
        }

        #endregion

        #region TrackControls

        public void MuteTrack(LiteAudioTrack track, bool immediate = false)
        {
            if (immediate)
            {
                ControlTrack(track, AudioTrackEventType.Mute);
            }
            else
            {
                StartCoroutine(MuteTrackCoroutine(track, true, 0f));
            }
        }

        public void UnmuteTrack(LiteAudioTrack track) => ControlTrack(track, AudioTrackEventType.Unmute);
        public void SetTrackVolume(LiteAudioTrack track, float volume) => ControlTrack(track, AudioTrackEventType.SetVolume, volume);
        public void PauseTrack(LiteAudioTrack track) => ControlTrack(track, AudioTrackEventType.Pause);
        public void PlayTrack(LiteAudioTrack track) => ControlTrack(track, AudioTrackEventType.Play);
        public void StopTrack(LiteAudioTrack track) => ControlTrack(track, AudioTrackEventType.Stop);
        public void FreeTrack(LiteAudioTrack track) => ControlTrack(track, AudioTrackEventType.Free);

        private void ControlTrack(LiteAudioTrack track, AudioTrackEventType eventType, float volume = 0f)
        {
            if (SettingsSO == null) return;

            string param = SettingsSO.GetVolumeParam(track);

            switch (eventType)
            {
                case AudioTrackEventType.Mute:
                    float mutedVol = 0f;
                    SettingsSO.TargetMixer?.GetFloat(param, out mutedVol);
                    switch (track)
                    {
                        case LiteAudioTrack.Master: SettingsSO.Settings.MutedMasterVolume = mutedVol; SettingsSO.Settings.MasterOn = false; break;
                        case LiteAudioTrack.Music: SettingsSO.Settings.MutedMusicVolume = mutedVol; SettingsSO.Settings.MusicOn = false; break;
                        case LiteAudioTrack.Sfx: SettingsSO.Settings.MutedSfxVolume = mutedVol; SettingsSO.Settings.SfxOn = false; break;
                        case LiteAudioTrack.Ambient: SettingsSO.Settings.MutedAmbientVolume = mutedVol; SettingsSO.Settings.AmbientOn = false; break;
                        case LiteAudioTrack.UI: SettingsSO.Settings.MutedUIVolume = mutedVol; SettingsSO.Settings.UIOn = false; break;
                    }
                    SettingsSO.TargetMixer?.SetFloat(param, -80f);
                    break;

                case AudioTrackEventType.Unmute:
                    float savedVol = track switch
                    {
                        LiteAudioTrack.Master => SettingsSO.Settings.MutedMasterVolume,
                        LiteAudioTrack.Music => SettingsSO.Settings.MutedMusicVolume,
                        LiteAudioTrack.Sfx => SettingsSO.Settings.MutedSfxVolume,
                        LiteAudioTrack.Ambient => SettingsSO.Settings.MutedAmbientVolume,
                        LiteAudioTrack.UI => SettingsSO.Settings.MutedUIVolume,
                        _ => 0f
                    };
                    SettingsSO.TargetMixer?.SetFloat(param, savedVol);
                    switch (track)
                    {
                        case LiteAudioTrack.Master: SettingsSO.Settings.MasterOn = true; break;
                        case LiteAudioTrack.Music: SettingsSO.Settings.MusicOn = true; break;
                        case LiteAudioTrack.Sfx: SettingsSO.Settings.SfxOn = true; break;
                        case LiteAudioTrack.Ambient: SettingsSO.Settings.AmbientOn = true; break;
                        case LiteAudioTrack.UI: SettingsSO.Settings.UIOn = true; break;
                    }
                    break;

                case AudioTrackEventType.SetVolume:
                    SettingsSO.SetTrackVolume(track, volume);
                    break;

                case AudioTrackEventType.Pause:
                    foreach (var sound in _sounds)
                        if (sound.Track == track) sound.Source?.Pause();
                    break;

                case AudioTrackEventType.Play:
                    foreach (var sound in _sounds)
                        if (sound.Track == track) sound.Source?.Play();
                    break;

                case AudioTrackEventType.Stop:
                    foreach (var sound in _sounds)
                        if (sound.Track == track) sound.Source?.Stop();
                    break;

                case AudioTrackEventType.Free:
                    foreach (var sound in _sounds)
                        if (sound.Track == track) FreeSound(sound.Source);
                    break;
            }

            if (SettingsSO.Settings.AutoSave && eventType != AudioTrackEventType.Pause && eventType != AudioTrackEventType.Play)
            {
                SettingsSO.SaveSettings();
            }
        }

        public bool IsMuted(LiteAudioTrack track)
        {
            if (SettingsSO == null) return false;
            return track switch
            {
                LiteAudioTrack.Master => !SettingsSO.Settings.MasterOn,
                LiteAudioTrack.Music => !SettingsSO.Settings.MusicOn,
                LiteAudioTrack.Sfx => !SettingsSO.Settings.SfxOn,
                LiteAudioTrack.Ambient => !SettingsSO.Settings.AmbientOn,
                LiteAudioTrack.UI => !SettingsSO.Settings.UIOn,
                _ => false
            };
        }

        public float GetTrackVolume(LiteAudioTrack track)
        {
            if (SettingsSO == null) return 1f;
            return SettingsSO.GetTrackVolume(track);
        }

        #endregion

        #region Fade

        public void FadeSound(AudioSource source, float duration, float initialVolume, float finalVolume, AnimationCurve curve = null, bool freeAfterFade = false)
        {
            if (source == null) return;
            
            StopFadeSound(source);
            
            IEasingCoroutine coroutine = EasingManager.DoFloat(initialVolume, finalVolume, duration, (volume) =>
            {
                if (source != null) source.volume = volume;
            });
            
            if (freeAfterFade)
            {
                coroutine.SetOnFinish(() => FreeSound(source));
            }
            
            _fadeCoroutines[source] = coroutine;
        }

        public void FadeTrack(LiteAudioTrack track, float duration, float initialVolume, float finalVolume, AnimationCurve curve = null)
        {
            StopFadeTrack(track);
            
            _fadeTrackCoroutines[track] = EasingManager.DoFloat(initialVolume, finalVolume, duration, (volume) =>
            {
                SettingsSO?.SetTrackVolume(track, volume);
            });
        }

        public void StopFadeSound(AudioSource source)
        {
            if (source == null) return;
            if (_fadeCoroutines.TryGetValue(source, out var coroutine))
            {
                coroutine.StopIfExists();
                _fadeCoroutines.Remove(source);
            }
        }

        public void StopFadeTrack(LiteAudioTrack track)
        {
            if (_fadeTrackCoroutines.TryGetValue(track, out var coroutine))
            {
                coroutine.StopIfExists();
                _fadeTrackCoroutines.Remove(track);
            }
        }

        #endregion

        #region AllSounds

        public void PauseAllSounds()
        {
            foreach (var sound in _sounds)
                sound.Source?.Pause();
        }

        public void ResumeAllSounds()
        {
            foreach (var sound in _sounds)
                sound.Source?.Play();
        }

        public void StopAllSounds()
        {
            foreach (var sound in _sounds)
                sound.Source?.Stop();
        }

        public void FreeAllSounds()
        {
            foreach (var sound in _sounds)
                if (sound.Source != null) FreeSound(sound.Source);
            _sounds.Clear();
            _soundIndexMap.Clear();
            _clipIndexMap.Clear();
        }

        public void FreeAllSoundsButPersistent()
        {
            for (int i = _sounds.Count - 1; i >= 0; i--)
            {
                if (!_sounds[i].Persistent && _sounds[i].Source != null)
                {
                    RemoveFromIndexMaps(i, _sounds[i]);
                    FreeSound(_sounds[i].Source);
                    _sounds.RemoveAt(i);
                }
            }
        }

        public void MuteAllTracks(bool mute = true)
        {
            foreach (var sound in _sounds)
                if (sound.Source != null) sound.Source.mute = mute;
        }

        #endregion

        #region Find

        public AudioSource FindByID(int id)
        {
            if (id == 0 || !_soundIndexMap.TryGetValue(id, out var index) || index >= _sounds.Count)
                return null;
                
            return _sounds[index].Source;
        }

        public AudioSource FindByClip(AudioClip clip)
        {
            if (clip == null || !_clipIndexMap.TryGetValue(clip, out var indices) || indices.Count == 0)
                return null;
            
            int lastIndex = indices[indices.Count - 1];
            if (lastIndex < _sounds.Count && _sounds[lastIndex].Source != null && _sounds[lastIndex].Source.clip == clip)
                return _sounds[lastIndex].Source;
                
            for (int i = indices.Count - 1; i >= 0; i--)
            {
                int idx = indices[i];
                if (idx < _sounds.Count && _sounds[idx].Source != null && _sounds[idx].Source.clip == clip)
                    return _sounds[idx].Source;
            }
            
            return null;
        }

        public List<AudioSound> GetSoundsPlaying(LiteAudioTrack track)
        {
            var result = new List<AudioSound>();
            foreach (var sound in _sounds)
                if (sound.Track == track && sound.Source != null && sound.Source.isPlaying)
                    result.Add(sound);
            return result;
        }

        public bool HasSoundsPlaying(LiteAudioTrack track)
        {
            foreach (var sound in _sounds)
                if (sound.Track == track && sound.Source != null && sound.Source.isPlaying)
                    return true;
            return false;
        }

        #endregion

        #region Coroutines

        private IEnumerator<WaitForSecondsRealtime> MuteTrackCoroutine(LiteAudioTrack track, bool mute, float delay)
        {
            if (delay > 0) yield return new WaitForSecondsRealtime(delay);
            foreach (var sound in _sounds)
                if (sound.Track == track && sound.Source != null) sound.Source.mute = mute;
        }

        private IEnumerator<WaitForSecondsRealtime> UnmuteTrackDelayed(LiteAudioTrack track, float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            UnmuteTrack(track);
        }

        private IEnumerator<WaitForSecondsRealtime> UnmuteAllTracksDelayed(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            MuteAllTracks(false);
        }

        #endregion

        #region Events

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            FreeAllSoundsButPersistent();
        }

        private void OnEnable()
        {
            AudioEventManager.Register<AudioEvent>(OnAudioEvent);
            AudioEventManager.Register<AudioTrackEvent>(OnTrackEvent);
            AudioEventManager.Register<AudioSoundEvent>(OnSoundEvent);
            AudioEventManager.Register<AudioPlayEvent>(OnPlayEvent);
            AudioSfxEvent.Register(OnSfxEvent);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private void OnDisable()
        {
            AudioEventManager.Unregister<AudioEvent>(OnAudioEvent);
            AudioEventManager.Unregister<AudioTrackEvent>(OnTrackEvent);
            AudioEventManager.Unregister<AudioSoundEvent>(OnSoundEvent);
            AudioEventManager.Unregister<AudioPlayEvent>(OnPlayEvent);
            AudioSfxEvent.Unregister(OnSfxEvent);
            SceneManager.sceneLoaded -= OnSceneLoaded;
        }

        private void OnAudioEvent(AudioEvent e)
        {
            switch (e.Type)
            {
                case AudioEventType.SaveSettings: SettingsSO?.SaveSettings(); break;
                case AudioEventType.LoadSettings: SettingsSO?.LoadSettings(); break;
                case AudioEventType.ResetSettings: SettingsSO?.ResetSettings(); break;
            }
        }

        private void OnTrackEvent(AudioTrackEvent e)
        {
            switch (e.EventType)
            {
                case AudioTrackEventType.Mute: MuteTrack(e.Track, true); break;
                case AudioTrackEventType.Unmute: UnmuteTrack(e.Track); break;
                case AudioTrackEventType.SetVolume: SetTrackVolume(e.Track, e.Volume); break;
                case AudioTrackEventType.Pause: PauseTrack(e.Track); break;
                case AudioTrackEventType.Play: PlayTrack(e.Track); break;
                case AudioTrackEventType.Stop: StopTrack(e.Track); break;
                case AudioTrackEventType.Free: FreeTrack(e.Track); break;
            }
        }

        private void OnSoundEvent(AudioSoundEvent e)
        {
            var source = e.TargetSource ?? FindByID(e.SoundID);
            if (source == null) return;

            switch (e.EventType)
            {
                case AudioSoundEventType.Pause: PauseSound(source); break;
                case AudioSoundEventType.Resume: ResumeSound(source); break;
                case AudioSoundEventType.Stop: StopSound(source); break;
                case AudioSoundEventType.Free: FreeSound(source); break;
            }
        }

        private void OnPlayEvent(AudioPlayEvent e)
        {
            PlaySound(e.Clip, e.Options);
        }

        private void OnSfxEvent(AudioClip clip, AudioMixerGroup group, float volume, float pitch, int priority)
        {
            var options = LiteAudioPlayOptions.Sfx;
            options.AudioGroup = group;
            options.Volume = volume;
            options.Pitch = pitch;
            options.Priority = priority;
            PlaySound(clip, options);
        }

        #endregion

        #region Convenience Methods

        public void MuteMusic() => MuteTrack(LiteAudioTrack.Music);
        public void UnmuteMusic() => UnmuteTrack(LiteAudioTrack.Music);
        public void MuteSfx() => MuteTrack(LiteAudioTrack.Sfx);
        public void UnmuteSfx() => UnmuteTrack(LiteAudioTrack.Sfx);
        public void MuteAmbient() => MuteTrack(LiteAudioTrack.Ambient);
        public void UnmuteAmbient() => UnmuteTrack(LiteAudioTrack.Ambient);
        public void MuteUI() => MuteTrack(LiteAudioTrack.UI);
        public void UnmuteUI() => UnmuteTrack(LiteAudioTrack.UI);
        public void MuteMaster() => MuteTrack(LiteAudioTrack.Master);
        public void UnmuteMaster() => UnmuteTrack(LiteAudioTrack.Master);

        public void SetVolumeMusic(float v) => SetTrackVolume(LiteAudioTrack.Music, v);
        public void SetVolumeSfx(float v) => SetTrackVolume(LiteAudioTrack.Sfx, v);
        public void SetVolumeAmbient(float v) => SetTrackVolume(LiteAudioTrack.Ambient, v);
        public void SetVolumeUI(float v) => SetTrackVolume(LiteAudioTrack.UI, v);
        public void SetVolumeMaster(float v) => SetTrackVolume(LiteAudioTrack.Master, v);

        #endregion
    }
}
