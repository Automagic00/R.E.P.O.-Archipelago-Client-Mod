using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
using UnityEngine;

namespace RepoAP
{
    public class ArchipelagoConnection
    {
        public REPOPopupPage connectingPage;
        
        public ArchipelagoSession session;
        public IEnumerator<bool> incomingItemHandler;
        public IEnumerator<bool> outgoingItemHandler;
        public IEnumerator<bool> checkItemsReceived;
        public IEnumerator<bool> messageHandler;
        public event TickEventHandler TickInLevel;

        private float messageDelay = 0;
        //private float messageTimeStamp = Time.;

        public bool sentCompletion = false;
        public bool sentRelease = false;
        public bool sentCollect = false;

        public Dictionary<string, object> slotData;
        public DeathLinkService deathLinkService;
        public EnergyLinkService energyLinkService;
        public int ItemIndex = 0;
        private ConcurrentQueue<(ItemInfo NetworkItem, int index)> incomingItems;
        private ConcurrentQueue<SerializableItemInfo> outgoingItems;
        private ConcurrentQueue<messageData> messageItems;

        private struct messageData
        {
            public messageData(string m, UnityEngine.Color fc, UnityEngine.Color mc, float t)
            {
                message = m;
                flashCol = fc;
                mainCol = mc;
                time = t;
            }
            public string message {get;}
            public UnityEngine.Color flashCol { get; }
            public UnityEngine.Color mainCol { get; }
            public float time { get; }

        }


        public bool connected
        {
            get { return session != null ? session.Socket.Connected : false; }
        }

        public async Task TryConnect(string address, int port, string pass, string player)
        {
            Plugin.Logger.LogDebug("TryConnect");
            if (connected)
            {
                Plugin.Logger.LogDebug("Already connected. Returning");
                return;
            }
            
            TryDisconnect();

            LoginResult result;

            if (session == null)
            {
                try
                {
                    session = ArchipelagoSessionFactory.CreateSession(address, port);
                    Plugin.Logger.LogInfo("Session at " + session.ToString());
                    if (Plugin.BoundConfig.DisplayAPMessagesOnTruckScreen.Value)
                        session.MessageLog.OnMessageReceived += MessageLog_OnMessageReceived;
                }
                catch
                {
                    Plugin.Logger.LogError("Failed to create archipelago session!");
                }
            }
            
            messageHandler = MessageHandler();
            incomingItems = new ConcurrentQueue<(ItemInfo NetworkItem, int index)>();
            outgoingItems = new ConcurrentQueue<SerializableItemInfo>();
            messageItems = new ConcurrentQueue<messageData>();

            // setup

            try {
                await session.ConnectAsync();
                result = await session.LoginAsync("R.E.P.O", player, ItemsHandlingFlags.AllItems, requestSlotData: true, password: pass);
                //result = session.TryConnectAndLogin("R.E.P.O", player, ItemsHandlingFlags.AllItems, requestSlotData: true, password: pass);

                if (result is LoginSuccessful LoginSuccess) {

                    slotData = LoginSuccess.SlotData;

                    Plugin.Logger.LogInfo("Successfully connected to Archipelago Multiworld server!");
                    string version = slotData.TryGetValue("world_version", out object ver_str) ? (string)ver_str : "";
                    Plugin.Logger.LogInfo($"Mod version is '{MyPluginInfo.PLUGIN_VERSION}'. Apworld version is '{version}'.");
                    APSave.Init();
                    APSave.ScoutLocations();

                        //Send a message if in a gameplay level
                        if (!SemiFunc.MenuLevel()) {
                            messageData md = new messageData($"Successfully Connected!", UnityEngine.Color.white, UnityEngine.Color.green, 3f);
                            messageItems.Enqueue(md);
                        }

                        deathLinkService = session.CreateDeathLinkService();

                    deathLinkService.OnDeathLinkReceived += HandleIncomingDeathlink;

                    TickInLevel += DeathLinkPatch.ReceiveDeathLinkPatch;
                    TickInLevel += TrapHandler.UseTrapPatch;

                    if (DeathLinkEnabled())
                    {
                        deathLinkService.EnableDeathLink();
                    }

                        if (Plugin.connection?.slotData?.ContainsKey("EnergyLink") == true) 
                        {
                            InitEnergyLink();
                        }

                    session.DataStorage[$"REPO-{session.Players.GetPlayerName(session.ConnectionInfo.Slot)}-levelsCompleted"].Initialize(0);
                    session.DataStorage[$"REPO-{session.Players.GetPlayerName(session.ConnectionInfo.Slot)}-pellysGathered"].Initialize(new List<string>());
                    session.DataStorage[$"REPO-{session.Players.GetPlayerName(session.ConnectionInfo.Slot)}-valuablesGathered"].Initialize(new List<string>());
                    session.DataStorage[$"REPO-{session.Players.GetPlayerName(session.ConnectionInfo.Slot)}-monsterSoulsGathered"].Initialize(new List<string>());
                    APSave.saveData.trapsUsed[ItemNames.monster_trap] = 0; APSave.saveData.trapsUsed[ItemNames.audit_trap] = 0; APSave.saveData.trapsUsed[ItemNames.lure_trap] = 0; APSave.saveData.trapsUsed[ItemNames.moon_phase_trap] = 0;
                    session.DataStorage[$"REPO-{Plugin.connection.session.Players.GetPlayerName(Plugin.connection.session.ConnectionInfo.Slot)}-trapsUsed"].Initialize(JObject.FromObject(APSave.saveData.trapsUsed));

                    _ = Plugin.connection.SyncCompletionProgress(APSave.saveData.levelsCompleted, APSave.saveData.pellysGathered, APSave.saveData.valuablesGathered, APSave.saveData.monsterSoulsGathered);
                }
                else
                {
                    LoginFailure loginFailure = (LoginFailure)result;
                    //Notifications.Show($"\"Failed to connect to Archipelago!\"", $"\"Check your settings and/or log output.\"");
                    string connectFailureMessage = "Unable to connect to Archipelago Multiworld server:\n";
                    foreach (string Error in loginFailure.Errors)
                    {
                        connectFailureMessage += $"{Error}\n";
                        //Debug.Log(Error);
                    }
                    connectFailureMessage += "\n";
                    foreach (ConnectionRefusedError Error in loginFailure.ErrorCodes)
                    {
                        connectFailureMessage += $"{Error.ToString()}\n";
                        //Debug.Log(Error.ToString());
                    }
                    Plugin.Logger.LogWarning(connectFailureMessage);
                    TryDisconnect();
                }
                
                incomingItemHandler = IncomingItemHandler();
                outgoingItemHandler = OutgoingItemHandler();
                checkItemsReceived = CheckItemsReceived();

                if (SemiFunc.MenuLevel())
                {
                    if (result is LoginSuccessful)
                    {
                        Plugin.BoundConfig.APServerAddress.Value = Plugin.apAddress;
                        Plugin.BoundConfig.APServerPort.Value = Plugin.apPort;
                        Plugin.BoundConfig.APPassword.Value = Plugin.apPassword;
                        Plugin.BoundConfig.APSlotName.Value = Plugin.apSlot;
                    }

                    connectingPage.ClosePage(false);
                    MenuBuilder.BuildPopup();
                }
            }
            catch (Exception e) 
            {
                result = new LoginFailure(e.GetBaseException().Message);
                Debug.Log(e.GetBaseException().Message);
            }
		}

        private string RGBtoHtmlStr( Archipelago.MultiClient.Net.Models.Color col )
        {
            byte[] byteColor = { col.R, col.G, col.B };
            return BitConverter.ToString(byteColor).Replace("-", string.Empty);
        }

        private void MessageLog_OnMessageReceived(LogMessage message)
        {
            string msg = string.Empty;

            foreach (MessagePart part in message.Parts)
            {
                var msgPart = string.Empty;
                var hexColor = string.Empty;

                hexColor = RGBtoHtmlStr(part.Color);
                if (hexColor != string.Empty) msg += "<color=#" + hexColor + "><b>" + part.Text + "</b></color>";
                else msg += part.Text;
            }

            HandleAPTruckScreenMessages.TruckScreenChatPatch.AddMessage("AP", msg);
        }

        private void OnItemReceived(ReceivedItemsHelper helper)
        {
            ItemInfo nextItem = helper.DequeueItem();

            Plugin.Logger.LogInfo($"OnItemReceived: {nextItem.ToString()}");
        }

        public void TryDisconnect()
        {
            try
            {
                if (session != null)
                {
                    session.Socket.DisconnectAsync();
                    session = null;
                }

                //incomingItemHandler = null;
                //outgoingItemHandler = null;
                //checkItemsReceived = null;
                incomingItems = new ConcurrentQueue<(ItemInfo NetworkItem, int ItemIndex)>();
                outgoingItems = new ConcurrentQueue<SerializableItemInfo>();
                deathLinkService = null;
                slotData = null;
                ItemIndex = 0;
                TickInLevel -= DeathLinkPatch.ReceiveDeathLinkPatch;
                TickInLevel -= TrapHandler.UseTrapPatch;
                //Locations.CheckedLocations.Clear();
                //ItemLookup.ItemList.Clear();

                DeleteEnergyLink();

                Plugin.Logger.LogInfo("Disconnected from Archipelago");
            }
            catch
            {
                Plugin.Logger.LogError("Encountered an error disconnecting from Archipelago!");
            }
        }

        public async Task ClientDisconnected()
        {
            try
            {
                messageData md = new messageData($"Client Disconnected! Trying to Reconnect...", UnityEngine.Color.white, UnityEngine.Color.red, 4f);

                messageItems.Enqueue(md);
                await TryConnect(Plugin.apAddress, int.Parse(Plugin.apPort), Plugin.apPassword, Plugin.apSlot);
            }
            catch(Exception e)
            {
                Plugin.Logger.LogWarning("Failure in reconnecting: " + e.Message);
            }
        }

        public void ActivateCheck(long locationID)
        {
            if (!APSave.saveData.locationsChecked.Contains(locationID))
            {
                Plugin.Logger.LogInfo("Checked Location " + locationID);
                session.Locations.CompleteLocationChecksAsync(locationID);

                //Debug.Log("TrySave");
                APSave.AddLocationChecked(locationID);

                //Debug.Log("TrySync");
                if (APSave.saveData.locationsScouted.ContainsKey(locationID))
                {
                    outgoingItems.Enqueue(APSave.saveData.locationsScouted[locationID]);
                }
                else
                {
                    session.Locations.ScoutLocationsAsync(locationID)
                        .ContinueWith(locationInfoPacket =>
                        {
                            foreach (ItemInfo itemInfo in locationInfoPacket.Result.Values)
                            {
                                outgoingItems.Enqueue(itemInfo.ToSerializable());
                            }
                        });
                }
            }
        }
        
        /*public void SyncLocations()
        {
            int serverLocCount = session.Locations.AllLocationsChecked.Count;
            Dictionary<string, int> clientLocCount = StatsManager.instance.dictionaryOfDictionaries["archipelago items sent to other players"];

            if (serverLocCount != clientLocCount.Count)
            {
                Plugin.Logger.LogWarning("Locations Unsynced, resyncing...");
                Dictionary<string,int> clientLocs = StatsManager.instance.dictionaryOfDictionaries["Locations Obtained"];
                Plugin.Logger.LogInfo("Server: " + serverLocCount + "\nClient Count: " + clientLocCount + "\nClient Raw: " + clientLocs.Count);

                //foreach (string location in clientLocs)
                //{
                //    ActivateCheck(long.Parse(location));
                //}
            }
        }*/

        public string GetLocationName(long id)
        {
            string locationName = session.Locations.GetLocationNameFromId(id);
            return locationName;
        }

        public long GetLocationID(string name)
        {
            long id = session.Locations.GetLocationIdFromName("R.E.P.O", name);
            return id;
        }

        public string GetItemName(long id)
        {
            string name = session.Items.GetItemName(id) ?? $"Item: {id}";
            return name;
        }

        private IEnumerator<bool> CheckItemsReceived()
        {
            while (connected)
            {
                if (session.Items.AllItemsReceived.Count > ItemIndex)
                {
                    //NetworkItem Item = session.Items.AllItemsReceived[ItemIndex];
                    ItemInfo Item = session.Items.AllItemsReceived[ItemIndex];
                    string ItemReceivedName = Item.ItemName;
                    Plugin.Logger.LogDebug("Placing item " + ItemReceivedName + " with index " + ItemIndex + " in queue.");
                    incomingItems.Enqueue((Item, ItemIndex));
                    ItemIndex++;
                    yield return true;
                }
                else
                {
                    yield return true;
                    continue;
                }
            }
        }

        private IEnumerator<bool> MessageHandler()
        {
            while (!SemiFunc.MenuLevel())
            {
                messageDelay -= Time.deltaTime;
                if (messageDelay > 0)
                {
                    yield return true;
                    continue;
                }

                if (!messageItems.TryDequeue(out var messageData) )
                {
                    yield return true;
                    continue;
                }

                messageDelay = 3.5f;
                Plugin.customRPCManager.CallFocusTextRPC(messageData.message, messageData.mainCol, messageData.flashCol, messageData.time, Plugin.customRPCManagerObject);
                yield return true;
            }
        }
        private IEnumerator<bool> OutgoingItemHandler()
        {
            while (connected)
            {
                if (!outgoingItems.TryDequeue(out var networkItem))
                {
                    yield return true;
                    continue;
                }

                var itemName = networkItem.ItemName;
                var location = networkItem.LocationName;
                var locID = networkItem.LocationId;
                var receiver = session.Players.GetPlayerName(networkItem.Player);

                Plugin.Logger.LogInfo("Sent " + itemName + " at " + location + " for " + receiver);

                if (networkItem.Player != session.ConnectionInfo.Slot)
                {
                    
                    //CrabFile.current.SetInt("archipelago items sent to other players", CrabFile.current.GetInt("archipelago items sent to other players") + 1);
                    //CrabFile.current.SetString("Locations Obtained", CrabFile.current.GetString("Locations Obtained") + locID + ",");
                    
                }


                yield return true;
            }
        }

        private IEnumerator<bool> IncomingItemHandler()
        {
            Debug.Log("InItemHandler");
            while (connected)
            {

                if (!incomingItems.TryPeek(out var pendingItem))
                {
                    yield return true;
                    continue;
                }

                var networkItem = pendingItem.NetworkItem;
                var itemName = networkItem.ItemName;

                var itemDisplayName = itemName + " (" + networkItem.ItemName + ") at index " + pendingItem.index;

                if (APSave.GetItemReceivedIndex() > pendingItem.index)
                {
                    incomingItems.TryDequeue(out _);
                    Plugin.Logger.LogDebug("Skipping item " + itemName + " at index " + pendingItem.index + " as it has already been processed.");
                    yield return true;
                    continue;
                }

                Plugin.Logger.LogInfo("ItemHandler " + networkItem.ItemId);
                APSave.AddItemReceived(networkItem.ItemId);

                List<Level> nonGameLevels = new List<Level> { RunManager.instance.levelMainMenu, RunManager.instance.levelLobby, RunManager.instance.levelLobbyMenu };

                //Make sure player isn't in a non-game Level
                if (!nonGameLevels.Contains( RunManager.instance.levelCurrent))
                {
                    ItemData.AddItemToInventory(networkItem.ItemId,false);

                    messageData md = new messageData($"Received {itemName}", UnityEngine.Color.green, UnityEngine.Color.white, 3f);


                    messageItems.Enqueue(md);
                    //Plugin.customRPCManager.CallFocusTextRPC($"Received {itemName}", Plugin.customRPCManagerObject);
                }

                //ItemSwapData.GetItem(networkItem.ItemId);
                incomingItems.TryDequeue(out _);

                yield return true;
            }
        }

        public void SendCompletion()
        {
            StatusUpdatePacket statusUpdatePacket = new StatusUpdatePacket();
            statusUpdatePacket.Status = ArchipelagoClientState.ClientGoal;
            session.Socket.SendPacket(statusUpdatePacket);
            //UpdateDataStorage("Reached an Ending", true);
        }

        public void Release()
        {
            if (connected && sentCompletion && !sentRelease)
            {
                session.Socket.SendPacket(new SayPacket() { Text = "!release" });
                sentRelease = true;
                Plugin.Logger.LogInfo("Released remaining checks.");
            }
        }

        public void Collect()
        {
            if (connected && sentCompletion && !sentCollect)
            {
                session.Socket.SendPacket(new SayPacket() { Text = "!collect" });
                sentCollect = true;
                Plugin.Logger.LogInfo("Collected remaining items.");
            }
        }

        /** Syncs the player's completion progress to the Archipelago data storage.
         *
         * @param levels_completed The number of levels the player has completed. 
         * @param pellys_gathered A list of pellys the player has gathered.
         * @param valuables_gathered A list of valuables the player has gathered.
         * @param monster_souls_gathered A list of monster souls the player has gathered.
         */
        public async Task SyncCompletionProgress(long levels_completed, List<string> pellys_gathered, List<string> valuables_gathered, List<string> monster_souls_gathered) 
        {
            if (connected)
            {
                Plugin.Logger.LogInfo("Syncing completion progress to Archipelago data storage...");

                Task<long> getLevelsCompleted = SyncAPClientServerData($"REPO-{session.Players.GetPlayerName(session.ConnectionInfo.Slot)}-levelsCompleted", levels_completed);
                Task<List<string>> getPellysGathered = SyncAPClientServerData($"REPO-{session.Players.GetPlayerName(session.ConnectionInfo.Slot)}-pellysGathered", pellys_gathered);
                Task<List<string>> getValuablesGathered = SyncAPClientServerData($"REPO-{session.Players.GetPlayerName(session.ConnectionInfo.Slot)}-valuablesGathered", valuables_gathered);
                Task<List<string>> getMonsterSoulsGathered = SyncAPClientServerData($"REPO-{session.Players.GetPlayerName(session.ConnectionInfo.Slot)}-monsterSoulsGathered", monster_souls_gathered);
                APSave.saveData.trapsUsed = await Plugin.connection.session.DataStorage[$"REPO-{Plugin.connection.session.Players.GetPlayerName(Plugin.connection.session.ConnectionInfo.Slot)}-trapsUsed"].GetAsync<Dictionary<string, int>>();
                APSave.saveData.levelsCompleted = await getLevelsCompleted;
                APSave.saveData.pellysGathered = await getPellysGathered;
                APSave.saveData.valuablesGathered = await getValuablesGathered;
                APSave.saveData.monsterSoulsGathered = await getMonsterSoulsGathered;

				Plugin.Logger.LogInfo("Data storage sync complete");
                // shopStockReceived gets updated when connecting, so we don't need to store it on the server
                // itemsReceived is filled when connecting if some received items are missing, so we don't need to store it on the server
                // levelsUnlocked gets constructed from itemsReceived, so we don't need to store it on the server
                // we already know locationsScouted gets filled if it isn't already
                // the rest get filled when connecting as well
            }
        }

        async Task<long> SyncAPClientServerData(string serverDataKey, long localData)
        {
            long serverData = await session.DataStorage[serverDataKey].GetAsync<long>();
            serverData = Math.Max(localData,
                serverData);
            session.DataStorage[serverDataKey] = serverData;
            return serverData;
        }

        async Task<List<string>> SyncAPClientServerData(string serverDataKey, List<string> localData)
        {
            List<string> serverData = await session.DataStorage[serverDataKey].GetAsync<List<string>>();
            foreach (var item in localData.Where(element => !serverData.Contains(element)))
            {
                serverData.Add(item);
            }
            session.DataStorage[serverDataKey] = serverData;
            return serverData;
        }

        public void SendDeathLink()
        {
            if (connected && SemiFunc.IsMasterClientOrSingleplayer() && DeathLinkEnabled())
            {
                deathLinkService.SendDeathLink(new DeathLink(session.Players.ActivePlayer.Name, $"{session.Players.ActivePlayer.Name} got scrapped by the Taxman."));
            }
        }

        public void HandleIncomingDeathlink(DeathLink deathLinkObject)
        {
            if (SemiFunc.IsMasterClientOrSingleplayer() && !SemiFunc.MenuLevel() && !DeathLinkPatch.awaitingDeathLink)
            {
                Plugin.Logger.LogInfo("Received death link");
                DeathLinkPatch.playerWhoDied = deathLinkObject.Source;
                DeathLinkPatch.awaitingDeathLink = true;
            }
        }

        internal bool DeathLinkEnabled()
        {
            return (Plugin.BoundConfig.OverrideMWDeathlink.Value && Plugin.BoundConfig.Deathlink.Value) || (!Plugin.BoundConfig.OverrideMWDeathlink.Value && (bool)Plugin.connection.slotData["death_link"]);
        }

        // could put something here called TickAPActions that patches RunManager.Update and emits an event every few seconds

        internal void TickUpdate(RunManager __instance)
        {
            if (!connected) return;
            TickInLevel.Invoke(__instance);
        }

        public void InitEnergyLink() 
        {
            if (energyLinkService == null) 
            {
                energyLinkService = session.CreateEnergyLinkService();
                energyLinkService.EnableEnergyLink();
            }
            //Debug.Log("Called InitEnergyLink");
		}

        public void DeleteEnergyLink() 
        {
            if (energyLinkService != null) 
            {
                energyLinkService.DisableEnergyLink();
                energyLinkService = null;
            }
			//Debug.Log("Called DeleteEnergyLink");
		}

        /*
        public void SendEnergyLink(EnergyLink energyLink) {
			energyLinkService.SendEnergyLink(socket, energyLink);
		}
        */
        
    }
}
