using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

namespace ToolKit.AudioFramework
{
    public enum AudioEventType
    {
        SaveSettings,
        LoadSettings,
        ResetSettings,
        SettingsLoaded
    }

    public enum AudioTrackEventType
    {
        Mute,
        Unmute,
        SetVolume,
        Play,
        Pause,
        Stop,
        Free
    }

    public enum AudioSoundEventType
    {
        Pause,
        Resume,
        Stop,
        Free
    }

    public struct AudioEvent
    {
        public AudioEventType Type;

        private static AudioEvent _event;

        public AudioEvent(AudioEventType type)
        {
            Type = type;
        }

        public static void Trigger(AudioEventType type)
        {
            _event.Type = type;
            AudioEventManager.Trigger(_event);
        }
    }

    public struct AudioTrackEvent
    {
        public AudioTrackEventType EventType;
        public LiteAudioTrack Track;
        public float Volume;

        private static AudioTrackEvent _event;

        public AudioTrackEvent(AudioTrackEventType eventType, LiteAudioTrack track, float volume = 1f)
        {
            EventType = eventType;
            Track = track;
            Volume = volume;
        }

        public static void Trigger(AudioTrackEventType eventType, LiteAudioTrack track, float volume = 1f)
        {
            _event.EventType = eventType;
            _event.Track = track;
            _event.Volume = volume;
            AudioEventManager.Trigger(_event);
        }
    }

    public struct AudioSoundEvent
    {
        public AudioSoundEventType EventType;
        public AudioSource TargetSource;
        public int SoundID;

        private static AudioSoundEvent _event;

        public static void Trigger(AudioSoundEventType eventType, AudioSource source = null, int id = 0)
        {
            _event.EventType = eventType;
            _event.TargetSource = source;
            _event.SoundID = id;
            AudioEventManager.Trigger(_event);
        }
    }

    public struct AudioPlayEvent
    {
        public AudioClip Clip;
        public LiteAudioPlayOptions Options;

        private static AudioPlayEvent _event;

        public static void Trigger(AudioClip clip, LiteAudioPlayOptions options)
        {
            _event.Clip = clip;
            _event.Options = options;
            AudioEventManager.Trigger(_event);
        }
    }

    public struct AudioSfxEvent
    {
        private static event Action<AudioClip, AudioMixerGroup, float, float, int> OnEvent;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Init() { OnEvent = null; }

        public static void Register(Action<AudioClip, AudioMixerGroup, float, float, int> callback) => OnEvent += callback;
        public static void Unregister(Action<AudioClip, AudioMixerGroup, float, float, int> callback) => OnEvent -= callback;

        public static void Trigger(AudioClip clip, AudioMixerGroup group = null, float volume = 1f, float pitch = 1f, int priority = 128)
        {
            OnEvent?.Invoke(clip, group, volume, pitch, priority);
        }
    }

    public static class AudioEventManager
    {
        private static event Action<object> _onEvent;
        private static readonly Dictionary<Delegate, Action<object>> _wrappers = new();

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Init()
        {
            _onEvent = null;
            _wrappers.Clear();
        }

        public static void Register<T>(Action<T> callback) where T : struct
        {
            void Wrapper(object obj)
            {
                if (obj is T t) callback(t);
            }
            _wrappers[callback] = Wrapper;
            _onEvent += Wrapper;
        }

        public static void Unregister<T>(Action<T> callback) where T : struct
        {
            if (_wrappers.TryGetValue(callback, out var wrapper))
            {
                _onEvent -= wrapper;
                _wrappers.Remove(callback);
            }
        }
        public static void Trigger<T>(T eventData) where T : struct
        {
            _onEvent?.Invoke(eventData);
        }
    }
}
