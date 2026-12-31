using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using Archipelago.MultiClient.Net.Enums;
using Archipelago.MultiClient.Net.Models;
using HarmonyLib;
using Photon.Pun;
using RepoAP.Core;
using UnityEngine;
using static SemiFunc;

namespace RepoAP
{
	[HarmonyPatch(typeof(PunManager),"Start")]
	class ItemNumberTracker
    {
		[HarmonyPostfix]
		static void SetNumber()
        {
			Plugin.Logger.LogInfo("Current Level: " + (RunManager.instance.levelCurrent.name));
			if (RunManager.instance.levelCurrent.name.Contains("Menu") || RunManager.instance.levelCurrent.name.Contains("Splash"))
            {
				return;
            }
			Plugin.LastShopItemChecked = 0;
			APSave.UpdateAvailableShopItems();
        }
    }

    [HarmonyPatch(typeof(ShopManager), nameof(ShopManager.GetAllItemsFromStatsManager))]
    class CreateShopItemListPatch
    {
        static bool IsItemUnlockedInMultiworld(Item itemToCheck)
        {
            if (itemToCheck.itemType == SemiFunc.itemType.item_upgrade)
            {
                Plugin.Logger.LogDebug($"Item '{itemToCheck.itemName}' is an upgrade and always able to spawn");
                return true;
            }
            else if (itemToCheck.itemName.Contains("Health Pack"))
            {
                if (itemToCheck.itemName.Contains("Large") && !APSave.IsItemReceived(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.progressive_health]), 3)) return false;
                if (itemToCheck.itemName.Contains("Medium") && !APSave.IsItemReceived(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.progressive_health]), 2)) return false;
                if (itemToCheck.itemName.Contains("Small") && !APSave.IsItemReceived(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.progressive_health]), 1)) return false;
                Plugin.Logger.LogDebug($"Item '{itemToCheck.itemName}' is unlocked and able to spawn");
                return true;
            }
            if (!ItemData.itemNameToID.TryGetValue(itemToCheck.itemName + " Unlock", out long itemID))     // if an item is not in our item data table, we can assume it's not known by AP and should be left alone
            {
                if (itemToCheck.itemName.Equals("Duct Taped Grenades")) itemID = ItemData.itemNameToID[ItemNames.duct_taped_grenade];  // temporary fix for incorrect name
                else if (itemToCheck.itemName.Equals("POCKET C.A.R.T.")) itemID = ItemData.itemNameToID[ItemNames.pocket_cart];  // temporary fix for incorrect name
                else if (itemToCheck.itemName.Equals("Extraction Tracker")) itemID = ItemData.itemNameToID[ItemNames.extraction_detector];  // temporary fix for incorrect name
                else if (itemToCheck.itemName.Equals("Shockwave Grenade")) itemID = ItemData.itemNameToID[ItemNames.shock_grenade];  // temporary fix for incorrect name
                else if (itemToCheck.itemName.Equals("Valuable Tracker")) itemID = ItemData.itemNameToID[ItemNames.valuable_detector];  // temporary fix for incorrect name
                else
                {
                    Plugin.Logger.LogDebug($"Item '{itemToCheck.itemName}' not found in AP data table");
                    return true;
                }
            }
            if (APSave.IsItemReceived(ItemData.AddBaseId(itemID)))
            {
                Plugin.Logger.LogDebug($"Item '{itemToCheck.itemName}' is unlocked and able to spawn");
                return true;
            }
            Plugin.Logger.LogDebug($"Item '{itemToCheck.itemName}' is not unlocked and will not spawn");
            return false;
        }

        /*
         * Goes through every shop item list and removes items that haven't been unlocked yet,
         * then moves all secret room items to the regular shelf (for logic reasons) and let the secret shop have illegal items.
         */
        [HarmonyPostfix]
        static void RemoveLockedItemsFromShopPool(ShopManager __instance)
        {
            if (SemiFunc.IsNotMasterClient())
                return;
            List<Item> allPotentialItems = [.. ShopManager.instance.potentialItems.Where(item => IsItemUnlockedInMultiworld(item))];    
            List<Item> allpotentialItemConsumables = [.. ShopManager.instance.potentialItemConsumables.Where(item => IsItemUnlockedInMultiworld(item))];
            List<Item> allpotentialItemUpgrades = ShopManager.instance.potentialItemUpgrades;
            List<Item> allpotentialItemHealthPacks = [.. ShopManager.instance.potentialItemHealthPacks.Where(item => IsItemUnlockedInMultiworld(item))];
            Dictionary<SemiFunc.itemSecretShopType, List<Item>> allPotentialSecretItems = [];

            foreach (var secretPair in ShopManager.instance.potentialSecretItems)
                allPotentialSecretItems[secretPair.Key] = [.. secretPair.Value.Where(item => IsItemUnlockedInMultiworld(item))];


            if (!APSave.IsItemReceived(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.energy_crystal])))
            {
                foreach (Item potShopitem in StatsManager.instance.itemDictionary.Values)
                {
                    if (!potShopitem.prefab.Prefab.TryGetComponent<ItemBattery>(out _) || allPotentialItems.Contains(potShopitem)) continue;
                    List<string> indeces = [];
                    foreach (string key in StatsManager.instance.item.Keys)
                    {
                        if (key.Contains('/'))
                        {
                            string[] strArray = key.Split('/');
                            if (strArray[0] == potShopitem.name)
                            {
                                indeces.Add(key);
                            }
                        }
                    }
                    if (indeces.Count < 1) continue;
                    int minBattery = 100;
                    foreach (string index in indeces)
                    {
                        int batteryLevel = StatsManager.instance.GetBatteryLevel(index);
                        if (batteryLevel < minBattery) minBattery = batteryLevel;
                    }
                    if (minBattery < 100)
                    {
                        // now we know that this item should spawn a duplicate
                        allPotentialItems.Add(potShopitem);
                    }
                }
            }

            if (StatsManager.instance.itemDictionary.TryGetValue(ItemNames.ap_item, out Item apitem))
            {
                if (allpotentialItemUpgrades.Count() < 6)
                {
                    List<Item> upgrades = [];
                    foreach (Item obj in StatsManager.instance.itemDictionary.Values)
                    {
                        if (obj.itemType == SemiFunc.itemType.item_upgrade && obj != apitem)
                        {
                            upgrades.Add(obj);
                        }
                    }
                    while (allpotentialItemUpgrades.Count() < 6)
                    {
                        allpotentialItemUpgrades.Add(upgrades[UnityEngine.Random.Range(0, upgrades.Count - 1)]);
                    }
                }

                int shopItemsToReplace = Math.Min(Plugin.ShopItemsAvailable.Count, allpotentialItemUpgrades.Count);
                for (int i = shopItemsToReplace - 1; i >= 0; i--)
                {
                    allpotentialItemUpgrades.RemoveAt(i);
                    allpotentialItemUpgrades.Add(StatsManager.instance.itemDictionary[ItemNames.ap_item]);
                }
            }
            else
            {
                allpotentialItemUpgrades = ShopManager.instance.potentialItemUpgrades;
                Plugin.Logger.LogError("Item Upgrade AP Item not found in itemDictionary. Archipelago items will not spawn in the store!");
            }


            ShopManager.instance.potentialItems = allPotentialItems;
            ShopManager.instance.potentialItemConsumables = allpotentialItemConsumables;
            ShopManager.instance.potentialItemUpgrades = allpotentialItemUpgrades;
            ShopManager.instance.potentialItemHealthPacks = allpotentialItemHealthPacks;
            ShopManager.instance.potentialSecretItems = allPotentialSecretItems;
        }
    }

    /*
     * Refreshes available shop items once per visit
     */
    [HarmonyPatch(typeof(PunManager), nameof(PunManager.ShopPopulateItemVolumes), argumentTypes: typeof(List<PunManager.ItemSpawn>))]
    class ApStoreItemsPatch
	{
        [HarmonyPrefix]
        static void RefreshAvailableAPShopItems()	
        {
            Plugin.Logger.LogInfo("Refreshing Available AP Shop Items");
            APSave.UpdateAvailableShopItems();
        }
    }

    [HarmonyPatch(typeof(UpgradeStand))]
    class ApUpgradeStandItemsPatch
    {
        static int apShopItemsAvailable = 0;

        [HarmonyPrefix, HarmonyPatch(nameof(UpgradeStand.SpawnNewUpgrades))]
        static void RefreshAvailableAPShopItems()
        {
            Plugin.Logger.LogInfo("Refreshing Available AP Shop Items");
            APSave.UpdateAvailableShopItems();
            apShopItemsAvailable = Plugin.ShopItemsAvailable.Count;
        }

        [HarmonyPostfix, HarmonyPatch(nameof(UpgradeStand.GetWeightedUpgradeExcluding))]
        static void NormalizeItemWeightForApItems(ref Item __result)
        {
            Plugin.Logger.LogInfo($"Ap Shop items available: {apShopItemsAvailable}");
            if (apShopItemsAvailable > 0 && UnityEngine.Random.Range(0, 2) == 1)
            {
                __result = StatsManager.instance.itemDictionary[ItemNames.ap_item];
                apShopItemsAvailable--;
            }
            else if (apShopItemsAvailable <= 0 && __result == StatsManager.instance.itemDictionary[ItemNames.ap_item])
            {
                List<Item> allUpgrades = [.. StatsManager.instance.itemDictionary.Values.Where(value =>
                        value.itemType == SemiFunc.itemType.item_upgrade && value != StatsManager.instance.itemDictionary[ItemNames.ap_item])];
                __result = allUpgrades[UnityEngine.Random.Range(0, allUpgrades.Count)];
            }
        }
    }

    [HarmonyPatch(typeof(ItemAttributes))]
    class ItemAttributesPatch
    {
        const string prog_color = "#AF99EF";
        const string useful_color = "#6D8BE8";
        const string filler_color = "#00EEEE";
        const string trap_color = "#FA8072";

        [HarmonyPostfix, HarmonyPatch(nameof(ItemAttributes.Start))]
        static void ApItemNamePatch(ref string ___itemName, ItemAttributes __instance)
        {
            if (___itemName.Contains("Archipelago"))
            {
                if (SemiFunc.IsMasterClientOrSingleplayer() && SemiFunc.RunIsShop())
                {
                    if (Plugin.ShopItemsAvailable.Count <= 0) return;
                    Plugin.Logger.LogDebug($"Assigning {___itemName} a random AP item");
                    System.Random rand = new System.Random();
                    int randomIndex = rand.Next(Plugin.ShopItemsAvailable.Count);
                    int itemID = Plugin.ShopItemsAvailable[randomIndex];
                    __instance.gameObject.name += "_Counted_" + itemID;
                    Plugin.ShopItemsAvailable.RemoveAt(randomIndex);
                    string name = __instance.gameObject.name;

                    if (!name.Any(Char.IsDigit)) return;
                    
                    name = new string(name.Where(x => char.IsDigit(x)).ToArray());

                    SerializableItemInfo itemInfo = APSave.GetScoutedShopItem(LocationUtils.AddBaseId(Int64.Parse(name)));
                    string colorString;
                    if (itemInfo.Flags.HasFlag(ItemFlags.Advancement))
                        colorString = prog_color;
                    else if (itemInfo.Flags.HasFlag(ItemFlags.NeverExclude))
                        colorString = useful_color;
                    else if (itemInfo.Flags.HasFlag(ItemFlags.Trap))
                        colorString = trap_color;
                    else colorString = filler_color;

                    string newItemName = $"{itemInfo.Player}'s <color={colorString}>{itemInfo.ItemName}";

                    if (GameManager.instance.gameMode == 1 && __instance.gameObject.GetComponent<ItemRPCs>() != null)
                    {
                        __instance.gameObject.GetComponent<ItemRPCs>().CallUpdateItemNameRPC(newItemName, __instance.gameObject);
                    }
                    else
                    {
                        __instance.itemName = newItemName;
                        __instance.RefreshLocalizations();
                    }
                }
            }
        }

        [HarmonyPostfix, HarmonyPatch(nameof(ItemAttributes.RefreshLocalizations))]
        static void ReplaceLocalizedNameOfAPItemsPatch(ref string ___cachedItemName, ref string ___itemName, ItemAttributes __instance)
        {
            if (__instance.item.name.Equals(ItemNames.ap_item)) __instance.cachedItemName = ___itemName;
        }

        [HarmonyPostfix, HarmonyPatch(nameof(ItemAttributes.GetValue))] 
        static void ApplyDuplicateItemDiscountPatch(ItemAttributes __instance)
        {
            if (!SemiFunc.IsMasterClientOrSingleplayer() || !SemiFunc.RunIsShop() || 
                APSave.IsItemReceived(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.energy_crystal])) || 
                !__instance.item.prefab.Prefab.TryGetComponent<ItemBattery>(out _)) return;
            List<string> indeces = [];
            foreach (string key in StatsManager.instance.item.Keys)
            {
                if (key.Contains('/'))
                {
                    string[] strArray = key.Split('/');
                    if (strArray[0] == __instance.item.name)
                    {
                        indeces.Add(key);
                    }
                }
            }
            if (indeces.Count < 1) return;
            int minBattery = 100;
            foreach (string index in indeces)
            {
                int batteryLevel = StatsManager.instance.GetBatteryLevel(index);
                if (batteryLevel < minBattery) minBattery = batteryLevel;
            }
            if (minBattery < 100)
            {
                // scale the price between 20% and 70% of the original depending on the amount of charge left
                __instance.ValueDiscount(0.3f + minBattery / 100f * 0.5f);
                __instance.cachedItemName = $"<sprite=48> {__instance.cachedItemName} Recharge <sprite=48>";
                if (SemiFunc.IsMultiplayer())
                    __instance.photonView.RPC("GetValueRPC", RpcTarget.Others, __instance.value);
            }
        }

    }

    [HarmonyPatch(typeof(StatsManager))]
    class PurchaseItemPatch
    {
        [HarmonyPrefix, HarmonyPatch(typeof(StatsManager), nameof(StatsManager.ItemPurchase))]
        static bool RechargeTruckItemPatch(string itemName)
        {
            if (APSave.IsItemReceived(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.energy_crystal]))) return true;
            List<string> indeces = [];
            foreach (string key in StatsManager.instance.item.Keys)
            {
                if (key.Contains('/'))
                {
                    string[] strArray = key.Split('/');
                    if (strArray[0] == itemName)
                    {
                        indeces.Add(key);
                    }
                }
            }
            if (indeces.Count < 1) return true;
            int minBattery = 100;
            string minIndex = "";
            foreach (string index in indeces)
            {
                int batteryLevel = StatsManager.instance.GetBatteryLevel(index);
                if (batteryLevel < minBattery)
                {
                    minBattery = batteryLevel;
                    minIndex = index;
                }
            }
            if (minBattery < 100)
            {
                StatsManager.instance.SetBatteryLevel(minIndex, 100);
                return false;   // we don't want normal purchase behavior here
            }
            return true;
        }
    }

}
