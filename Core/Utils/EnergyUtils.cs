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
		private static int CachedTruckEnergyCharge = 0; // cached values to prevent deadlocks from the callback threads
		
		internal static void InitEnergyUtils(ArchipelagoSession session) 
        {
			// Prevent duplicate subscriptions if initialized more than once.
			session.DataStorage[EnergyUtils.LocalEnergyDataStorageKey].OnValueChanged -= OnTruckEnergyUpdatedExternallyCallback;
			session.DataStorage[EnergyUtils.LocalEnergyDataStorageKey].OnValueChanged += OnTruckEnergyUpdatedExternallyCallback;

			// Set the defaults only if the key/value doesn't already exist.
			session.DataStorage[EnergyUtils.LocalEnergyDataStorageKey].Initialize(10);
			session.DataStorage[LocalEnergyDataStorageKey].GetAsync().ContinueWith(task =>
			{
				CachedTruckEnergyCharge = task.Result.ToObject<int>();
			});

			Plugin.Logger.LogDebug("EnergyUtils data storage initialized and callback registered.");	

			if (EnergyLinkUtils.EnergyLinkEnabled())
			{
				EnergyLinkUtils.InitEnergyLink(session);
			}
		}

		internal static void TeardownEnergyUtils(ArchipelagoSession session) 
        {
			// There's currently no way to call this function outside of debuging
			if(session == null)
				return;

			session.DataStorage[EnergyUtils.LocalEnergyDataStorageKey].OnValueChanged -= OnTruckEnergyUpdatedExternallyCallback;

			if (EnergyLinkUtils.EnergyLinkEnabled())
			{
				EnergyLinkUtils.TeardownEnergyLink(session);
			}
        }
	
		public static void OnTruckEnergyUpdatedExternallyCallback(JToken originalValue, JToken newValue, Dictionary<string, JToken> additionalArguments)
		{
			// Currently the only real way this gets called is two people playing on the same slot
			// But I'm leaving it in for the possibility of making traps and fun bits later

			Plugin.Logger.LogDebug("OnTruckEnergyUpdatedExternallyCallback called");

			// Callback is received on an AP side thread, send this to the Main Thread so we don't block
			MainThreadDispatcher.Enqueue(() =>
			{
				if(EnergyUtils.CachedTruckEnergyCharge == newValue.ToObject<int>())
					return;

				//Plugin.Logger.LogDebug("Truck Energy value updated from outside source, running callback");
				Plugin.Logger.LogInfo("Truck Energy value updated from outside source, running callback");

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
					PhotonView component = ((Component)chargingStation).GetComponent<PhotonView>();
					if ((UnityEngine.Object)(object)component != (UnityEngine.Object)null) {
						MethodInfo method = typeof(ChargingStation).GetMethod("ChargingStationSegmentChangedRPC", BindingFlags.Instance | BindingFlags.NonPublic);
						if (method != null) {
							method.Invoke(chargingStation, new object[2] 
							{ 
								(byte)(newCharge),
								default(PhotonMessageInfo)
							});
						}
					}
					FieldInfo field = typeof(ChargingStation).GetField("chargeInt", BindingFlags.Instance | BindingFlags.NonPublic);
					if (field != null) {
						field.SetValue(chargingStation, newCharge / 10);
					}
					FieldInfo field2 = typeof(ChargingStation).GetField("chargeTotal", BindingFlags.Instance | BindingFlags.NonPublic);
					if (field2 != null) {
						field2.SetValue(chargingStation, newCharge);
					}
					FieldInfo field3 = typeof(ChargingStation).GetField("chargeFloat", BindingFlags.Instance | BindingFlags.NonPublic);
					if (field3 != null) {
						field3.SetValue(chargingStation, (float)newCharge / 100f);
					}
					FieldInfo field4 = typeof(ChargingStation).GetField("chargeSegmentCurrent", BindingFlags.Instance | BindingFlags.NonPublic);
					if (field4 != null) {
						field4.SetValue(chargingStation, Mathf.RoundToInt((float)newCharge / 100f * 40f));
					}
					FieldInfo field5 = typeof(ChargingStation).GetField("chargeScaleTarget", BindingFlags.Instance | BindingFlags.NonPublic);
					if (field5 != null) {
						field5.SetValue(chargingStation, (float)newCharge / 100f);
					}
				}

				Plugin.Logger.LogDebug("UpdateChargingStationCharge completed successfully");
			}

			catch (Exception ex) {
				Debug.LogException(ex);
			}
		}

		internal static bool AddEnergyToTruck(int amount)
		{
			// AddEnergy is for energy changes from local client updates

			int currEnergy = RepoAP.Plugin.connection.session.DataStorage[EnergyUtils.LocalEnergyDataStorageKey].To<int>();

			// Value cannot go negative
			if(currEnergy + amount < 0 )
				return false;

			// This will prevent the DataStorage callback from doing a second update in that thread, which could cause deadlocks
			EnergyUtils.CachedTruckEnergyCharge = currEnergy  + amount;
			RepoAP.Plugin.connection.session.DataStorage[EnergyUtils.LocalEnergyDataStorageKey] += amount;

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
