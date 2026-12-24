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
        public static string LocalEnergyDataStorageKey = Plugin.apSlot + "-Energy";
		private static int CachedTruckEnergyCharge = 0; // cached values to prevent timeouts
		
		internal static void InitEnergyUtils() 
        {
			// Prevent duplicate subscriptions if initialized more than once.
			Plugin.GetConnection().session.DataStorage[EnergyUtils.LocalEnergyDataStorageKey].OnValueChanged -= OnTruckEnergyUpdatedExternallyCallback;
			Plugin.GetConnection().session.DataStorage[EnergyUtils.LocalEnergyDataStorageKey].OnValueChanged += OnTruckEnergyUpdatedExternallyCallback;

			// Set the defaults only if the key/value doesn't already exist.
			Plugin.GetConnection().session.DataStorage[EnergyUtils.LocalEnergyDataStorageKey].Initialize(10);
			Plugin.GetConnection().session.DataStorage[LocalEnergyDataStorageKey].GetAsync().ContinueWith(task =>
			{
				CachedTruckEnergyCharge = task.Result.ToObject<int>();
			});

			Plugin.Logger.LogDebug("EnergyUtils data storage initialized and callback registered.");	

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

			Plugin.GetConnection().session.DataStorage[EnergyUtils.LocalEnergyDataStorageKey].OnValueChanged -= OnTruckEnergyUpdatedExternallyCallback;

			if (EnergyLinkUtils.EnergyLinkEnabled())
			{
				EnergyLinkUtils.TeardownEnergyLink();
			}
        }
	
		public static void OnTruckEnergyUpdatedExternallyCallback(JToken originalValue, JToken newValue, Dictionary<string, JToken> additionalArguments)
		{
			// Currently the only real way this gets called is two people playing on the same slot
			// but I'm leaving it in for the possibility of making traps and fun bits later

			// Callback is received on an AP side thread, send this to the Main Thread so we don't block
			MainThreadDispatcher.Enqueue(() =>
			{
				if(EnergyUtils.CachedTruckEnergyCharge == newValue.ToObject<int>())
					return;

				Plugin.Logger.LogDebug("Truck Energy value updated from outside source, running callback");
				
				EnergyUtils.CachedTruckEnergyCharge = newValue.ToObject<int>();
				
				EnergyLinkMenuBuilder.UpdateAllText();

				// Only the master client hooks up this callback so this should be the case anyway, but better safe than sorry
				if(SemiFunc.IsMultiplayer() && SemiFunc.IsMasterClient())
				{
					
					Plugin.customRPCManager.CallUpdateChargingStationCharge(Plugin.customRPCManagerObject, EnergyUtils.CachedTruckEnergyCharge);
				}
				else if(SemiFunc.IsMasterClientOrSingleplayer()) // Single Player
				{
					UpdateChargingStationCharge(EnergyUtils.CachedTruckEnergyCharge);
				}
			});
		}

		public static void UpdateChargingStationCharge(int newCharge)
		{
			// refer to https://thunderstore.io/c/repo/p/Jettcodey/Extract_Crystals_In_Levels/source/ for guidance
			// TODO check that visual and multiplayer connections work with this 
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
			if(updatedEnergy < 0 )
				return false;

			// This will prevent the DataStorage callback from doing a second update in that thread, which could cause deadlocks
			EnergyUtils.CachedTruckEnergyCharge = updatedEnergy;
			RepoAP.Plugin.connection.session.DataStorage[EnergyUtils.LocalEnergyDataStorageKey] = updatedEnergy;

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

		public static void DEBUG_SetTruckEnergy_DataStorage(int amount)
        {
            RepoAP.Plugin.connection.session.DataStorage[EnergyUtils.LocalEnergyDataStorageKey] = amount;
        }

        public static void DEBUG_SetTruckEnergy_LocalClient(int amount)
        {
            AddEnergyToTruck(amount - EnergyUtils.CachedTruckEnergyCharge);
        }
	
	}
}
