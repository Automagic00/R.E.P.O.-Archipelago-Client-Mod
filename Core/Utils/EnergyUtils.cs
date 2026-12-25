using Archipelago.MultiClient.Net;
using Newtonsoft.Json.Linq;
using Photon.Pun;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace RepoAP.APLinks {

	public class EnergyUtils
	{
		// While we could use the APSave value for this, it's better practice to use that value as a one time read when initializing and maintain a separate copy
		// Whenever we update the Cached var here, we also save the ap save data file but we aren't blocked by that file write and don't have to worry about a desync after the initial load
        private static int CachedTruckEnergyCharge = 0; 

		
		internal static void InitEnergyUtils() 
        {
			CachedTruckEnergyCharge = APSave.GetTruckEnergy();

			Plugin.Logger.LogDebug("EnergyUtils initialized");	

			if (EnergyLinkUtils.EnergyLinkEnabled())
			{
				EnergyLinkUtils.InitEnergyLink();
			}
		}

		internal static void TeardownEnergyUtils() 
        {
			// There's currently no way to call this function outside of debuging
			if(Plugin.GetConnection().session == null)
				return;

			if (EnergyLinkUtils.EnergyLinkEnabled())
			{
				EnergyLinkUtils.TeardownEnergyLink();
			}
        }
	
		public static void UpdateChargingStationCharge(int newCharge)
		{
			// refer to https://thunderstore.io/c/repo/p/Jettcodey/Extract_Crystals_In_Levels/source/ for guidance
			Plugin.Logger.LogDebug("UpdateChargingStationCharge called");

			try 
			{
				// Update Charge Station save value
				StatsManager.instance.runStats["chargingStationChargeTotal"] = newCharge;
				StatsManager.instance.runStats["chargingStationCharge"] = newCharge;

				// Update Charge Station Visually (if loaded)
				ChargingStation chargingStation = ChargingStation.instance;
				if (chargingStation != null) 
				{
                    chargingStation.ChargingStationSegmentChangedRPC((byte)newCharge);

                    chargingStation.chargeInt = newCharge / 10;
                    chargingStation.chargeTotal = newCharge;
                    chargingStation.chargeFloat = (float)newCharge / 100f;
                    chargingStation.chargeSegmentCurrent = Mathf.RoundToInt((float)newCharge / 100f * 40f);
                    chargingStation.chargeScaleTarget = (float)newCharge / 100f;
                }

				Plugin.Logger.LogDebug("UpdateChargingStationCharge completed successfully");
			}

			catch (Exception ex) {
				Plugin.Logger.LogError(ex);
			}
		}

		internal static bool AddEnergyToTruck(int amount)
		{
			// AddEnergy is for energy changes from local client updates
			int updatedEnergy = EnergyUtils.CachedTruckEnergyCharge + amount;

			// Value cannot go negative
			if(updatedEnergy < 0)
			{
				if(updatedEnergy != 0) 	// Set it to zero if it's not already
					updatedEnergy = 0;
				else
					return false;
			}

			EnergyUtils.CachedTruckEnergyCharge = updatedEnergy;
			APSave.SaveTruckEnergy(EnergyUtils.CachedTruckEnergyCharge);
			
			// Update visuals
			EnergyLinkMenuBuilder.UpdateAllText();
			if(SemiFunc.IsMultiplayer() && SemiFunc.IsMasterClient())
			{
				Plugin.customRPCManager.CallUpdateChargingStationCharge(Plugin.customRPCManagerObject, CachedTruckEnergyCharge);
			}
			else if(SemiFunc.IsMasterClientOrSingleplayer()) // Single Player
			{
				UpdateChargingStationCharge(EnergyUtils.CachedTruckEnergyCharge);
			}

			return true;
		}

		internal static int GetTruckEnergy()
		{
			return CachedTruckEnergyCharge;
		}

		public static void DEBUG_SetTruckEnergy_LocalClient(int amount)
        {
			AddEnergyToTruck(amount - EnergyUtils.CachedTruckEnergyCharge);
        }
	
	}
}
