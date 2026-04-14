using System.Collections.Generic;
using UnityEngine;
    using ToolKit.Easing;
    using ToolKit.EventSystem;
    using ToolKit.Extensions;
    using ToolKit.Singleton;

    namespace SurvivorGame.Abilities
{
    /// <summary>
    /// 能力管理器
    /// 管理游戏中所有能力的获取、升级和存档
    /// </summary>
    public class AbilityManager : MonoSingleton<AbilityManager>
    {
        [SerializeField] protected AbilitiesDatabase abilitiesDatabase;

        [Space]
        [SerializeField, Range(0, 1)] protected float chestChanceTier5;
        [SerializeField, Range(0, 1)] protected float chestChanceTier3;

        protected List<IAbilityBehavior> aquiredAbilities = new List<IAbilityBehavior>();
        protected List<AbilityType> removedAbilities = new List<AbilityType>();
        protected AbilitiesSave save;
        protected StageSave stageSave;

        /// <summary>
        /// 主动能力容量
        /// </summary>
        public int ActiveAbilitiesCapacity => abilitiesDatabase.ActiveAbilitiesCapacity;
        
        /// <summary>
        /// 被动能力容量
        /// </summary>
        public int PassiveAbilitiesCapacity => abilitiesDatabase.PassiveAbilitiesCapacity;

        /// <summary>
        /// 唤醒时初始化
        /// </summary>
        protected override void Awake()
        {
            base.Awake();
            save = GameController.SaveManager.GetSave<AbilitiesSave>("Abilities Save");
            save.Init();

            stageSave = GameController.SaveManager.GetSave<StageSave>("Stage");

            // 通常只有当玩家在不死的情况下关闭游戏后继续游戏时，数据才不会被重置
            if(stageSave.ResetStageData) save.Clear();
        }
        protected void OnDestroy()
        {
            EventManager.Instance.Unsubscribe<ExpLevelChangedEvent>(OnExpLevelChangedHandler);
        }
        /// <summary>
        /// 初始化能力管理器
        /// </summary>
        /// <param name="testingPreset">测试预设</param>
        /// <param name="characterData">角色数据</param>
        public virtual void Init(PresetData testingPreset, CharacterData characterData)
        {
            Debug.Log("<color=green>[AbilityManager] : 初始化能力管理器</color>");
            EventManager.Instance.Subscribe<ExpLevelChangedEvent>(OnExpLevelChangedHandler);

            if(testingPreset != null)
            {
                // 如果分配了测试预设，则从中加载初始能力

                for (int i = 0; testingPreset.Abilitiess.Count > i; i++)
                {
                    AbilityType type = testingPreset.Abilitiess[i].abilityType;

                    AbilityData data = abilitiesDatabase.GetAbility(type);
                    AddAbility(data, testingPreset.Abilitiess[i].level);
                }
            } else if (!stageSave.ResetStageData)
            {
                // 游戏在玩家不死的情况下退出后继续。从存档文件加载能力

                var savedAbilities = save.GetSavedAbilities();
                for(int i = 0; i < savedAbilities.Count; i++)
                {
                    AbilityType type = savedAbilities[i];

                    AbilityData data = abilitiesDatabase.GetAbility(type);
                    AddAbility(data, save.GetAbilityLevel(type));
                }

                // 如果存档文件中没有存储能力，则加载角色的初始能力或显示武器选择窗口（如果没有）

                if(savedAbilities.Count == 0)
                {
                    if (characterData.HasStartingAbility)
                    {
                        AbilityData data = abilitiesDatabase.GetAbility(characterData.StartingAbility);
                        AddAbility(data, 0);
                    } else
                    {
                        EasingManager.DoAfter(0.3f, ShowWeaponSelectScreen);
                    }
                    
                }
            } else if (characterData.HasStartingAbility)
            {
                // 没有测试预设或存档文件中的能力，加载角色初始能力

                AbilityData data = abilitiesDatabase.GetAbility(characterData.StartingAbility);
                AddAbility(data, 0);
            }
            else
            {
                // 只是延迟显示武器选择窗口

                EasingManager.DoAfter(0.3f, ShowWeaponSelectScreen);
            }
        }

        /// <summary>
        /// 添加能力
        /// </summary>
        /// <param name="abilityData">能力数据</param>
        /// <param name="level">能力等级</param>
        public virtual void AddAbility(AbilityData abilityData, int level = 0)
        {
            IAbilityBehavior ability = Instantiate(abilityData.Prefab).GetComponent<IAbilityBehavior>();
            ability.Init(abilityData, level);

            if (abilityData.IsEvolution)
            {
                // 对于进化能力，我们必须搜索每个要求，
                // 找出是否满足，并移除所有正在进化的能力

                for (int i = 0; i < abilityData.EvolutionRequirements.Count; i++)
                {
                    var requirement = abilityData.EvolutionRequirements[i];

                    if (requirement.ShouldRemoveAfterEvolution)
                    {
                        var requiredAbility = GetAquiredAbility(requirement.AbilityType);

                        if (requiredAbility != null)
                        {
                            // 能力的游戏对象在内部被销毁
                            requiredAbility.Clear();

                            aquiredAbilities.Remove(requiredAbility);
                            save.RemoveAbility(requiredAbility.AbilityType);

                            removedAbilities.Add(requiredAbility.AbilityType);
                        }
                    }
                }
            }

            save.SetAbilityLevel(abilityData.AbilityType, level);
            aquiredAbilities.Add(ability);
        }

        /// <summary>
        /// 获取主动能力数量
        /// </summary>
        /// <returns>主动能力数量</returns>
        public virtual int GetActiveAbilitiesCount()
        {
            // 粗糙但很少调用，所以没有危害
            int counter = 0;
            foreach(var ability in aquiredAbilities)
            {
                if (ability.AbilityData.IsActiveAbility) counter++;
            }
            return counter;
        }

        /// <summary>
        /// 获取被动能力数量
        /// </summary>
        /// <returns>被动能力数量</returns>
        public virtual int GetPassiveAbilitiesCount()
        {
            // 粗糙但很少调用，所以没有危害
            int counter = 0;
            foreach (var ability in aquiredAbilities)
            {
                if (!ability.AbilityData.IsActiveAbility) counter++;
            }
            return counter;
        }

        /// <summary>
        /// 显示武器选择屏幕
        /// </summary>
        protected virtual void ShowWeaponSelectScreen()
        {
            Debug.Log("<color=green>[AbilityManager] : 显示武器选择屏幕</color>");
            var weaponAbilities = new List<AbilityData>();

            // 查找所有非进化的武器能力

            for (int i = 0; i < abilitiesDatabase.AbilitiesCount; i++)
            {
                var abilityData = abilitiesDatabase.GetAbility(i);

                if (abilityData.IsWeaponAbility && !abilityData.IsEvolution)
                {
                    weaponAbilities.Add(abilityData);
                }
            }

            // 随机选择最多三个

            var selectedAbilities = new List<AbilityData>();

            while (weaponAbilities.Count > 0 && selectedAbilities.Count < 3)
            {
                var abilityData = weaponAbilities.PopRandom();
                selectedAbilities.Add(abilityData);
            }

            // 检查以确保，如果没有选择任何能力，那么显然出了问题
            // 在这种情况下，应该检查是否有武器能力分配给能力数据库

            if (selectedAbilities.Count > 0)
            {
                EventManager.Instance.Publish<AbilitySelectEvent>(new AbilitySelectEvent(selectedAbilities,false));
            }
        }

        protected virtual void OnExpLevelChangedHandler(ExpLevelChangedEvent expLevelChangedEvent)
        {
            OnXpLevelChanged(expLevelChangedEvent.Level);
        }
        /// <summary>
        /// 经验等级变化时的回调
        /// </summary>
        /// <param name="level">新等级</param>
        protected virtual void OnXpLevelChanged(int level)
        {
            var abilities = GetAvailableAbilities();
            var selectedAbilities = new List<AbilityData>();

            var weightedAbilities = new List<WeightedAbility>();

            bool firstLevels = level < 10;

            var activeCount = GetActiveAbilitiesCount();
            var passiveCount = GetPassiveAbilitiesCount();

            bool moreActive = activeCount > passiveCount;
            bool morePassive = passiveCount > activeCount;

            // 在这里，我们用权重填充能力列表
            // 根据能力数据库中的乘数，一些能力会有更高的被选中机会
            // 例如，通常进化能力在可用时应该每次都被选中

            foreach (var ability in abilities)
            {
                var weight = 1f;

                if (IsAbilityAquired(ability.AbilityType)) weight *= abilitiesDatabase.AquiredAbilityWeightMultiplier;

                if (ability.IsActiveAbility)
                {
                    if (firstLevels) weight *= abilitiesDatabase.FirstLevelsActiveAbilityWeightMultiplier;
                    if (morePassive) weight *= abilitiesDatabase.LessAbilitiesOfTypeWeightMultiplier;
                    if (ability.IsEvolution) weight *= abilitiesDatabase.EvolutionAbilityWeightMultiplier;
                } else
                {
                    if (IsRequiredForAquiredEvolution(ability.AbilityType)) weight *= abilitiesDatabase.RequiredForEvolutionWeightMultiplier;
                    if (moreActive) weight *= abilitiesDatabase.LessAbilitiesOfTypeWeightMultiplier;
                }

                weightedAbilities.Add(new WeightedAbility() { abilityData = ability, weight = weight });
            }

            while (abilities.Count > 0 && selectedAbilities.Count < 3)
            {
                // 在这里，我们将权重平均化，使它们的总和恰好为1

                float weightSum = 0f;
                foreach(var container in weightedAbilities) weightSum += container.weight;

                foreach (var container in weightedAbilities) container.weight /= weightSum;

                // 获取0到1之间的随机值，
                // 迭代能力直到它们的权重之和大于随机值
                // 如果随机值为0，我们将选择第一个能力
                // 如果为1，我们将选择最后一个

                float random = Random.value;
                float progress = 0;

                AbilityData selectedAbility = null;

                foreach (var container in weightedAbilities)
                {
                    progress += container.weight;

                    if(random <= progress)
                    {
                        selectedAbility = container.abilityData;
                        break;
                    }
                }

                // 如果我们成功选择了一个能力（正如我们应该的那样），我们将其从可用能力池中移除
                // 如果出了问题，我们有一个故障保险 - 只是完全随机地选择一个可用的能力
                if(selectedAbility != null)
                {
                    abilities.Remove(selectedAbility);
                } else
                {
                    selectedAbility = abilities.PopRandom();
                }

                // 从加权能力列表中移除选定的能力

                foreach (var container in weightedAbilities)
                {
                    if(container.abilityData == selectedAbility)
                    {
                        weightedAbilities.Remove(container);
                        break;
                    }
                }

                selectedAbilities.Add(selectedAbility);
            }

            if(selectedAbilities.Count > 0)
            {
                EventManager.Instance.Publish<AbilitySelectEvent>(new AbilitySelectEvent(selectedAbilities, true));
            }
        }

        /// <summary>
        /// 获取可用能力列表
        /// </summary>
        /// <returns>可用能力列表</returns>
        protected virtual List<AbilityData> GetAvailableAbilities()
        {
            var result = new List<AbilityData>();

            // 计算已获取的被动和主动能力的数量
            // 我们在能力数据库中指定了每种类型能力的最大数量

            int activeAbilitiesCount = 0;
            int passiveAbilitiesCount = 0;

            for(int i = 0; i < aquiredAbilities.Count; i++)
            {
                var abilityBehavior = aquiredAbilities[i];
                var abilityData = abilitiesDatabase.GetAbility(abilityBehavior.AbilityType);

                if (abilityData.IsActiveAbility)
                {
                    activeAbilitiesCount++;
                } else
                {
                    passiveAbilitiesCount++;
                }
            }

            for (int i = 0; i < abilitiesDatabase.AbilitiesCount; i++)
            {
                var abilityData = abilitiesDatabase.GetAbility(i);

                // 此能力仅在没有其他能力时显示
                // 通常是某种治疗或金币

                if (abilityData.IsEndgameAbility) continue;

                // 能力已达到最高等级。无法进一步升级

                if (save.GetAbilityLevel(abilityData.AbilityType) >= abilityData.LevelsCount - 1) continue;

                // 能力已进化

                if (removedAbilities.Contains(abilityData.AbilityType)) continue;

                if (abilityData.IsEvolution)
                {
                    // 如果能力是进化，我们检查是否满足其要求

                    bool fulfilled = true;
                    for (int j = 0; j < abilityData.EvolutionRequirements.Count; j++)
                    {
                        var evolutionRequirements = abilityData.EvolutionRequirements[j];

                        var isRequiredAbilityAquired = IsAbilityAquired(evolutionRequirements.AbilityType);
                        var requiredAbilityReachedLevel = save.GetAbilityLevel(evolutionRequirements.AbilityType) >= evolutionRequirements.RequiredAbilityLevel;

                        if (!isRequiredAbilityAquired || !requiredAbilityReachedLevel)
                        {
                            // 发现未满足的要求

                            fulfilled = false;
                            break;
                        }
                    }

                    if (!fulfilled) continue;
                } else
                {
                    var isAbilityAquired = IsAbilityAquired(abilityData.AbilityType);

                    // 玩家一次只能拥有一个武器能力

                    if (abilityData.IsWeaponAbility && !isAbilityAquired) continue;

                    // 没有可用的主动能力槽位

                    if (abilityData.IsActiveAbility && activeAbilitiesCount >= abilitiesDatabase.ActiveAbilitiesCapacity && !isAbilityAquired) continue;

                    // 没有可用的被动能力槽位

                    if (!abilityData.IsActiveAbility && passiveAbilitiesCount >= abilitiesDatabase.PassiveAbilitiesCapacity && !isAbilityAquired) continue;
                }

                result.Add(abilityData);
            }

            if (result.Count == 0)
            {
                // 没有更多能力了，是时候使用最终能力了 :)

                for (int i = 0; i < abilitiesDatabase.AbilitiesCount; i++)
                {
                    var abilityData = abilitiesDatabase.GetAbility(i);

                    if (abilityData.IsEndgameAbility)
                    {
                        result.Add(abilityData);
                    }
                }
            }

            return result;
        }

        /// <summary>
        /// 获取能力等级
        /// </summary>
        /// <param name="abilityType">能力类型</param>
        /// <returns>能力等级</returns>
        public virtual int GetAbilityLevel(AbilityType abilityType)
        {
            return save.GetAbilityLevel(abilityType);
        }

        /// <summary>
        /// 获取已获取的能力
        /// </summary>
        /// <param name="abilityType">能力类型</param>
        /// <returns>能力行为</returns>
        public virtual IAbilityBehavior GetAquiredAbility(AbilityType abilityType)
        {
            for (int i = 0; i < aquiredAbilities.Count; i++)
            {
                if (aquiredAbilities[i].AbilityType == abilityType) return aquiredAbilities[i];
            }

            return null;
        }

        /// <summary>
        /// 检查能力是否已获取
        /// </summary>
        /// <param name="ability">能力类型</param>
        /// <returns>是否已获取</returns>
        public virtual bool IsAbilityAquired(AbilityType ability)
        {
            for (int i = 0; i < aquiredAbilities.Count; i++)
            {
                if (aquiredAbilities[i].AbilityType == ability) return true;
            }

            return false;
        }

        /// <summary>
        /// 检查能力是否是已获取进化的要求
        /// </summary>
        /// <param name="abilityType">能力类型</param>
        /// <returns>是否是进化要求</returns>
        public virtual bool IsRequiredForAquiredEvolution(AbilityType abilityType)
        {
            // 查看每个已获取的能力，找到可以进化并且在此能力类型在要求中的能力
            foreach(var ability in aquiredAbilities)
            {
                if (!ability.AbilityData.IsActiveAbility || ability.AbilityData.IsEvolution) continue;

                foreach(var requirement in ability.AbilityData.EvolutionRequirements)
                {
                    if (requirement.AbilityType == abilityType) return true;
                }
            }

            return false;
        }

        /// <summary>
        /// 检查能力是否有进化
        /// </summary>
        /// <param name="abilityType">能力类型</param>
        /// <param name="otherRequiredAbilityType">其他所需能力类型</param>
        /// <returns>是否有进化</returns>
        public virtual bool HasEvolution(AbilityType abilityType, out AbilityType otherRequiredAbilityType)
        {
            // 我们假设每个进化需要一个主动和一个被动能力
            // 如果不是这种情况，逻辑将会中断
            // 不会有错误，但UI能力卡不会显示关于进化的正确信息

            otherRequiredAbilityType = abilityType;

            for (int i = 0; i < abilitiesDatabase.AbilitiesCount; i++)
            {
                // 检查数据库中的每个主动进化能力，检查要求

                var ability = abilitiesDatabase.GetAbility(i);

                if (!ability.IsEvolution) continue;

                for(int j = 0; j < ability.EvolutionRequirements.Count; j++)
                {
                    var requirement = ability.EvolutionRequirements[j];

                    if(requirement.AbilityType == abilityType)
                    {
                        for(int k = 0; k < ability.EvolutionRequirements.Count; k++)
                        {
                            if (k == j) continue;

                            otherRequiredAbilityType = ability.EvolutionRequirements[k].AbilityType;
                            return true;
                        }
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// 检查是否有可用能力
        /// </summary>
        /// <returns>是否有可用能力</returns>
        public virtual bool HasAvailableAbilities()
        {
            var abilities = GetAvailableAbilities();

            return abilities.Count > 0;
        }

        /// <summary>
        /// 获取能力数据
        /// </summary>
        /// <param name="abilityType">能力类型</param>
        /// <returns>能力数据</returns>
        public virtual AbilityData GetAbilityData(AbilityType abilityType)
        {
            return abilitiesDatabase.GetAbility(abilityType);
        }

        /// <summary>
        /// 获取已获取的能力类型列表
        /// </summary>
        /// <returns>能力类型列表</returns>
        public virtual List<AbilityType> GetAquiredAbilityTypes()
        {
            // 简单地遍历每个已获取的能力并获取它们的类型

            var result = new List<AbilityType>();

            for(int i = 0; i < aquiredAbilities.Count; i++)
            {
                result.Add(aquiredAbilities[i].AbilityType);
            }

            return result;
        }

        /// <summary>
        /// 显示宝箱
        /// </summary>
        public virtual void ShowChest()
        {
            Time.timeScale = 0;

            // 收集每个能力及其仍可用的等级数
            // 例如，如果能力有5个等级，且处于第3级（从0开始计数），则数字将是(5 - 3 - 1) = 1
            // 它也适用于未获取的能力。(5 - -1 - 1) = 5

            var availableAbilities = GetAvailableAbilities();
            var dictionary = new Dictionary<AbilityData, int>();

            // 填充字典 <Ability, LevelsLeft>
            // 我们还在计算游戏中还可以进行多少次能力升级

            var counter = 0;
            foreach (var ability in availableAbilities)
            {
                int levelsLeft = ability.LevelsCount - save.GetAbilityLevel(ability.AbilityType) - 1;
                dictionary.Add(ability, levelsLeft);

                counter += levelsLeft;
            }

            // 我们有3级宝箱，分别有5、3或1个能力
            // 我们随机选择等级，但要考虑上面的计数器
            // 如果我们只剩下4次升级，就无法显示有5个能力的最佳等级宝箱

            var selectedAbilitiesCount = 1;
            var tierId = 0;
            if(counter >= 5 && Random.value < chestChanceTier5)
            {
                selectedAbilitiesCount = 5;
                tierId = 2;
            } else if(counter >= 3 && Random.value < chestChanceTier3)
            {
                selectedAbilitiesCount = 3;
                tierId = 1;
            }

            int activeAbilitiesCount = GetActiveAbilitiesCount();
            int passiveAbilitiesCount = GetPassiveAbilitiesCount();

            // 随机选择能力
            var selectedAbilities = new List<AbilityData>();
            for (int i = 0; i < selectedAbilitiesCount; i++)
            {
                // 从字典中获取随机能力
                var abilityPair = dictionary.Random();
                var ability = abilityPair.Key;

                dictionary[ability] -= 1;
                if (dictionary[ability] <= 0) dictionary.Remove(ability);

                // 我们可能已经达到了这个选定能力的可用容量
                // 如果能力已经被选择或进化，那么就没问题
                if (!selectedAbilities.Contains(ability) && !ability.IsEvolution)
                {
                    selectedAbilities.Add(ability);

                    // 只检查新能力
                    if (!IsAbilityAquired(ability.AbilityType))
                    {
                        var abilitiesToRemove = new List<AbilityData>();

                        if (ability.IsActiveAbility)
                        {
                            // 有一个新的主动能力
                            activeAbilitiesCount++;

                            // 我们已经达到了主动能力的容量
                            if(activeAbilitiesCount == ActiveAbilitiesCapacity)
                            {
                                foreach(var savedAbility in dictionary.Keys)
                                {
                                    // 这个能力不再可以从宝箱中获得
                                    if(savedAbility.IsActiveAbility && !IsAbilityAquired(savedAbility.AbilityType) && !selectedAbilities.Contains(savedAbility))
                                    {
                                        abilitiesToRemove.Add(savedAbility);
                                    }
                                }
                            }
                        } else
                        {
                            // 有一个新的被动能力
                            passiveAbilitiesCount++;

                            // 我们已经达到了主动能力的容量
                            if (passiveAbilitiesCount == PassiveAbilitiesCapacity)
                            {
                                foreach (var savedAbility in dictionary.Keys)
                                {
                                    // 这个能力不再可以从宝箱中获得
                                    if (!savedAbility.IsActiveAbility && !IsAbilityAquired(savedAbility.AbilityType) && !selectedAbilities.Contains(savedAbility))
                                    {
                                        abilitiesToRemove.Add(savedAbility);
                                    }
                                }
                            }
                        }

                        foreach(var abilityToRemove in abilitiesToRemove)
                        {
                            dictionary.Remove(abilityToRemove);
                        }
                    }
                } else
                {
                    selectedAbilities.Add(ability);
                }

                if (dictionary.Count == 0) break;
            }

            // 我们可能在之前的步骤中移除了一些能力，并且可能没有足够的能力用于选定的宝箱等级
            while(selectedAbilities.Count < selectedAbilitiesCount)
            {
                tierId--;
                selectedAbilitiesCount -= 2;

                for(int i = selectedAbilitiesCount; i < selectedAbilities.Count; i++)
                {
                    selectedAbilities.RemoveAt(i);
                    i--;
                }
            }
            StageController.Instance.ShowChestWindow(tierId, availableAbilities, selectedAbilities);

            // 应用能力
            foreach (var ability in selectedAbilities)
            {
                if (IsAbilityAquired(ability.AbilityType))
                {
                    var level = save.GetAbilityLevel(ability.AbilityType);

                    if (!ability.IsEndgameAbility) level++;

                    if (level < 0) level = 0;

                    save.SetAbilityLevel(ability.AbilityType, level);

                    ability.Upgrade(level);
                }
                else
                {
                    AddAbility(ability);
                }
            }
        }

#if UNITY_EDITOR

        /// <summary>
        /// [编辑器] 获取所有能力（开发用）
        /// </summary>
        /// <returns>所有能力列表</returns>
        public virtual List<AbilityData> GetAllAbilitiesDev()
        {
            var abilities = new List<AbilityData>();

            for (int i = 0; i < abilitiesDatabase.AbilitiesCount; i++)
            {
                abilities.Add(abilitiesDatabase.GetAbility(i));
            }

            return abilities;
        }

        /// <summary>
        /// [编辑器] 获取能力等级（开发用）
        /// </summary>
        /// <param name="type">能力类型</param>
        /// <returns>能力等级</returns>
        public virtual int GetAbilityLevelDev(AbilityType type)
        {
            return save.GetAbilityLevel(type);
        }

        /// <summary>
        /// [编辑器] 移除能力（开发用）
        /// </summary>
        /// <param name="abilityData">能力数据</param>
        public virtual void RemoveAbilityDev(AbilityData abilityData)
        {
            for (int i = 0; i < aquiredAbilities.Count; i++)
            {
                var ability = aquiredAbilities[i];

                if (ability.AbilityData == abilityData)
                {
                    ability.Clear();

                    aquiredAbilities.RemoveAt(i);

                    save.RemoveAbility(abilityData.AbilityType);

                    break;
                }
            }
        }

        /// <summary>
        /// [编辑器] 降低能力等级（开发用）
        /// </summary>
        /// <param name="abilityData">能力数据</param>
        public virtual void DecreaseAbilityLevelDev(AbilityData abilityData)
        {
            var level = save.GetAbilityLevel(abilityData.AbilityType);
            if (level > 0)
            {
                save.SetAbilityLevel(abilityData.AbilityType, level - 1);

                for (int i = 0; i < aquiredAbilities.Count; i++)
                {
                    var ability = aquiredAbilities[i];

                    if (ability.AbilityData == abilityData)
                    {
                        abilityData.Upgrade(level - 1);

                        break;
                    }
                }
            }
        }

        /// <summary>
        /// [编辑器] 增加能力等级（开发用）
        /// </summary>
        /// <param name="abilityData">能力数据</param>
        public virtual void IncreaseAbilityLevelDev(AbilityData abilityData)
        {
            var level = save.GetAbilityLevel(abilityData.AbilityType);
            if (level < abilityData.LevelsCount - 1)
            {
                save.SetAbilityLevel(abilityData.AbilityType, level + 1);

                for (int i = 0; i < aquiredAbilities.Count; i++)
                {
                    var ability = aquiredAbilities[i];

                    if (ability.AbilityData == abilityData)
                    {
                        abilityData.Upgrade(level + 1);

                        break;
                    }
                }
            }
        }

#endif
    }

    /// <summary>
    /// 能力开发类
    /// </summary>
    [System.Serializable]
    public class AbilityDev
    {
        public AbilityType abilityType;
        public int level;
    }

    /// <summary>
    /// 加权能力类
    /// </summary>
    public class WeightedAbility
    {
        public AbilityData abilityData;
        public float weight;
    }
}
