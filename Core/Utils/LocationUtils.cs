using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Helpers;
using Archipelago.MultiClient.Net.MessageLog.Messages;
using Archipelago.MultiClient.Net.MessageLog.Parts;
using Archipelago.MultiClient.Net.Models;
using Archipelago.MultiClient.Net.Packets;
using MenuLib.MonoBehaviors;
using Newtonsoft.Json.Linq;
using RepoAP.Core;
using RepoAP.APLinks;
using UnityEngine;

namespace RepoAP {

    // Utility class for managing and handling Location related functionality
    
	public class LocationUtils
	{
        // Cached for quick reference
        private static List<long> locationsChecked = new List<long>(); //By Location ID
        private static List<string> pellysGathered = new List<string>();
        private static List<string> valuablesGathered = new List<string>();
        private static List<string> monsterSoulsGathered = new List<string>();
        
        internal static void InitLocationUtils()
        {
            if(Plugin.GetConnection().session == null)
				return;

            // Need to connect to the server's callback for when this slot's checked locations is updated externally
            // This could happen from a Collect, send_location command, etc.

            // Avoid duplicate callback attaches
            Plugin.GetConnection().session.Locations.CheckedLocationsUpdated -= OnCheckedLocationsUpdated;
            Plugin.GetConnection().session.Locations.CheckedLocationsUpdated += OnCheckedLocationsUpdated;

            // Grab the Server's list of item's we're supposed to have
            LocationUtils.SyncServerLocationsToSave(); 

        }

        internal static void TeardownLocationUtils()
        {
            if(Plugin.GetConnection().session == null)
				return;
            
            Plugin.GetConnection().session.Locations.CheckedLocationsUpdated -= OnCheckedLocationsUpdated;
        }

        public static List<long> GetLocationsChecked()
        {
            return LocationUtils.locationsChecked;
        }

        public static void AddLocationChecked(long locationID)
        {
            if (Plugin.connection.session == null || !SemiFunc.IsMasterClientOrSingleplayer())
            {
                return;
            }
            
            locationsChecked.Add(locationID);

            string locName = Plugin.connection.session.Locations.GetLocationNameFromId(locationID);

            if (locName.Contains("Pelly"))
            {
                LocationUtils.AddPellyGathered(locName);
            }

            if (locName.Contains("Valuable"))
            {
                LocationUtils.AddValuableGathered(LocationUtils.ValuableIDToName(locationID));
            }

            if (locName.Contains("Soul"))
            {
                LocationUtils.AddMonsterSoulGathered(LocationUtils.MonsterSoulIDToName(locationID));
            }
        }

        public string GetLocationName(long id)
        {
            return Plugin.GetConnection().session.Locations.GetLocationNameFromId(id);
        }

        public long GetLocationID(string name)
        {
            return Plugin.GetConnection().session.Locations.GetLocationIdFromName("R.E.P.O", name);
        }

        // Server and Packet related functionality
        //
        //

        // Use this when the player completes a location and needs to update the server
        public static void ActivateCheck(long locationID)
        {
            if (!LocationUtils.GetLocationsChecked().Contains(locationID))
            {
                LocationUtils.AddLocationChecked(locationID);

                if (ArchipelagoConnection.connected /*&& false*/) // Debug flag for testing
                {   try
                    {
                        Plugin.GetConnection().session.Locations.CompleteLocationChecksAsync(locationID); // throws error if socket is disconnected
                        CompleteLocationLogOutput(locationID);

                        ChecksListMenuBuilder.RefreshPage();
                    }
                    catch
                    {
                        Plugin.Logger.LogWarning("Some Locations were not able to be sent to the server at this time, most likely due to a connection issue. They will be resent when the connection is restored");
                        MarkCheckForResend(locationID);
                    }
                }

                // If the player activates a check while disconnected, we need to save it and requeue when the connection is restored
                else
                {   
                    Plugin.Logger.LogWarning("Some Locations were not able to be sent to the server at this time, most likely due to a connection issue. They will be resent when the connection is restored");
                    MarkCheckForResend(locationID);
                }
            }
        }
        
        public static async Task ResendUnsentChecks()
        {
            if(APSave.GetNextUnsentCheckId() != -1)
            {
                Plugin.Logger.LogInfo("Sending checks that were activated while disconnected");
                while(APSave.GetNextUnsentCheckId() != -1)
                {
                    long locationID = APSave.GetNextUnsentCheckId();
                    
                    if (!LocationUtils.GetLocationsChecked().Contains(locationID))
                        LocationUtils.AddLocationChecked(locationID);

                    try
                    {
                        await Plugin.GetConnection().session.Locations.CompleteLocationChecksAsync(locationID); // throws error if socket is disconnected
                        CompleteLocationLogOutput(locationID);
                        APSave.RemoveUnsentCheck(locationID);

                        ChecksListMenuBuilder.RefreshPage();
                    }
                    catch (Exception ex)
                    {
                        Plugin.Logger.LogWarning($"Failed to resend location {locationID}: {ex}");
                        break;
                    }
                }
            }
        }

        private static void CompleteLocationLogOutput(long locationID)
        {
            if (APSave.saveData.locationsScouted.ContainsKey(locationID))
            {
                SerializableItemInfo networkItem = APSave.saveData.locationsScouted[locationID];
                var connection = Plugin.GetConnection();
                var session = connection.session;
                var receiver = session.Players.GetPlayerName(networkItem.Player);

                Plugin.Logger.LogInfo("Sent " + networkItem.ItemName + " at " + networkItem.LocationName + " for " + receiver);
            }
            else
            {
                // This should never be the case, all our items should be scouted already, but just in case
                Plugin.GetConnection().session.Locations.ScoutLocationsAsync(locationID).ContinueWith(locationInfoPacket =>
                {
                    foreach (ItemInfo itemInfo in locationInfoPacket.Result.Values)
                    {
                        SerializableItemInfo networkItem = itemInfo.ToSerializable();
                        var itemName = networkItem.ItemName;
                        var location = networkItem.LocationName;
                        var receiver = Plugin.GetConnection().session.Players.GetPlayerName(networkItem.Player);
                        Plugin.Logger.LogInfo("Sent " + itemName + " at " + location + " for " + receiver);
                    }
                });
            }
        }
        
        private static void MarkCheckForResend(long locationID)
        {
            // APSaveData is used so if the player quits the game while disconnected, we can write the unactivated checks to a file
            // We'll read in those checks and send them once the player does another TryConnect
            APSave.AddUnsentCheck(locationID);
        }

        public static void SyncServerLocationsToSave()
        {
            // Populate our cached completed locations from the server's master list

            if (!ArchipelagoConnection.connected)
                return;

            var locationsChecked = Plugin.connection.session.Locations.AllLocationsChecked;
            foreach (var serverLocation in locationsChecked)
            {
                //Plugin.Logger.LogDebug("Syncing item:" + serverLoc);

                if (!LocationUtils.GetLocationsChecked().Contains(serverLocation))
                {
                    LocationUtils.AddLocationChecked(serverLocation);
                }

                string locName = Plugin.connection.session.Locations.GetLocationNameFromId(serverLocation);

                if (locName.Contains("Pelly"))
                {
                    LocationUtils.AddPellyGathered(locName);
                }

                if (locName.Contains("Valuable"))
                {
                    LocationUtils.AddValuableGathered(LocationUtils.ValuableIDToName(serverLocation));
                }

                if (locName.Contains("Soul"))
                {
                    LocationUtils.AddMonsterSoulGathered(LocationUtils.MonsterSoulIDToName(serverLocation));
                }
            }
        }

        private static void OnCheckedLocationsUpdated(ReadOnlyCollection<long> newCheckedLocations)
        {
            // This callback happens on the AP thread. To prevent threading issues, send it to the main thread right away
            MainThreadDispatcher.Enqueue(() =>
            {
                foreach (long locationId in newCheckedLocations)
                {
                    ReceiveLocation(locationId);
                }
            });
        }

        // Use this when the server completes a location for us
        public static void ReceiveLocation(long locationID)
        {
            if (!LocationUtils.locationsChecked.Contains(locationID))
            {
                Plugin.Logger.LogInfo("Received Location " + Plugin.connection.session.Locations.GetLocationNameFromId(locationID));
                
                LocationUtils.AddLocationChecked(locationID);

                ChecksListMenuBuilder.RefreshPage();
            }
        }

        // Pelly Specific
        //
        //
        public static string GetPellyFullLocationName(string pellyType, string levelName = null)
        {
            if (!new[] { LocationNames.standard_pelly, LocationNames.glass_pelly, LocationNames.gold_pelly }.Contains(pellyType))
            {
                Plugin.Logger.LogError("Invalid Pelly Type " + pellyType + " passed to GetPellyFullLocationName function. Report this error to a dev");
                return "";
            }

            if(levelName == null)
            {
                levelName = GetFullLevelNameFromRunManagerCurrentLevel();
            }

            return levelName + " " + pellyType;
        }

        public static string GetPellyFullLocationNameFromSpanwedPrefabName(string prefabName, string levelName = null)
        {
            string trimmedName = prefabName.Replace("(Clone)", "").Replace("Valuable", "").Replace("Statue", "").Trim();
            return GetPellyFullLocationName(trimmedName, levelName);
        }

        internal static List<string> GetPellysGathered()
        {
            return pellysGathered;
        }

        internal static void SetPellysGathered(List<string> newPellysGathered)
        {
            pellysGathered = newPellysGathered;
        }

        public static void AddPellyGathered(string name)
        {
            if (Plugin.connection.session == null || !SemiFunc.IsMasterClientOrSingleplayer())
            {
                return;
            }

            if (!pellysGathered.Contains(name))
            {
                pellysGathered.Add(name);
            }
        }

        public static bool WasPellyGathered(string pellyType, string level)
        {
            return WasPellyGathered(GetPellyFullLocationName(pellyType, level));
        }

        public static bool WasPellyGathered(string pellyLocationName)
        {
            return pellysGathered.Contains(pellyLocationName);
        }


        // Valuable Specific
        //
        //
        public static List<string> GetValuablesGathered()
        {
            return valuablesGathered;
        }

        public static void SetValuablesGathered(List<string> newValuablesGathered)
        {
            valuablesGathered = newValuablesGathered;
        }

        public static void AddValuableGathered(string name)
        {
            name = LocationUtils.GetBaseName(name);
            if (Plugin.connection.session == null || !SemiFunc.IsMasterClientOrSingleplayer())
            {
                return;
            }
            if (!valuablesGathered.Contains(name))
            {
                valuablesGathered.Add(name);
            }
        }

        public static bool WasValuableGathered(string name)
        {
            name = LocationUtils.GetBaseName(name);
            return valuablesGathered.Contains(name);
        }

        // Monster Soul Specific        
        //
        //
        public static List<string> GetMonsterSoulsGathered()
        {
            return monsterSoulsGathered;
        }

        public static void SetMonsterSoulsGathered(List<string> newMonsterSoulsGathered)
        {
            monsterSoulsGathered = newMonsterSoulsGathered;
        }

        public static void AddMonsterSoulGathered(string name)
        {
            name = LocationUtils.GetBaseName(name);
            if (Plugin.connection.session == null || !SemiFunc.IsMasterClientOrSingleplayer())
            {
                return;
            }
            if (!monsterSoulsGathered.Contains(name))
            {
                monsterSoulsGathered.Add(name);
            }
        }

        public static bool WasMonsterSoulGathered(string name)
        {
            name = LocationUtils.GetBaseName(name);
            return monsterSoulsGathered.Contains(name);
        }

        // Internal Bits
        //
        //
        const int baseID = 75912022;
        public const int pellyOffset = 101;
        public const int valuableOffset = 200;
        public const int monsterOffset = 500;

        public static string GetBaseName(string name)
        {
            name = name.Replace("Valuable ", "").Replace("(Clone)", "");
            foreach (string level in LocationNames.all_levels_short)
            {
                name = name.Replace($"{level} ", "");
            }
            return name;
        }
      
        public static long MonsterSoulNameToID(string name)
        {
            long id = 0;
            name = GetBaseName(name);

            id = LocationNames.all_monster_souls.IndexOf(name);

            if (id == -1)
            {
                Plugin.Logger.LogWarning($"{name}'s id not found");
                id = 0;
            }
            else
            {
                id += monsterOffset;
            }

            return baseID + id;
        }

        public static string MonsterSoulIDToName(long id)
        {
            id -= baseID;
            id -= monsterOffset;
            return LocationNames.all_monster_souls[(int)id];
        }

        public static long ValuableNameToID(string name)
        {
            long id = 0;
            name = GetBaseName(name);

            id = LocationNames.all_valuables.IndexOf(name);

            if (id == -1)
            {
                Plugin.Logger.LogWarning($"{name}'s id not found");
                id = 0;
            }
            else
            {
                id += valuableOffset;
            }

            return baseID + id;
        }

        public static string ValuableIDToName(long id)
        {
            id -= baseID;
            id -= valuableOffset;
            return LocationNames.all_valuables[(int)id];
        }

        public static long PellyNameToID(string name)
        {
            int offset = LocationNames.all_pellys.IndexOf(name) ;
            if(offset == -1)
                Plugin.Logger.LogError($"{name}'s id not found");
            return baseID + pellyOffset + offset;
        }

        public static long ShopItemToID(string name)
        {
            if (name.Any(Char.IsDigit))
            {
                name = new string(name.Where(x => char.IsDigit(x)).ToArray());
                int offset = int.Parse(name);
                return baseID + offset;
            }
            else
            {
                return 0;
            }
        }

        public static long RemoveBaseId(long id)
        {
            return id - baseID;
        }

        public static long AddBaseId(long id)
        {
            return id + baseID;
        }

        public static string GetFullLevelNameFromRunManagerCurrentLevel()
        {
            // Only used in actual Maps. Calling from lobby or main menu returns empty string

            Plugin.Logger.LogInfo("GetFullLevelNameFromRunManagerCurrentLevel called in level : " + RunManager.instance.levelCurrent.NarrativeName);
                
            int i = 0;
            foreach(string levelName in LocationNames.all_levels)
            {
                Plugin.Logger.LogInfo("checking: " + levelName);
                if (RunManager.instance.levelCurrent.NarrativeName == levelName)
                    break;

                ++i;
            }
            
            if(i >= LocationNames.all_levels.Count)
                return "";
            else
                return LocationNames.all_levels[i];            
        }

        public static string GetFullLevelNameFromShortLevelName(string inShortLevelName)
        {
            if(LocationNames.all_levels_short.Count != LocationNames.all_levels.Count)
            {
                Plugin.Logger.LogError("Internal Level Name shorthand and full name mismatch. Please report this error to the AP Dev(s)");
                return "";
            }

            int i = 0;
            foreach(string shorthandLevelName in LocationNames.all_levels_short)
            {
                if (inShortLevelName == shorthandLevelName)
                    break;

                ++i;
            }
            
            if(i >= LocationNames.all_levels_short.Count)
                return "";
            else
                return LocationNames.all_levels[i];            
        }

        public static List<long> GetLocationsMatchingPrefix(string prefix)
        {
            return Plugin.connection.session.Locations.AllLocations
                .Where(id => Plugin.connection.session.Locations
                    .GetLocationNameFromId(id)
                    .StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }
    }
}