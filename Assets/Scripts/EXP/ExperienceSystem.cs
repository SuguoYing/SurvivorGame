using ToolKit.Easing; 
using System.Collections;
using ToolKit.EventSystem;
using ToolKit.Singleton;
using UnityEngine; 
using UnityEngine.Events; 
 
namespace SurvivorGame 
{ 
   public class ExperienceSystem : MonoSingleton<ExperienceSystem> 
   { 
       [Header("Experience Data")] 
       [SerializeField] ExperienceData experienceData; 
       [SerializeField] UIExpProgressBar experienceUI; 
 
       private static readonly int LEVEL_UP_HASH = "Level Up".GetHashCode(); 
 
       public float XP { get; private set; } 
       public float TargetXP { get; private set; } 
       public int Level { get; private set; } 
 
       public event UnityAction<int> onXpLevelChanged; 
 
       StageSave stageSave; 
 
       public void Init(PresetData testingPreset) 
       { 
           stageSave = GameController.SaveManager.GetSave<StageSave>("Stage"); 
 
           XP = 0; 
           Level = 0; 
           if(testingPreset != null) 
           { 
               Level = testingPreset.XPLevel; 
           } else if(!stageSave.ResetStageData) 
           { 
               Level = stageSave.XPLEVEL; 
               XP = stageSave.XP; 
           } else 
           { 
               stageSave.XPLEVEL = 0; 
               stageSave.XP = 0; 
           } 
 
           TargetXP = experienceData.GetXP(Level); 
           EasingManager.DoNextFrame().SetOnFinish(() => experienceUI.SetProgress(XP / TargetXP)); 
           experienceUI.SetLevelText(Level + 1); 
       } 
 
       public void AddXP(float xp) 
       { 
           XP += xp * PlayerController.Player.XPMultiplier; 
           stageSave.XP = XP; 
           if (XP >= TargetXP) 
           { 
               var nextTarget = experienceData.GetXP(Level + 1); 
 
               if(XP >= TargetXP + nextTarget) 
               { 
                   StartCoroutine(IncreaseLevelCoroutine()); 
               } else 
               { 
                   IncreaseLevel(); 
               } 
           } 
 
           experienceUI.SetProgress(XP / TargetXP); 
       } 
 
       private IEnumerator IncreaseLevelCoroutine() 
       { 
           while(XP >= TargetXP) 
           { 
               IncreaseLevel(); 
 
               // We are allowing abilities manager to set timescale to zero and show the abilities panel for each upgrade 
               yield return new WaitForSeconds(0.001f); 
           } 
 
           experienceUI.SetProgress(XP / TargetXP); 
       } 
 
       private void IncreaseLevel() 
       { 
           Level++; 
           XP -= TargetXP; 
 
           stageSave.XPLEVEL = Level; 
           stageSave.XP = XP; 
 
           TargetXP = experienceData.GetXP(Level); 
 
           experienceUI.SetLevelText(Level + 1); 
 
           GameController.AudioManager.PlaySound(LEVEL_UP_HASH); 
           EventManager.Instance.Publish<ExpLevelChangedEvent>(new ExpLevelChangedEvent(Level));
           onXpLevelChanged?.Invoke(Level); 
       } 
   } 
} 

 