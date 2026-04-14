using ToolKit.Save;
using UnityEngine;

namespace ToolKit.AudioFramework
{
    [System.Serializable]
    public class LiteAudioSave : ISave
    {
        [SerializeField] private float masterVolume = 1f;
        [SerializeField] private bool masterOn = true;
        [SerializeField] private float musicVolume = 1f;
        [SerializeField] private bool musicOn = true;
        [SerializeField] private float sfxVolume = 1f;
        [SerializeField] private bool sfxOn = true;
        [SerializeField] private float ambientVolume = 1f;
        [SerializeField] private bool ambientOn = true;
        [SerializeField] private float uiVolume = 1f;
        [SerializeField] private bool uiOn = true;

        public float MasterVolume { get => masterVolume; set => masterVolume = value; }
        public bool MasterOn { get => masterOn; set => masterOn = value; }
        public float MusicVolume { get => musicVolume; set => musicVolume = value; }
        public bool MusicOn { get => musicOn; set => musicOn = value; }
        public float SfxVolume { get => sfxVolume; set => sfxVolume = value; }
        public bool SfxOn { get => sfxOn; set => sfxOn = value; }
        public float AmbientVolume { get => ambientVolume; set => ambientVolume = value; }
        public bool AmbientOn { get => ambientOn; set => ambientOn = value; }
        public float UIVolume { get => uiVolume; set => uiVolume = value; }
        public bool UIOn { get => uiOn; set => uiOn = value; }

        public void Flush()
        {

        }
    }
}