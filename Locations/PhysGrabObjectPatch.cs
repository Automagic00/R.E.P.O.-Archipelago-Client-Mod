using System;
using System.Collections.Generic;
using System.Text;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Models;
using HarmonyLib;
using Photon.Pun;
using UnityEngine;
using static ModulePropSwitch;


namespace RepoAP
{
    [HarmonyPatch(typeof(PhysGrabObject))]
    class PhysGrabObjectPatch
    {
        [HarmonyPatch(nameof(PhysGrabObject.GrabStarted)), HarmonyPostfix]
        static void OrbInfoTextEnabler(PhysGrabObject __instance)
        {
            const string poscol = "#67a9cf";
            const string negcol = "#ef8a62";
            //const string hintedcol = "#edf03c";   // for eventual use if we want to show that a location is hinted
            const string unknowncol = "#9c9c9c";

            const string prog_color = "#AF99EF";
            const string useful_color = "#6D8BE8";
            const string filler_color = "#00EEEE";
            const string trap_color = "#FA8072";

            string name = __instance.gameObject.name;

            bool hasSoul = name.Contains("Soul");
            bool hasValuable = name.Contains("Valuable");
            bool hasPelly = name.Contains("Pelly");
            bool isSurplus = name.Contains("Surplus");
            bool isComsetic = name.Contains("Cosmetic");

            if (!isSurplus && (hasSoul || hasValuable || hasPelly || isComsetic))
            {
                string label = "";

                if (Plugin.connection.session != null || !SemiFunc.IsMasterClientOrSingleplayer())
                {
                    
                    long id = -1;
                    bool wasCollected = false;
                    bool huntObjective = false;

                    if(hasSoul)
                    {
                        id = LocationUtils.MonsterSoulNameToID(name);
                        wasCollected = LocationUtils.WasMonsterSoulGathered(name);
                        huntObjective = APSave.saveData.monsterHunt;
                    }
                    else if(hasPelly)
                    {
                        id = LocationUtils.PellyNameToID(LocationUtils.GetPellyFullLocationNameFromSpanwedPrefabName(name));
                        wasCollected = LocationUtils.WasPellyGathered(LocationUtils.GetPellyFullLocationNameFromSpanwedPrefabName(name));
                        huntObjective = APSave.saveData.pellySpawning;
                    }
                    else if (hasValuable)
                    {
                        id = LocationUtils.ValuableNameToID(name);
                        wasCollected = LocationUtils.WasValuableGathered(name);
                        huntObjective = APSave.saveData.valuableHunt;
                    }

                    SerializableItemInfo iInfo = APSave.GetScoutedLocation(id);

                    // Only display "EXTRACTED" when we are hunting the item class
                    if (huntObjective && wasCollected)
                    {
                        label = $"<br><color={poscol}>extracted";
                    }
                    else if (huntObjective && iInfo == null)
                    {
                        label = $"<br><color={negcol}>not extracted";
                    }
                    else if (wasCollected && iInfo != null)
                    {
                        label = $"<br><color={poscol}>found";
                    }
                    else if (!wasCollected && iInfo != null)
                    {
                        try
                        {
                            string colorString;
                            if (iInfo.Flags.HasFlag(ItemFlags.Advancement))
                                colorString = prog_color;
                            else if (iInfo.Flags.HasFlag(ItemFlags.NeverExclude))
                                colorString = useful_color;
                            else if (iInfo.Flags.HasFlag(ItemFlags.Trap))
                                colorString = trap_color;
                            else colorString = filler_color;
                            label = $"<br><color=#ffffff>{iInfo.Player}'s <color={colorString}>{iInfo.ItemName}";
                        }
                        catch (Exception e)
                        {
                            Plugin.Logger.LogWarning($"OrbInfoTextEnabler: {e.Message}");
                            label = $"<br><color={unknowncol}>unknown";
                        }
                    }
                }

                name = LocationUtils.GetBaseName(name);
                SemiFunc.UIItemInfoText(null, $"{name}{label}");
            }
        }
    }
}
