using System;
using UnityEngine;
using UnityEngine.Audio;

namespace ToolKit.AudioFramework
{
    [Serializable]
    public class LiteAudioSettings
    {
        public const float MinimalVolume = 0.0001f;
        public const float MaxVolume = 10f;
        public const float DefaultVolume = 1f;

        public string MasterVolumeParam = "MasterVolume";
        public string MusicVolumeParam = "MusicVolume";
        public string SfxVolumeParam = "SfxVolume";
        public string AmbientVolumeParam = "AmbientVolume";
        public string UIVolumeParam = "UIVolume";

        [Range(MinimalVolume, MaxVolume)] public float MasterVolume = DefaultVolume;
        public bool MasterOn = true;
        public float MutedMasterVolume;

        [Range(MinimalVolume, MaxVolume)] public float MusicVolume = DefaultVolume;
        public bool MusicOn = true;
        public float MutedMusicVolume;

        [Range(MinimalVolume, MaxVolume)] public float SfxVolume = DefaultVolume;
        public bool SfxOn = true;
        public float MutedSfxVolume;

        [Range(MinimalVolume, MaxVolume)] public float AmbientVolume = DefaultVolume;
        public bool AmbientOn = true;
        public float MutedAmbientVolume;

        [Range(MinimalVolume, MaxVolume)] public float UIVolume = DefaultVolume;
        public bool UIOn = true;
        public float MutedUIVolume;

        public bool AutoLoad = true;
        public bool AutoSave = false;
    }


}
