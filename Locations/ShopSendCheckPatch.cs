using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using RepoAP.APLinks;
using UnityEngine;
using Archipelago.MultiClient.Net.Enums;

namespace RepoAP
{
	[HarmonyPatch(typeof(ExtractionPoint), nameof(ExtractionPoint.DestroyAllPhysObjectsInShoppingList))]
    class ShopSendCheckPatch
    {
        [HarmonyPrefix]
        [HarmonyPriority(Priority.HigherThanNormal)]
        static void HandleAPShopLogicPatch(ExtractionPoint __instance)
        {
			Plugin.Logger.LogDebug("In shop logic patch");

            if (!SemiFunc.IsMasterClientOrSingleplayer()) return;

            List<ItemAttributes> itemsBought = new List<ItemAttributes>();

            foreach (ItemAttributes itemToBuy in ShopManager.instance.shoppingList)
            {
                if (!itemToBuy || !itemToBuy.GetComponent<PhysGrabObject>() || SemiFunc.StatGetRunCurrency() - itemToBuy.value < 0)
                {
                    continue;
                }
                // we only need special logic for these item types
                if (itemToBuy.item.itemType != SemiFunc.itemType.power_crystal && itemToBuy.item.name != ItemNames.ap_item) continue;

                SemiFunc.StatSetRunCurrency(SemiFunc.StatGetRunCurrency() - itemToBuy.value);

                if (itemToBuy.item.name == ItemNames.ap_item)
                {
                    Plugin.Logger.LogInfo("AP ITEM PURCHASED " + itemToBuy.name);

                    long id = LocationUtils.ShopItemToID(itemToBuy.name);
                    if (id != 0)
                    {
                        LocationUtils.ActivateCheck(id);
                    }
                }

                // Energy Crystals purchases are taken care of by Energy Utils
                else if (itemToBuy.item.itemType == SemiFunc.itemType.power_crystal)
                {
                    //Energy Crystals contain 10 energy units each
                    EnergyUtils.AddEnergyToTruck(10);
                }

                itemToBuy.GetComponent<PhysGrabObject>().DestroyPhysGrabObject();
                itemsBought.Add(itemToBuy);
            }

            foreach (ItemAttributes boughtItem in itemsBought)
            {
                ShopManager.instance.shoppingList.Remove(boughtItem);
            }
            SemiFunc.ShopUpdateCost();
        }
    }
}
