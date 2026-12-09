using Archipelago.MultiClient.Net;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Numerics;

namespace RepoAP.APLinks {

	public class EnergyLinkUtils
	{
        public static string GlobalBankDataStorageKey;

		private static BigInteger CachedGlobalBankEnergyCharge = 0; // cached values to prevent deadlocks from the callback threads
		
		internal static void InitEnergyLink(ArchipelagoSession session) 
        {
			GlobalBankDataStorageKey = "EnergyLink" + session.ConnectionInfo.Team.ToString();
                
            // Prevent duplicate subscriptions if initialized more than once
			session.DataStorage[EnergyLinkUtils.GlobalBankDataStorageKey].OnValueChanged -= OnGlobalBankEnergyUpdatedExternallyCallback;
			session.DataStorage[EnergyLinkUtils.GlobalBankDataStorageKey].OnValueChanged += OnGlobalBankEnergyUpdatedExternallyCallback;

			session.DataStorage[EnergyLinkUtils.GlobalBankDataStorageKey].Initialize(0);
			session.DataStorage[GlobalBankDataStorageKey].GetAsync().ContinueWith(task =>
			{
				CachedGlobalBankEnergyCharge = task.Result.ToObject<BigInteger>();
			});

			Plugin.Logger.LogDebug("EnergyLink data storage initialized and callback registered.");
		}

        internal static void TeardownEnergyLink(ArchipelagoSession session) 
        {
			// There's currently no way to call this function outside of debuging
			if(session == null)
				return;

			session.DataStorage[EnergyLinkUtils.GlobalBankDataStorageKey].OnValueChanged -= OnGlobalBankEnergyUpdatedExternallyCallback;

        }

        internal static bool EnergyLinkEnabled()
        {
			//TODO
			return true;
            //return (bool)Plugin.connection.slotData["energy_link"]);
        }

		public static void OnGlobalBankEnergyUpdatedExternallyCallback(JToken originalValue, JToken newValue, Dictionary<string, JToken> additionalArguments)
		{
			Plugin.Logger.LogDebug("OnGlobalBankEnergyUpdatedExternallyCallback called");

            // Callback is received on an AP side thread, send this to the Main Thread so we don't block
			MainThreadDispatcher.Enqueue(() =>
			{
				if(EnergyLinkUtils.CachedGlobalBankEnergyCharge == newValue.ToObject<BigInteger>())
					return;

				//Plugin.Logger.LogDebug("Global Bank Energy value updated from outside source, running callback");
				Plugin.Logger.LogInfo("Global Bank Energy value updated from outside source, running callback");

				// Data Store is in Python and not limited to a size in bits. It can get huge
				EnergyLinkUtils.CachedGlobalBankEnergyCharge = newValue.ToObject<BigInteger>();
				
				MainThreadDispatcher.Enqueue(EnergyLinkMenuBuilder.UpdateAllText);
			});
		}

        internal static bool CanAddEnergyToGlobalBank(int amount)
		{
			if(!EnergyLinkEnabled())
				return false;

			//Plugin.Logger.LogDebug("Bank currently has" + RepoAP.Plugin.connection.session.DataStorage[EnergyLinkUtils.EnergyLinkDataGlobalStorageKey].To<int>());

			// Global value cannot go negative
			if(EnergyLinkUtils.CachedGlobalBankEnergyCharge + ConvertREPOEnergyToAPEnergy(amount) < 0 )
				return false;

			return true;
		}
		
		internal static bool AddEnergyToGlobalBank(int amount)
		{
			if(!EnergyLinkEnabled())
				return true;

			// Global value cannot go negative
			if (!CanAddEnergyToGlobalBank(amount))
			{
				return false;
			}

			BigInteger currEnergy = RepoAP.Plugin.connection.session.DataStorage[EnergyLinkUtils.GlobalBankDataStorageKey].To<BigInteger>();

			// This will prevent the DataStorage callback from doing a second update in that thread, which could cause deadlocks
			EnergyLinkUtils.CachedGlobalBankEnergyCharge = currEnergy  + ConvertREPOEnergyToAPEnergy(amount);
			RepoAP.Plugin.connection.session.DataStorage[EnergyLinkUtils.GlobalBankDataStorageKey] += ConvertREPOEnergyToAPEnergy(amount);

			// Update visuals
			EnergyLinkMenuBuilder.UpdateAllText();

			return true;
		}

		internal static BigInteger GetGlobalBankEnergy()
		{
			if(!EnergyLinkEnabled())
				return 0;

			return EnergyLinkUtils.CachedGlobalBankEnergyCharge;
		}
	
		internal static int ConvertAPEnergyToREPOEnergy(BigInteger apEnergy) {
			BigInteger conversionRate = 100000000;
			return (int)(apEnergy / conversionRate);
		}

		internal static BigInteger ConvertREPOEnergyToAPEnergy(int repoEnergy) {
			BigInteger conversionRate = 100000000;
			return (BigInteger)(repoEnergy * conversionRate);
		}

		public static void DEBUG_SetGlobalBankEnergy_DataStorage(int amount)
        {
			Plugin.Logger.LogDebug("Updating Global Data with: " + ConvertREPOEnergyToAPEnergy(amount));
            RepoAP.Plugin.connection.session.DataStorage[EnergyLinkUtils.GlobalBankDataStorageKey] = ConvertREPOEnergyToAPEnergy(amount);
        }

        public static void DEBUG_SetGlobalBankEnergy_LocalClient(int amount)
        {
			BigInteger convertedAmountBI = ConvertREPOEnergyToAPEnergy(amount) - EnergyLinkUtils.CachedGlobalBankEnergyCharge;
			int convertedAmountI = ConvertAPEnergyToREPOEnergy(convertedAmountBI);
            Plugin.Logger.LogDebug("Updating Global Data with: " + convertedAmountBI);
			AddEnergyToGlobalBank(convertedAmountI);
        }
	
    }
}