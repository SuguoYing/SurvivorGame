using UnityEngine;
using UnityEngine.Audio;

namespace ToolKit.AudioFramework
{
    public class LiteAudioOptionsBuilder
    {
        private LiteAudioPlayOptions _options;

        public LiteAudioOptionsBuilder()
        {
            _options = LiteAudioPlayOptions.Default;
        }

        public LiteAudioOptionsBuilder(LiteAudioPlayOptions baseOptions)
        {
            _options = baseOptions;
        }

        public static LiteAudioOptionsBuilder Create() => new LiteAudioOptionsBuilder();
        
        public static LiteAudioOptionsBuilder From(LiteAudioPlayOptions baseOptions) => new LiteAudioOptionsBuilder(baseOptions);

        public LiteAudioOptionsBuilder WithTrack(LiteAudioTrack track)
        {
            _options.Track = track;
            return this;
        }

        public LiteAudioOptionsBuilder WithVolume(float volume)
        {
            _options.Volume = volume;
            return this;
        }

        public LiteAudioOptionsBuilder WithPitch(float pitch)
        {
            _options.Pitch = pitch;
            return this;
        }

        public LiteAudioOptionsBuilder WithLoop(bool loop)
        {
            _options.Loop = loop;
            return this;
        }

        public LiteAudioOptionsBuilder AtPosition(Vector3 position)
        {
            _options.Location = position;
            _options.SpatialBlend = 1f;
            return this;
        }

        public LiteAudioOptionsBuilder AttachedTo(Transform parent)
        {
            _options.AttachToTransform = parent;
            return this;
        }

        public LiteAudioOptionsBuilder WithFade(float duration, float initialVolume = 0f, AnimationCurve curve = null)
        {
            _options.Fade = true;
            _options.FadeDuration = duration;
            _options.FadeInitialVolume = initialVolume;
            if (curve != null) _options.FadeCurve = curve;
            return this;
        }

        public LiteAudioOptionsBuilder AsPersistent()
        {
            _options.Persistent = true;
            return this;
        }

        public LiteAudioOptionsBuilder WithID(int id)
        {
            _options.ID = id;
            return this;
        }

        public LiteAudioOptionsBuilder WithMixerGroup(AudioMixerGroup group)
        {
            _options.AudioGroup = group;
            return this;
        }

        public LiteAudioOptionsBuilder WithSpatialBlend(float spatialBlend)
        {
            _options.SpatialBlend = spatialBlend;
            return this;
        }

        public LiteAudioOptionsBuilder WithPanStereo(float panStereo)
        {
            _options.PanStereo = panStereo;
            return this;
        }

        public LiteAudioOptionsBuilder SoloTrack(bool autoUnSoloOnEnd = true)
        {
            _options.SoloTrack = true;
            _options.AutoUnSoloOnEnd = autoUnSoloOnEnd;
            return this;
        }

        public LiteAudioOptionsBuilder SoloAllTracks(bool autoUnSoloOnEnd = true)
        {
            _options.SoloAllTracks = true;
            _options.AutoUnSoloOnEnd = autoUnSoloOnEnd;
            return this;
        }

        public LiteAudioOptionsBuilder WithPriority(int priority)
        {
            _options.Priority = priority;
            return this;
        }

        public LiteAudioOptionsBuilder WithPlaybackTime(float time)
        {
            _options.PlaybackTime = time;
            return this;
        }

        public LiteAudioOptionsBuilder WithPlaybackDuration(float duration)
        {
            _options.PlaybackDuration = duration;
            return this;
        }

        public LiteAudioOptionsBuilder Recycle(AudioSource source)
        {
            _options.RecycleSource = source;
            return this;
        }

        public LiteAudioOptionsBuilder BypassEffects(bool bypass = true)
        {
            _options.BypassEffects = bypass;
            return this;
        }

        public LiteAudioOptionsBuilder BypassListenerEffects(bool bypass = true)
        {
            _options.BypassListenerEffects = bypass;
            return this;
        }

        public LiteAudioOptionsBuilder BypassReverbZones(bool bypass = true)
        {
            _options.BypassReverbZones = bypass;
            return this;
        }

        public LiteAudioOptionsBuilder With3DSettings(float minDistance = 1f, float maxDistance = 500f, 
            AudioRolloffMode rolloffMode = AudioRolloffMode.Logarithmic, int spread = 0)
        {
            _options.MinDistance = minDistance;
            _options.MaxDistance = maxDistance;
            _options.RolloffMode = rolloffMode;
            _options.Spread = spread;
            return this;
        }

        public LiteAudioPlayOptions Build() => _options;
        
        public static implicit operator LiteAudioPlayOptions(LiteAudioOptionsBuilder builder) => builder.Build();
    }
}
