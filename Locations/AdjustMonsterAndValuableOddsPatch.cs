using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using HarmonyLib;
using UnityEngine;
using UnityEngine.UIElements;

namespace RepoAP.Locations
{
    [HarmonyPatch(typeof(EnemyDirector), "PickEnemies")]
    class AdjustMonsterOddsPatch
    {
        static readonly RarityPreset apBoosted = ScriptableObject.CreateInstance<RarityPreset>();
        static bool initialized = false;
        static void InitApBoostedPreset()
        {
            apBoosted.name = "AP Boosted";
            apBoosted.chance = 100.0f + Math.Max(0, Plugin.BoundConfig.EnemyWeightIncrease.Value);
        }
        static Dictionary<string, RarityPreset> originalPresets = [];
        [HarmonyPrefix]
        static void RaiseSpawnChanceOfUndefeatedEnemies(ref List<EnemySetup> _enemiesList)
        {
            if (!initialized)
            {
                InitApBoostedPreset();
                initialized = true;
            }
            int soulsCollected = 0;
            List<string> monsterSoulsGathered = LocationUtils.GetMonsterSoulsGathered();
            foreach (var soul in LocationNames.all_monster_souls)
            {
                if (monsterSoulsGathered.Contains(soul))
                {
                    soulsCollected++;
                }
            }

            if (ArchipelagoConnection.connected && (float)soulsCollected / LocationNames.all_monster_souls.Count > 0.5f)
            {
                foreach (EnemySetup enemy in _enemiesList.Where(enemy => enemy.spawnObjects.Count == 1 &&
                enemy.spawnObjects[0].Prefab.GetComponent<EnemyParent>() != null))
                {
                    bool wasCollected = LocationUtils.WasMonsterSoulGathered(enemy.spawnObjects[0].Prefab.GetComponent<EnemyParent>()?.enemyName + " Soul");
                    if (!wasCollected && enemy.rarityPreset != apBoosted)
                    {
                        originalPresets[enemy.name] = enemy.rarityPreset;
                        enemy.rarityPreset = apBoosted;
                        Plugin.Logger.LogInfo($"Raised spawn weight of enemy '{enemy.name}' to {enemy.rarityPreset.chance}");
                    }
                    else if (wasCollected && enemy.rarityPreset == apBoosted)
                    {
                        enemy.rarityPreset = originalPresets[enemy.name];
                        Plugin.Logger.LogInfo($"Reduced spawn weight of enemy '{enemy.name}' back to the default value");
                    }
                }

            }
        }
    }
    [HarmonyPatch(typeof(ValuableDirector), nameof(ValuableDirector.SpawnValuable))]  // LevelGenerator.Generate performs all steps of generation. In the valuables phase, it calls ValuableDirector.SetupHost
    class AdjustValuableOddsPatch
    {
        [HarmonyPrefix]
        static void ReplaceFoundValuableWithChance(ref ValuableDirector __instance, ref PrefabRef _valuable, ref ValuableVolume _volume)
        {
            bool willReplaceValuable = UnityEngine.Random.Range(0, 100) < Mathf.Clamp(Plugin.BoundConfig.ValuableSubstitutionChance.Value, 0, 100);
            var volumeType = _volume.VolumeType;
            PrefabRef realValuable = _valuable;

            string valuableGroup = volumeType switch
            {
                ValuableVolume.Type.Tiny => "tinyValuables",
                ValuableVolume.Type.Small => "smallValuables",
                ValuableVolume.Type.Medium => "mediumValuables",
                ValuableVolume.Type.Big => "bigValuables",
                ValuableVolume.Type.Wide => "wideValuables",
                ValuableVolume.Type.Tall => "tallValuables",
                ValuableVolume.Type.VeryTall => "veryTallValuables",
                _ => ""
            };
            if (willReplaceValuable && valuableGroup != "" && _valuable.PrefabName.Contains("Pelly") ? 
                LocationUtils.WasPellyGathered(LocationUtils.GetPellyFullLocationNameFromSpanwedPrefabName(_valuable.PrefabName)) : 
                LocationUtils.WasValuableGathered(_valuable.PrefabName))
            {
                string nameBefore = realValuable.PrefabName;
                // we can do this programmatically if we don't publicize
                List<PrefabRef> unfoundValuables = [.. ((List<PrefabRef>)AccessTools.Field(typeof(ValuableDirector), valuableGroup).GetValue(__instance)) 
                    .Where(prefab => prefab != realValuable && !(prefab.PrefabName.Contains("Pelly") ? 
                        LocationUtils.WasPellyGathered(LocationUtils.GetPellyFullLocationNameFromSpanwedPrefabName(prefab.PrefabName)) : 
                        LocationUtils.WasValuableGathered(prefab.PrefabName)))];
                if (unfoundValuables.Count == 0)
                {
                    Plugin.Logger.LogInfo($"No undiscovered valuables available to replace {nameBefore} in group {valuableGroup}");
                    return;
                }
                _valuable = unfoundValuables[UnityEngine.Random.Range(0, unfoundValuables.Count)];
                Plugin.Logger.LogInfo($"Replaced valuable {nameBefore} with {_valuable.PrefabName}");
            }
        }
    }
}
