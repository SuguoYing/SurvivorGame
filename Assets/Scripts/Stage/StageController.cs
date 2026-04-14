using System;
using ToolKit.Pool;
using SurvivorGame.Abilities;
using ToolKit.EventSystem;
using ToolKit.Extensions;
using UnityEngine;
using UnityEngine.Playables;
using Toolkit.UIFramework;
using System.Collections.Generic;
using ToolKit.Singleton;

namespace SurvivorGame
{
    public class StageController : MonoSingleton<StageController>
    {

        [Header("关卡场景")]
        [SerializeField] private StagesDatabase database;
        [SerializeField] private PlayableDirector director;
        [SerializeField] private PoolsManager poolsManager;
        
        [Header("关卡系统")]
        [SerializeField] private EnemiesSpawnerSystem spawnerSystem;
        [SerializeField] private GroundSystem fieldManager;
        [SerializeField] private ExperienceSystem experienceSystem;
        [SerializeField] private DropSystem dropSystem;
        [SerializeField] private AbilityManager abilityManager;
        [SerializeField] private CameraManager cameraManager;

        public static EnemiesSpawnerSystem EnemiesSpawnerSystem => Instance.spawnerSystem;
        public static ExperienceSystem ExperienceSystem => Instance.experienceSystem;
        public static AbilityManager AbilityManager => Instance.abilityManager;
        public static GroundSystem FieldManager => Instance.fieldManager;
        public static PlayableDirector Director => Instance.director;
        public static PoolsManager PoolsManager => Instance.poolsManager;
        public static WorldSpaceTextPanel WorldSpaceTextPanel => Instance.GetWorldSpaceTextPanel;
        public static CameraManager CameraController => Instance.cameraManager;
        public static DropSystem DropSystem => Instance.dropSystem;

        [Header("UI 控制")]
        [SerializeField] private WorldSpaceTextPanel worldSpaceTextPanel;
        [SerializeField] private AbilitySelectPanel abilitySelectPanel;
        [SerializeField] private GameHudPanel gameHudPanel;
        [SerializeField] private ChestPanel chestWindow;

        [Header("Testing")]
        [SerializeField] PresetData testingPreset;

        public WorldSpaceTextPanel GetWorldSpaceTextPanel
        {
            get
            {
                if(worldSpaceTextPanel == null)
                {
                    worldSpaceTextPanel = UIManager.Instance.GetSceneUI<WorldSpaceTextPanel>();
                }
                return worldSpaceTextPanel;
            }
        }
        public AbilitySelectPanel GetAbilitySelectPanel
        {
            get
            {
                if(abilitySelectPanel == null)
                {
                    abilitySelectPanel = UIManager.Instance.GetSceneUI<AbilitySelectPanel>();
                }
                return abilitySelectPanel;
            }
        }

        public GameHudPanel GetGameHudPanel
        {
            get
            {
                if(gameHudPanel == null)
                {
                    gameHudPanel = UIManager.Instance.GetSceneUI<GameHudPanel>();
                }
                return gameHudPanel;
            }
        }

        public ChestPanel GetChestPanel
        {
            get
            {
                if(chestWindow == null)
                {
                    chestWindow = UIManager.Instance.GetSceneUI<ChestPanel>();
                }
                return chestWindow;
            }
        }
        public static StageData Stage { get; private set; }

        private StageSave stageSave;

        protected override void Awake()
        {
            base.Awake();
            stageSave = GameController.SaveManager.GetSave<StageSave>("Stage");
        }

        private void OnEnable()
        {
            EventManager.Instance.Subscribe<DirectorStoppedEvent>(OnStageDirectorStoppedHandler);
            EventManager.Instance.Subscribe<PlayerDiedEvent>(OnPlayerDiedHandler);
            EventManager.Instance.Subscribe<AbilitySelectEvent>(OnAbilitySelectEventHandler);
            director.paused += DirectorTimelinePaused;
            director.played += DirectorTimelinePlayed;
            director.stopped += DirectorTimelineStopped;
        }



        private void OnDisable()
        {
            EventManager.Instance.Unsubscribe<DirectorStoppedEvent>(OnStageDirectorStoppedHandler);
            EventManager.Instance.Unsubscribe<PlayerDiedEvent>(OnPlayerDiedHandler);
            EventManager.Instance.Unsubscribe<AbilitySelectEvent>(OnAbilitySelectEventHandler);
            director.paused -= DirectorTimelinePaused;
            director.played -= DirectorTimelinePlayed;
            director.stopped -= DirectorTimelineStopped;
        }
        private void Start()
        {
            InitServices();
            AddEvents();
            InitDirector();
            
            EventManager.Instance.Publish(new StageDirectorPlayEvent(director));

            if (Stage.UseCustomMusic)
            {
                GameController.ChangeMusic(Stage.MusicName);
            }
        }
        private void InitServices()
        {
            Stage = database.GetStage(stageSave.SelectedStageId);

            director.playableAsset = Stage.timeline;

            spawnerSystem.Init(director);
            experienceSystem.Init(testingPreset);
            dropSystem.Init();
            fieldManager.Init(Stage, director);
            abilityManager.Init(testingPreset, PlayerController.Player.Data);
            cameraManager.Init();
        }

        private void InitDirector()
        {
            if (testingPreset != null) 
            {
                director.time = testingPreset.StartTime; 
            } 
            else
            {
                //处理Timeline时间，确保不跳过boss
                var time = stageSave.Time;
                var bossClips = director.GetClips<BossTrack, BossAsset>();

                for(int i = 0; i < bossClips.Count; i++)
                {
                    var bossClip = bossClips[i];

                    if(time >= bossClip.start && time <= bossClip.end)
                    {
                        time = (float) bossClip.start;
                        break;
                    }
                }

                director.time = time;
            }

            director.Play();
        }
        private void DirectorTimelinePlayed(PlayableDirector obj)
        {
            EventManager.Instance.Publish<DirectorPlayedEvent>(new DirectorPlayedEvent(obj));
        }

        private void DirectorTimelinePaused(PlayableDirector obj)
        {
            EventManager.Instance.Publish<DirectorPausedEvent>(new DirectorPausedEvent(obj));
        }


        private void AddEvents()
        {
            director.stopped += DirectorTimelineStopped;
        }

        private void RemoveEvents()
        {
            director.stopped -= DirectorTimelineStopped;
        }
        private void DirectorTimelineStopped(PlayableDirector director)
        {
            EventManager.Instance.Publish<DirectorStoppedEvent>(new DirectorStoppedEvent());
            if (gameObject.activeSelf)
            {
                if (stageSave.MaxReachedStageId < stageSave.SelectedStageId + 1 && stageSave.SelectedStageId + 1 < database.StagesCount)
                {
                    stageSave.SetMaxReachedStageId(stageSave.SelectedStageId + 1);
                }

                stageSave.IsPlaying = false;
                GameController.SaveManager.Save(true);
                
                UIManager.Instance.Hide<GameHudPanel>();
                UIManager.Instance.Show<StageCompletePanel>();
                Time.timeScale = 0;
            }
        }

        public static void ResurrectPlayer()
        {
            EnemiesSpawnerSystem.DealDamageToAllEnemies(PlayerController.Player.Damage * 1000);

            UIManager.Instance.Show<GameHudPanel>();
            PlayerController.Player.Revive();
            Time.timeScale = 1;
        }

        public static void ReturnToMainMenu()
        {
            GameController.Instance.LoadMainMenu();
        }

        private void OnPlayerDiedHandler(PlayerDiedEvent obj)
        {
            Time.timeScale = 0;
            //保存数据
            stageSave.IsPlaying = false;
            GameController.SaveManager.Save(true);
            
            UIManager.Instance.Hide<GameHudPanel>();
            UIManager.Instance.Show<StageFailedPanel>();
        }

        private void OnStageDirectorStoppedHandler(DirectorStoppedEvent obj)
        {
        }

        private void OnAbilitySelectEventHandler(AbilitySelectEvent obj)
        {
            ShowAbilitySelectWindow(obj.Abilities, obj.IsLevelUp);
        }
        public void ShowAbilitySelectWindow(List<AbilityData> abilities, bool isLevelUp)
        {
            GetAbilitySelectPanel.SetData(abilities);
            GetAbilitySelectPanel.SetIsLevelUp(isLevelUp);
            GetGameHudPanel.RefreshAbilities();
            UIManager.Instance.Show<AbilitySelectPanel>();
        }
    
        public void ShowChestWindow(int tierId, List<AbilityData> abilities, List<AbilityData> selectedAbilities)
        {
            GetChestPanel.CacheData(tierId, abilities, selectedAbilities);
            UIManager.Instance.Show<ChestPanel>(true);
        }
    }
}