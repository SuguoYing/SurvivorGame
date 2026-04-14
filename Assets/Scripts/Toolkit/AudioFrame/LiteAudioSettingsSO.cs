using System;
using UnityEngine;
using UnityEngine.Audio;
using SurvivorGame;

namespace ToolKit.AudioFramework
{
    [CreateAssetMenu(menuName = "LiteFramework/Audio/AudioSettings")]
    public class LiteAudioSettingsSO : ScriptableObject
    {
        public AudioMixer TargetMixer;
        public AudioMixerGroup MasterGroup;
        public AudioMixerGroup MusicGroup;
        public AudioMixerGroup SfxGroup;
        public AudioMixerGroup AmbientGroup;
        public AudioMixerGroup UIGroup;
        public float MixerMultiplier = 20f;

        public LiteAudioSettings Settings = new LiteAudioSettings();

        private const string SaveKey = "LiteAudio";

        public AudioMixerGroup GetMixerGroup(LiteAudioTrack track)
        {
            return track switch
            {
                LiteAudioTrack.Master => MasterGroup,
                LiteAudioTrack.Music => MusicGroup,
                LiteAudioTrack.Sfx => SfxGroup,
                LiteAudioTrack.Ambient => AmbientGroup,
                LiteAudioTrack.UI => UIGroup,
                _ => MasterGroup
            };
        }

        public string GetVolumeParam(LiteAudioTrack track)
        {
            return track switch
            {
                LiteAudioTrack.Master => Settings.MasterVolumeParam,
                LiteAudioTrack.Music => Settings.MusicVolumeParam,
                LiteAudioTrack.Sfx => Settings.SfxVolumeParam,
                LiteAudioTrack.Ambient => Settings.AmbientVolumeParam,
                LiteAudioTrack.UI => Settings.UIVolumeParam,
                _ => Settings.MasterVolumeParam
            };
        }

        public void SetTrackVolume(LiteAudioTrack track, float volume)
        {
            if (volume <= 0f) volume = LiteAudioSettings.MinimalVolume;

            var param = GetVolumeParam(track);
            TargetMixer?.SetFloat(param, NormalizedToMixer(volume));

            switch (track)
            {
                case LiteAudioTrack.Master: Settings.MasterVolume = volume; break;
                case LiteAudioTrack.Music: Settings.MusicVolume = volume; break;
                case LiteAudioTrack.Sfx: Settings.SfxVolume = volume; break;
                case LiteAudioTrack.Ambient: Settings.AmbientVolume = volume; break;
                case LiteAudioTrack.UI: Settings.UIVolume = volume; break;
            }

            if (Settings.AutoSave) SaveSettings();
        }

        public float GetTrackVolume(LiteAudioTrack track)
        {
            var param = GetVolumeParam(track);
            if (TargetMixer != null && TargetMixer.GetFloat(param, out var volume))
            {
                return MixerToNormalized(volume);
            }
            return 1f;
        }

        public void ApplyTrackVolumes()
        {
            if (TargetMixer == null) return;

            TargetMixer.SetFloat(Settings.MasterVolumeParam, NormalizedToMixer(Settings.MasterVolume));
            TargetMixer.SetFloat(Settings.MusicVolumeParam, NormalizedToMixer(Settings.MusicVolume));
            TargetMixer.SetFloat(Settings.SfxVolumeParam, NormalizedToMixer(Settings.SfxVolume));
            TargetMixer.SetFloat(Settings.AmbientVolumeParam, NormalizedToMixer(Settings.AmbientVolume));
            TargetMixer.SetFloat(Settings.UIVolumeParam, NormalizedToMixer(Settings.UIVolume));

            if (!Settings.MasterOn) TargetMixer.SetFloat(Settings.MasterVolumeParam, -80f);
            if (!Settings.MusicOn) TargetMixer.SetFloat(Settings.MusicVolumeParam, -80f);
            if (!Settings.SfxOn) TargetMixer.SetFloat(Settings.SfxVolumeParam, -80f);
            if (!Settings.AmbientOn) TargetMixer.SetFloat(Settings.AmbientVolumeParam, -80f);
            if (!Settings.UIOn) TargetMixer.SetFloat(Settings.UIVolumeParam, -80f);
        }

        public float NormalizedToMixer(float normalized)
        {
            return Mathf.Log10(normalized) * MixerMultiplier;
        }

        public float MixerToNormalized(float mixer)
        {
            return (float)Math.Pow(10, mixer / MixerMultiplier);
        }

        public void SaveSettings()
        {
            var save = GameController.SaveManager.GetSave<LiteAudioSave>(SaveKey);
            save.MasterVolume = Settings.MasterVolume;
            save.MasterOn = Settings.MasterOn;
            save.MusicVolume = Settings.MusicVolume;
            save.MusicOn = Settings.MusicOn;
            save.SfxVolume = Settings.SfxVolume;
            save.SfxOn = Settings.SfxOn;
            save.AmbientVolume = Settings.AmbientVolume;
            save.AmbientOn = Settings.AmbientOn;
            save.UIVolume = Settings.UIVolume;
            save.UIOn = Settings.UIOn;
        }

        public void LoadSettings()
        {
            var save = GameController.SaveManager.GetSave<LiteAudioSave>(SaveKey);
            Settings.MasterVolume = save.MasterVolume;
            Settings.MasterOn = save.MasterOn;
            Settings.MusicVolume = save.MusicVolume;
            Settings.MusicOn = save.MusicOn;
            Settings.SfxVolume = save.SfxVolume;
            Settings.SfxOn = save.SfxOn;
            Settings.AmbientVolume = save.AmbientVolume;
            Settings.AmbientOn = save.AmbientOn;
            Settings.UIVolume = save.UIVolume;
            Settings.UIOn = save.UIOn;
            ApplyTrackVolumes();
        }

        public void ResetSettings()
        {
            var save = GameController.SaveManager.GetSave<LiteAudioSave>(SaveKey);
            save.MasterVolume = LiteAudioSettings.DefaultVolume;
            save.MasterOn = true;
            save.MusicVolume = LiteAudioSettings.DefaultVolume;
            save.MusicOn = true;
            save.SfxVolume = LiteAudioSettings.DefaultVolume;
            save.SfxOn = true;
            save.AmbientVolume = LiteAudioSettings.DefaultVolume;
            save.AmbientOn = true;
            save.UIVolume = LiteAudioSettings.DefaultVolume;
            save.UIOn = true;
            LoadSettings();
        }
    }
}