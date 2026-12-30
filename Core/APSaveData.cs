using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using Archipelago.MultiClient.Net.Models;
using Newtonsoft.Json.Linq;
using Photon.Pun;
using UnityEngine;
using UnityEngine.UIElements;


namespace RepoAP
{
    // Do not reference the APSaveData values directly outside of APSave. 
    // We're trying to clean up this class and there's too many other classes touching the data members
    // Eventually we want to move this to a private class inside APSave
    class APSaveData
    {
        public List<long> unsentChecks = new List<long>();
        public int truckEnergy = 10;
        public long shopStockSlotData;
        public int shopStockReceived;
        public Dictionary<long, int> itemsReceived = new Dictionary<long, int>();
        public Dictionary<string, bool> levelsUnlocked = new Dictionary<string, bool>();
        public int itemReceivedIndex = 0;
        //public Dictionary<long, ItemInfo> locationsScouted = new Dictionary<long, ItemInfo>();
        public Dictionary<long, SerializableItemInfo> locationsScouted = new Dictionary<long, SerializableItemInfo>();
        public long pellysRequired;
        public bool pellySpawning;
        public long levelQuota;
        public long levelsCompleted;
        public long upgradeLocations;
        public bool valuableHunt;
        public bool monsterHunt;
        public Dictionary<string, int> trapsUsed = [];
    }

    static class APSave
    {
        public static ES3Settings es3Settings;
        public static APSaveData saveData;
        public static string fileName;
        static string saveKey = "archipelago";

        public static void Init()
        {
            if (!SemiFunc.IsMasterClientOrSingleplayer())
                return;
            string path = string.Concat(Application.persistentDataPath, "/archipelago");
            fileName = BuildFileName();

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            path += "/saves";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            path += fileName;
            if (!File.Exists(path))
            {
                es3Settings = new ES3Settings(path, ES3.EncryptionType.None);
                saveData = new APSaveData();
                SaveSlotDataToFile();
                ES3.Save<APSaveData>(saveKey, saveData, es3Settings);
            }
            else
            {
                es3Settings = new ES3Settings(path, ES3.EncryptionType.None);
                Plugin.Logger.LogInfo("Loading save data from " + path);
                saveData = ES3.Load<APSaveData>(saveKey, saveData, es3Settings);
                SaveSlotDataToFile();
                ES3.Save<APSaveData>(saveKey, saveData, es3Settings);
            }
        }

        static string BuildFileName()
        {
            if (!ArchipelagoConnection.Connected)
            {
                return null;
            }

            string fileName = $"/{Plugin.connection.session.Players.ActivePlayer.Name}___{Plugin.connection.session.RoomState.Seed}.es3";
            return fileName;
        }

        static void SaveSlotDataToFile()
        {
            if (!ArchipelagoConnection.Connected)
            {
                Plugin.Logger.LogWarning("Not connected. Cannot save slot data.");
                return;
            }
            /*var test1 = Plugin.connection.slotData["pellys_required"];
            var test2 = Plugin.connection.slotData["level_quota"];
            Plugin.Logger.LogDebug(test1.GetType());
            Plugin.Logger.LogDebug(test2.GetType());*/

            saveData.levelQuota = (long)Plugin.connection.slotData["level_quota"];
            saveData.pellysRequired = (long)Plugin.connection.slotData["pellys_required"];
            saveData.pellySpawning = saveData.pellysRequired > 0;
            saveData.upgradeLocations = (long)Plugin.connection.slotData["upgrade_locations"];
            saveData.shopStockSlotData = (long)Plugin.connection.slotData["shop_stock"];
            saveData.valuableHunt = (bool)Plugin.connection.slotData["valuable_hunt"];
            saveData.monsterHunt = (bool)Plugin.connection.slotData["monster_hunt"];
            
        }

        public static List<int> GetShopLocationsChecked()
        {
            if (!ArchipelagoConnection.Connected)
            {
                return null;
            }
            List<long> allLocs = LocationUtils.GetLocationsChecked();
            List<int> shopLocs = new List<int>();

            foreach (var loc in allLocs)
            {
                if (LocationUtils.RemoveBaseId(loc) <= 100)
                {
                    shopLocs.Add((int)LocationUtils.RemoveBaseId(loc));
                }
            }

            return shopLocs;
        }

        public static void AddItemReceived(long itemId)
        {
            if (!ArchipelagoConnection.Connected || !SemiFunc.IsMasterClientOrSingleplayer())
            {
                return;
            }
            //If Key Exists, add 1
            if (saveData.itemsReceived.ContainsKey(itemId))
            {
                saveData.itemsReceived[itemId]++;
                
            }
            //If not, set to 1
            else
            {
                saveData.itemsReceived.Add(itemId, 1);
            }

            //Increase Item Index
            saveData.itemReceivedIndex++;

            //Save
            ES3.Save<APSaveData>(saveKey, saveData, es3Settings);
            //Plugin.Logger.LogDebug("Saved " + itemId);
        }
        
        public static int GetItemReceivedIndex()
        {
            if (!ArchipelagoConnection.Connected || !SemiFunc.IsMasterClientOrSingleplayer())
            {
                return 0;
            }
            return ES3.Load<APSaveData>(saveKey, es3Settings).itemReceivedIndex;
        }

        public static void AddStockReceived()
        {
            if (!ArchipelagoConnection.Connected || !SemiFunc.IsMasterClientOrSingleplayer())
            {
                return;
            }
            if (saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.shopStockID)))
            {
                saveData.shopStockReceived = saveData.itemsReceived[ItemData.AddBaseId(ItemData.shopStockID)];
            }
            else
            {
                saveData.shopStockReceived = 0;
            }
            //Save
            ES3.Save<APSaveData>(saveKey, saveData, es3Settings);
            //Plugin.Logger.LogDebug("Saved " + itemId);
        }

        public static List<int> GetSpawnedAPShopItems()
        {
            List<int> shopItemsAlreadySpawned = [];
            if (SemiFunc.RunIsShop())
            {
                var spawnedShopUpgrades = UnityEngine.Object.FindObjectsByType<ItemUpgrade>(FindObjectsSortMode.None).Where(upgrade =>
                    upgrade.GetComponent<ItemAttributes>().item.Equals(StatsManager.instance.itemDictionary[ItemNames.ap_item])).Select(upgrade => upgrade.GetComponent<ItemAttributes>()); // need to get all spawned ap items and make sure new upgrades do not grant the saem item
                foreach (ItemAttributes item in spawnedShopUpgrades)
                {
                    long id = LocationUtils.ShopItemToID(item.name);
                    if (id != 0)
                        shopItemsAlreadySpawned.Add((int)LocationUtils.RemoveBaseId(id));
                }
            }

            return shopItemsAlreadySpawned;
        }

        public static void UpdateAvailableShopItems()
        {
            if (!ArchipelagoConnection.Connected)
            {
                return;
            }
            Plugin.ShopItemsAvailable = new List<int>();
            Plugin.ShopItemsBought = GetShopLocationsChecked();
            List<int> shopItemsAlreadySpawned = GetSpawnedAPShopItems();

            for (int i = 1; i <= (APSave.saveData.shopStockSlotData * (APSave.saveData.shopStockReceived + 1)); i++)
            {
                //Plugin.Logger.LogDebug($"Stocking item {i}");
                if (!Plugin.ShopItemsBought.Contains(i) && !shopItemsAlreadySpawned.Contains(i) && Plugin.connection.session.Locations.AllMissingLocations.Contains(ItemData.AddBaseId(i)))
                {
                    Plugin.ShopItemsAvailable.Add(i);
                }
            }
        }

        public static Dictionary<long, int> GetItemsReceived()
        {
            if (!ArchipelagoConnection.Connected || !SemiFunc.IsMasterClientOrSingleplayer())
            {
                return null;
            }
            return ES3.Load<APSaveData>(saveKey, es3Settings).itemsReceived;
        }

        public static bool IsItemReceived(long id, int count=1)
        {
            if (!ArchipelagoConnection.Connected || !SemiFunc.IsMasterClientOrSingleplayer())
            {
                return false;
            }
            var itemsReceived = ES3.Load<APSaveData>(saveKey, es3Settings).itemsReceived;
            bool output = false;
            if (itemsReceived.ContainsKey(id) && itemsReceived[id] >= count)
            {
                output = true;
            }
            return output;
        }

        public static void AddLevelReceived(string levelName)
        {
            if (!ArchipelagoConnection.Connected || !SemiFunc.IsMasterClientOrSingleplayer())
            {
                return;
            }
            if (!saveData.levelsUnlocked.ContainsKey(levelName) || saveData.levelsUnlocked[levelName] == false)
            {
                saveData.levelsUnlocked.Add(levelName, true);
            }
            else
            {
                Plugin.Logger.LogDebug(levelName + " has already been received!");
            }

            ES3.Save<APSaveData>(saveKey, saveData, es3Settings);
        }

        public static Dictionary<string,bool> GetLevelsReceived()
        {
            if (!ArchipelagoConnection.Connected || !SemiFunc.IsMasterClientOrSingleplayer())
            {
                return null;
            }
            return ES3.Load<APSaveData>(saveKey, es3Settings).levelsUnlocked;
        }

        public static async Task ScoutLocations()
        {
            if (!ArchipelagoConnection.Connected || !SemiFunc.IsMasterClientOrSingleplayer())
            {
                return;
            }

            Plugin.Logger.LogInfo("Scouting Locations...");

            int shop_item_count = 100;
            int pelly_count = LocationNames.all_pellys.Count;
            int valuable_count = LocationNames.all_valuables.Count;
            int monster_count = LocationNames.all_monster_souls.Count;

            Plugin.Logger.LogInfo($"Checking {shop_item_count} shop items...");
            Plugin.Logger.LogInfo($"Checking {pelly_count} pelly statues...");
            Plugin.Logger.LogInfo($"Checking {valuable_count} valuables...");
            Plugin.Logger.LogInfo($"Checking {monster_count} monster souls...");

            long[] idsToScout = new long[shop_item_count + pelly_count + valuable_count + monster_count];

            int p = 0;

            // Shop Items
            for (int i = 1; i <= shop_item_count; i++) idsToScout[p++] = LocationUtils.AddBaseId(i);

            // Pellys
            for (int i = 0; i < pelly_count; i++) idsToScout[p++] = LocationUtils.AddBaseId(LocationUtils.pellyOffset + i);

            // Valuables
            for (int i = 0; i < valuable_count; i++) idsToScout[p++] = LocationUtils.AddBaseId(LocationUtils.valuableOffset + i);

            // Souls
            for (int i = 0; i < monster_count; i++) idsToScout[p++] = LocationUtils.AddBaseId(LocationUtils.monsterOffset + i);

            try
            {
                var scout = await Plugin.connection.session.Locations.ScoutLocationsAsync(idsToScout);
                saveData.locationsScouted = new Dictionary<long, SerializableItemInfo>();
                foreach (ItemInfo item in scout.Values)
                {
                    saveData.locationsScouted.Add(item.LocationId, item.ToSerializable());
                }
            }
            catch (Exception e)
            {
                Plugin.Logger.LogError(e);
            }

            Plugin.Logger.LogInfo("All locations Scouted!");
            ES3.Save<APSaveData>(saveKey, saveData, es3Settings);
        }

        public static SerializableItemInfo GetScoutedLocation(long id)
        {
            if ((ArchipelagoConnection.Connected || !SemiFunc.IsMasterClientOrSingleplayer()) && APSave.saveData.locationsScouted.ContainsKey(id))
            {
                return saveData.locationsScouted[id];
            }
            return null;
        }

        public static SerializableItemInfo GetScoutedShopItem(long id)
        {
            return GetScoutedLocation(id);
        }

        public static bool CheckCompletion(out string status)
        {
            if (Plugin.connection?.session == null)
            {
                status = string.Empty;
                return false;
            }
            var locationsChecked = Plugin.connection.session.Locations.AllLocationsChecked;
            var locationsMissing = Plugin.connection.session.Locations.AllMissingLocations;

            bool goalMet = true;
            var completedLevels = Math.Max(StatsManager.instance.GetRunStatLevel(), saveData.levelsCompleted);
            saveData.levelsCompleted = completedLevels;

            status = "";
            
            Plugin.Logger.LogInfo("CheckComplete");

            //Check if Level Quota is Met
            Plugin.Logger.LogInfo($"Current Level: {completedLevels}\nQuota: {saveData.levelQuota}");
            if (completedLevels < saveData.levelQuota)
            {
                Plugin.Logger.LogInfo($"Level Quota not met");
                goalMet = false;
            }

            status = $"{{truck}} Levels - {completedLevels}/{saveData.levelQuota}{(completedLevels >= saveData.levelQuota ? " {check}" : " {X}")}";

            long totalCount = saveData.pellysRequired;
            int collectedCount = 0;
            
            //Check if Pelly Hunt is Complete
            Plugin.Logger.LogInfo($"Pellys Required: {saveData.pellysRequired}");
            if (saveData.pellySpawning)
            {
                Plugin.Logger.LogInfo("Pellys Gathered:");

                List<string> pellysGathered = LocationUtils.GetPellysGathered();
                foreach (string pellyName in pellysGathered)
                {
                    Plugin.Logger.LogInfo($"-{pellyName}");
                    collectedCount++;
                }
                Plugin.Logger.LogInfo($"Pellys Collected: {collectedCount}/{totalCount}");
                if (collectedCount < totalCount)
                {
                    Plugin.Logger.LogInfo($"Pelly hunt not complete.");
                    goalMet = false;
                }

                foreach (long locID in locationsMissing)
                {
                    string locName = Plugin.connection.session.Locations.GetLocationNameFromId(locID);  // this is inaccurate because the pelly goal tracks collection differently
                    if (locName.Contains("Pelly"))
                    {
                        Plugin.Logger.LogInfo("Missing " + locName);
                    }
                }

                if (RunManager.instance.levels.Contains(RunManager.instance.levelCurrent))
                {
                    status += $"<br>{{?}} {RunManager.instance.levelCurrent.NarrativeName} Pellys:<br><indent=10%>";
                    for (int i = 0; i < LocationNames.all_pelly_types.Count; i++)
                    {
                        var pelly = LocationNames.all_pelly_types[i];

                        status += pellysGathered.Any(x => x.Contains(pelly.ToString()) && x.Contains(LocationUtils.GetFullLevelNameFromRunManagerCurrentLevel())) ?
                            $"{pelly.ToString().Replace(" Pelly", "")} {{check}}" :
                            $"{pelly.ToString().Replace(" Pelly", "")} {{X}}";

                        if (i < LocationNames.all_pelly_types.Count - 1)
                            status += " | ";
                    }
                    status += "</indent>";
                }
                else
                {
                    status += $"<br>{{?}} Pellys - {collectedCount}/{totalCount}{(collectedCount >= totalCount ? " {check}" : " {X}")}";
                }
            }

            //Check if Monster Hunt is complete
            if (saveData.monsterHunt)
            {
                totalCount = LocationNames.all_monster_souls.Count;
                collectedCount = 0;
                Plugin.Logger.LogDebug("Monster Hunt");
                List<string> monsterSoulsGathered = LocationUtils.GetMonsterSoulsGathered();
                foreach(var soul in LocationNames.all_monster_souls)
                {
                    if (!monsterSoulsGathered.Contains(soul))
                    {
                        Plugin.Logger.LogDebug($"{soul} has not been extracted");
                        goalMet = false;
                    }
                    else
                    {
                        Plugin.Logger.LogDebug($"{soul} hunted");
                        collectedCount++;
                    }
                }

                status += $"<br>{{ghost}} Souls - {collectedCount}/{totalCount}{(collectedCount >= totalCount ? " {check}" : " {X}")}";
            }

            //Check if Valuable Hunt is complete
            if(saveData.valuableHunt)
            {
                totalCount = LocationNames.all_valuables.Count;
                collectedCount = 0;
                Plugin.Logger.LogDebug("Valuable Hunt");
                foreach (var valuable in LocationNames.all_valuables)
                {
                    if (!LocationUtils.GetValuablesGathered().Contains(valuable))
                    {
                        Plugin.Logger.LogDebug($"{valuable} has not been extracted");
                        goalMet = false;
                    }
                    else
                    {
                        Plugin.Logger.LogDebug($"{valuable} extracted");
                        collectedCount++;
                    }
                }

                if (RunManager.instance.levels.Contains(RunManager.instance.levelCurrent))
                {
                    List<string> levelValuables = [];
                    foreach (var preset in RunManager.instance.levelCurrent.ValuablePresets)
                    {
                        List<PrefabRef> prefabList = [.. preset.tiny, .. preset.small, .. preset.medium, .. preset.big, .. preset.wide, .. preset.tall, .. preset.veryTall];
                        levelValuables = [.. levelValuables.Union(prefabList.Select(prefab => LocationUtils.GetBaseName(prefab.PrefabName)))];
                    }
                    collectedCount = 0;
                    totalCount = levelValuables.Intersect(LocationNames.all_valuables).Count();
                    foreach (string valuable in levelValuables)
                    {
                        if (LocationUtils.GetValuablesGathered().Contains(valuable))
                        {
                            collectedCount++;
                        }
                    }
                    status += $"<br>{{$$$}} {RunManager.instance.levelCurrent.NarrativeName} Valuables - {collectedCount}/{totalCount}{(collectedCount == totalCount ? " {check}" : " {X}")}";
                }
                else
                    status += $"<br>{{$$$}} Valuables - {collectedCount}/{totalCount}{(collectedCount >= totalCount ? " {check}" : " {X}")}";
            }

            if(goalMet) Plugin.Logger.LogInfo("All Goals Complete.");

            _ = Plugin.connection.SyncCompletionProgress(completedLevels);

            return goalMet;
        }
    
        public static void AddUnsentCheck(long locationID)
        {
            if(!saveData.unsentChecks.Contains(locationID))
            {
                saveData.unsentChecks.Add(locationID);
                ES3.Save<APSaveData>(saveKey, saveData, es3Settings);
            }
        }

        public static void RemoveUnsentCheck(long locationId)
        {
            if (saveData.unsentChecks.Contains(locationId))
            {
                saveData.unsentChecks.Remove(locationId);
                ES3.Save<APSaveData>(saveKey, saveData, es3Settings);
            }
        }

        public static long GetNextUnsentCheckId()
        {
            if(saveData.unsentChecks.Count > 0)
                return saveData.unsentChecks[0];
            else
                return -1;
        }

        public static int GetTruckEnergy()
        {
            return saveData.truckEnergy;
        }

        public static void SaveTruckEnergy(int newTruckEnergy)
        {
            saveData.truckEnergy = newTruckEnergy;
            ES3.Save<APSaveData>(saveKey, saveData, es3Settings);
        }

        public static void ClearAllUnsentChecks() => saveData.unsentChecks.Clear();

        public static List<long> UnsentChecks => saveData.unsentChecks;
    }
}