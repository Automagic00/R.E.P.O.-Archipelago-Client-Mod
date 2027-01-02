using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Numerics;

namespace RepoAP.APLinks {

	public class EnergyLinkUtils
	{
        public static string GlobalBankDataStorageKey;

		private static BigInteger CachedGlobalBankEnergyCharge = 0; // cached values to prevent timeouts
		
		internal static void InitEnergyLink() 
        {
			GlobalBankDataStorageKey = "EnergyLink" + Plugin.GetConnection().session.ConnectionInfo.Team.ToString();
                
            // Prevent duplicate subscriptions if initialized more than once
			Plugin.GetConnection().session.DataStorage[EnergyLinkUtils.GlobalBankDataStorageKey].OnValueChanged -= OnGlobalBankEnergyUpdatedExternallyCallback;
			Plugin.GetConnection().session.DataStorage[EnergyLinkUtils.GlobalBankDataStorageKey].OnValueChanged += OnGlobalBankEnergyUpdatedExternallyCallback;

			Plugin.GetConnection().session.DataStorage[EnergyLinkUtils.GlobalBankDataStorageKey].Initialize(0);
			Plugin.GetConnection().session.DataStorage[GlobalBankDataStorageKey].GetAsync().ContinueWith(task =>
			{
				CachedGlobalBankEnergyCharge = task.Result.ToObject<BigInteger>();
			});

			Plugin.Logger.LogDebug("EnergyLink data storage initialized and callback registered.");
		}

        internal static void TeardownEnergyLink() 
        {
			// There's currently no way to call this function outside of debuging
			if(!ArchipelagoConnection.Connected)
				return;

			Plugin.GetConnection().session.DataStorage[EnergyLinkUtils.GlobalBankDataStorageKey].OnValueChanged -= OnGlobalBankEnergyUpdatedExternallyCallback;

        }

        internal static bool EnergyLinkEnabled()
        {
			return ArchipelagoConnection.Connected && (bool)Plugin.connection.slotData["energy_link"];
        }

		public static void OnGlobalBankEnergyUpdatedExternallyCallback(JToken originalValue, JToken newValue, Dictionary<string, JToken> additionalArguments)
		{
            // Callback is received on an AP side thread, send this to the Main Thread so we don't block
			MainThreadDispatcher.Enqueue(() =>
			{
				if(EnergyLinkUtils.CachedGlobalBankEnergyCharge == newValue.ToObject<BigInteger>())
					return;

				Plugin.Logger.LogDebug("Global Bank Energy value updated from outside source, running callback");
				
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

            BigInteger updatedEnergy = EnergyLinkUtils.CachedGlobalBankEnergyCharge + ConvertREPOEnergyToAPEnergy(amount) * (amount > 0 ? 9 : 10) / 10;

			// This will prevent the DataStorage callback from doing a second update in that thread, which could cause deadlocks
			EnergyLinkUtils.CachedGlobalBankEnergyCharge = updatedEnergy;
			RepoAP.Plugin.connection.session.DataStorage[EnergyLinkUtils.GlobalBankDataStorageKey] = updatedEnergy;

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