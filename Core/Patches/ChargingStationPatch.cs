
using HarmonyLib;
using RepoAP.APLinks;
using UnityEngine;
using Archipelago.MultiClient.Net.Enums;

namespace RepoAP
{
    [HarmonyPatch(typeof(ChargingStation), "Start")]
    public static class ChargingStationStartPatch
    {
        // Stores the charge before the original Start() runs.
        private class StartState
        {
            public bool HasSavedCharge;
            public int SavedCharge;
        }

        [HarmonyPrefix]
        private static void Prefix(out StartState __state)
        {
            __state = new StartState();

            if (StatsManager.instance != null &&
                StatsManager.instance.runStats != null)
            {
                __state.HasSavedCharge =
                    StatsManager.instance.runStats.TryGetValue(
                        "chargingStationChargeTotal",
                        out __state.SavedCharge
                    );
            }
        }

        [HarmonyPostfix]
        private static void Postfix(
            StartState __state,
            ref int ___chargeTotal,
            ref float ___chargeFloat,
            ref int ___chargeSegmentCurrent,
            ref float ___chargeScale,
            ref float ___chargeScaleTarget,
            Transform ___chargeBar,
            Vector3 ___chargeBarMaxScale,
            int ___chargeSegments)
        {
            // Mod value is authoritative.
            int savedCharge = EnergyUtils.GetTruckEnergy();

            // Restore the saved charge.
            ___chargeTotal = savedCharge;

            // Update the game's saved statistic.
            StatsManager.instance.runStats["chargingStationChargeTotal"] = savedCharge;

            // Recalculate the charging station's internal values.
            ___chargeFloat = (float)savedCharge / 100f;

            ___chargeSegmentCurrent = Mathf.RoundToInt(
                ___chargeFloat * ___chargeSegments
            );

            ___chargeScale = ___chargeFloat;

            ___chargeScaleTarget = ___chargeSegments != 0
                ? (float)___chargeSegmentCurrent / ___chargeSegments
                : 0f;

            // Update the charge bar visually.
            if (___chargeBar != null)
            {
                ___chargeBar.localScale = new Vector3(
                    ___chargeScale * ___chargeBarMaxScale.x,
                    ___chargeBarMaxScale.y,
                    ___chargeBarMaxScale.z
                );
            }
        }
    }

    [HarmonyPatch(typeof(ChargingStation), "ChargeItems")]
    public static class ChargingStationChargeItemsPatch
    {
        [HarmonyPostfix]
        private static void Postfix(ChargingStation __instance, float __result)
        {
            if (!SemiFunc.IsMasterClientOrSingleplayer()) 
                return;

            // Only update if charge was actually consumed.
            if (__result <= 0f)
                return;

            // The charging station's energyTotal caps at 100, but our local storage can go over that. Need to normalize so we can detect when to actually update
            int energyNormalized;
            if(EnergyUtils.GetTruckEnergy() > 100)
            {
                energyNormalized = 100;
            }
            else
            {
                energyNormalized = EnergyUtils.GetTruckEnergy();
            }

            //Plugin.Logger.LogDebug("energyNormalized: "+ energyNormalized.ToString() + ", charTotal rounded up: " + Mathf.CeilToInt(__instance.chargeTotal).ToString());
            if (energyNormalized == (__instance.chargeTotal + 1)) // Cummulative energy consumed must be at least 1 to avoid wonk)
            {
                return;
            }

            //Plugin.Logger.LogDebug("Charging Station lost charge, updating Local Session DataStorage...");
            EnergyUtils.AddEnergyToTruck(-1);
        }
    }
}
