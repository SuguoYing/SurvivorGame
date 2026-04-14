using System;
using UnityEngine;
using UnityEngine.Audio;

namespace ToolKit.AudioFramework
{
    [Serializable]
    public struct LiteAudioPlayOptions
    {
        public LiteAudioTrack Track;
        public AudioMixerGroup AudioGroup;

        public bool Loop;
        [Range(0f, 2f)] public float Volume;
        [Range(-3f, 3f)] public float Pitch;
        public int ID;

        public bool Fade;
        public float FadeInitialVolume;
        public float FadeDuration;
        public AnimationCurve FadeCurve;

        public bool Persistent;
        public AudioSource RecycleSource;

        public float PlaybackTime;
        public float PlaybackDuration;

        [Range(-1f, 1f)] public float PanStereo;
        [Range(0f, 1f)] public float SpatialBlend;
        public Transform AttachToTransform;

        public bool SoloTrack;
        public bool SoloAllTracks;
        public bool AutoUnSoloOnEnd;

        public bool BypassEffects;
        public bool BypassListenerEffects;
        public bool BypassReverbZones;
        [Range(0, 256)] public int Priority;
        [Range(0f, 1.1f)] public float ReverbZoneMix;

        [Range(0f, 5f)] public float DopplerLevel;
        public Vector3 Location;
        [Range(0, 360)] public int Spread;
        public AudioRolloffMode RolloffMode;
        public float MinDistance;
        public float MaxDistance;
        public bool DoNotAutoRecycleIfNotDonePlaying;

        public static LiteAudioPlayOptions Default
        {
            get
            {
                return new LiteAudioPlayOptions
                {
                    Track = LiteAudioTrack.Sfx,
                    Location = Vector3.zero,
                    Loop = false,
                    Volume = 1f,
                    ID = 0,
                    Fade = false,
                    FadeInitialVolume = 0f,
                    FadeDuration = 1f,
                    FadeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1),
                    Persistent = false,
                    RecycleSource = null,
                    AudioGroup = null,
                    Pitch = 1f,
                    PanStereo = 0f,
                    SpatialBlend = 0f,
                    SoloTrack = false,
                    SoloAllTracks = false,
                    AutoUnSoloOnEnd = false,
                    BypassEffects = false,
                    BypassListenerEffects = false,
                    BypassReverbZones = false,
                    Priority = 128,
                    ReverbZoneMix = 1f,
                    DopplerLevel = 1f,
                    Spread = 0,
                    RolloffMode = AudioRolloffMode.Logarithmic,
                    MinDistance = 1f,
                    MaxDistance = 500f,
                    DoNotAutoRecycleIfNotDonePlaying = true
                };
            }
        }

        public static LiteAudioPlayOptions Music => new LiteAudioPlayOptions
        {
            Track = LiteAudioTrack.Music,
            Loop = true,
            Volume = 1f,
            Fade = true,
            FadeDuration = 1f,
            FadeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1)
        };

        public static LiteAudioPlayOptions Sfx => new LiteAudioPlayOptions
        {
            Track = LiteAudioTrack.Sfx,
            Loop = false,
            Volume = 1f
        };

        public static LiteAudioPlayOptions Ambient => new LiteAudioPlayOptions
        {
            Track = LiteAudioTrack.Ambient,
            Loop = true,
            Volume = 0.8f,
            SpatialBlend = 1f,
            Fade = true,
            FadeDuration = 2f,
            FadeCurve = AnimationCurve.EaseInOut(0, 0, 1, 1)
        };

        public static LiteAudioPlayOptions UI => new LiteAudioPlayOptions
        {
            Track = LiteAudioTrack.UI,
            Loop = false,
            Volume = 1f
        };

        public static LiteAudioPlayOptions Sfx3D(Vector3 position)
        {
            var options = Default;
            options.Track = LiteAudioTrack.Sfx;
            options.Location = position;
            options.SpatialBlend = 1f;
            return options;
        }

        public static LiteAudioPlayOptions Ambient3D(Vector3 position)
        {
            var options = Ambient;
            options.Location = position;
            return options;
        }
    }
}
