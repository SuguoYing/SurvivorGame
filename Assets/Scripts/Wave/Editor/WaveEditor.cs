
using System;
using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.Timeline;

namespace SurvivorGame
{
    [CustomTimelineEditor(typeof(WaveAsset))]
    public class WaveEditor : ClipEditor
    {
        public override ClipDrawOptions GetClipOptions(TimelineClip clip)
        {
            var clipOptions = base.GetClipOptions(clip);

            if(clip.asset is BurstWaveAsset)
            {
                clipOptions.highlightColor = TrackHelper.Burst;
                clip.displayName = "Burst";
            } 
            else if (clip.asset is ContinuousWaveAsset)
            {
                clipOptions.highlightColor = TrackHelper.Continuous;
                clip.displayName = "Continuous";
            } 
            else if (clip.asset is MaintainWaveAsset)
            {
                clipOptions.highlightColor = TrackHelper.Maintain;
                clip.displayName = "Maintain";
            }

            var fromTo = $"{Math.Round(clip.start, 2)}s - {Math.Round(clip.end, 2)}s";
            clipOptions.tooltip = fromTo;

            return clipOptions;
        }
    }
}