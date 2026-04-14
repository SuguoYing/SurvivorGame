using System;
using UnityEngine;

namespace ToolKit.AudioFramework
{
    [Serializable]
    public struct AudioSound
    {
        public int ID;
        public LiteAudioTrack Track;
        public AudioSource Source;
        public bool Persistent;
        public float PlaybackTime;
        public float PlaybackDuration;
    }
}
