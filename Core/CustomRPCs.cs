using Photon.Pun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using System.Reflection;
using Archipelago.MultiClient.Net.Models;
using HarmonyLib;
using Newtonsoft.Json.Linq;
using RepoAP.APLinks;

namespace RepoAP
{
    public class CustomRPCs : MonoBehaviour
    {

        public void CallFocusTextRPC(string message, UnityEngine.Color mainCol, UnityEngine.Color flashCol, float lingerTime, GameObject inst)
        {
            if (GameManager.instance.gameMode == 1)
            {
                PhotonView photonView = inst.GetComponent<PhotonView>();
                object[] p = new object[] { message, new float[]{ mainCol.r, mainCol.g, mainCol.b, mainCol.a }, 
                    new float[] { flashCol.r, flashCol.g, flashCol.b, flashCol.a }, lingerTime };
                photonView.RPC(nameof(CustomRPCs.FocusTextRPC), RpcTarget.All, p);
            }
            else
            {
                FocusTextOffline(message, mainCol, flashCol, lingerTime);
            }

        }

        public void CallSyncSlotDataWithClientsRpc(GameObject inst)
        {
            if (GameManager.instance.gameMode != 1 || !PhotonNetwork.IsMasterClient)
                return;
            Plugin.Logger.LogInfo("Syncing ap data with clients");
            PhotonView photonView = inst.GetComponent<PhotonView>(); 
            object[] p = new object[] { LocationUtils.GetPellysGathered().ToArray<string>(), LocationUtils.GetValuablesGathered().ToArray<string>(), 
                LocationUtils.GetMonsterSoulsGathered().ToArray<string>(), APSave.saveData.locationsScouted.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToJson(full:true) ), 
                APSave.saveData.pellysRequired, APSave.saveData.valuableHunt, APSave.saveData.monsterHunt, APSave.saveData.trapsUsed };  
            photonView.RPC(nameof(CustomRPCs.SyncSlotDataWithClientsRpc), RpcTarget.Others, p);    // using RpcTarget.All here may have created a race condition with APSaveData.CheckCompletion when both are called after a level is complete
        }
        public void CallClientChangeMonsterOrbName(GameObject inst, string enemyName)
        {
            Plugin.Logger.LogInfo("Calling ClientChangeMonsterOrbName");
            PhotonView photonView = inst.GetComponent<PhotonView>();
            object[] p = new object[] { enemyName };
            photonView.RPC(nameof(CustomRPCs.ClientChangeMonsterOrbName), RpcTarget.All, p);
        }
        public void CallSendClientDeathLink(GameObject inst, string playerWhoDied, string playerSteamID)
        {
            if (GameManager.instance.gameMode != 1 || !PhotonNetwork.IsMasterClient)
                return;
            Plugin.Logger.LogInfo("Sending death link notification to clients");
            PhotonView photonView = inst.GetComponent<PhotonView>();
            object[] p = new object[] { playerWhoDied, playerSteamID };
            photonView.RPC(nameof(CustomRPCs.SendClientDeathLink), RpcTarget.All, p);
        }
        public void CallClientDeathLinkFinished(GameObject inst, string playerSteamIdWhoWasPosessed)
        {
            Plugin.Logger.LogInfo("Notifying clients that death link processing is finished");
            PhotonView photonView = inst.GetComponent<PhotonView>();
            object[] p = new object[] { playerSteamIdWhoWasPosessed };
            photonView.RPC(nameof(CustomRPCs.ClientDeathLinkFinished), RpcTarget.MasterClient, p);
        }
        public void CallPingClientsWithNoise(GameObject inst, string fieldName, Vector3 position)
        {
            Plugin.Logger.LogInfo("Playing lure trap sound for clients");
            PhotonView photonView = inst.GetComponent<PhotonView>();
            object[] p = new object[] { fieldName, position };
            photonView.RPC(nameof(CustomRPCs.PingClientsWithNoise), RpcTarget.All, p);
        }
        public void CallClientTakeDamageFromDamageLink(GameObject inst, /*DamageLink damageLink*/int damageAmount, Vector3 hurtPosition)
        {
            Plugin.Logger.LogInfo("Telling clients to hurt themselves");
            PhotonView photonView = inst.GetComponent<PhotonView>();
            object[] p = new object[] { /*damageLink.Source, damageLink.UUID, damageLink.DamageAmount*/damageAmount,/* damageLink.Timestamp,*/ hurtPosition };
            photonView.RPC(nameof(CustomRPCs.ClientTakeDamageFromDamageLink), RpcTarget.All, p);
        }
        public void CallClientSendDamageForDamageLink(GameObject inst, int amount)
        {
            Plugin.Logger.LogInfo("Telling host to send damage");
            PhotonView photonView = inst.GetComponent<PhotonView>();
            object[] p = new object[] { amount };
            photonView.RPC(nameof(CustomRPCs.ClientSendDamageForDamageLink), RpcTarget.MasterClient, p);
        }

        [PunRPC]
        public void FocusTextRPC(string message, float[] mainCol, float[] flashCol, float lingerTime)
        {
            UnityEngine.Color mainColor = mainCol.Length == 4 ? new UnityEngine.Color(mainCol[0], mainCol[1], mainCol[2], mainCol[3]) : UnityEngine.Color.white;
            UnityEngine.Color flashColor = flashCol.Length == 4 ? new UnityEngine.Color(flashCol[0], flashCol[1], flashCol[2], flashCol[3]) : UnityEngine.Color.white;
            SemiFunc.UIFocusText(message, mainColor, flashColor, lingerTime);
        }
        public void FocusTextOffline(string message, UnityEngine.Color mainCol, UnityEngine.Color flashCol, float lingerTime)
        {
            SemiFunc.UIFocusText(message, mainCol, flashCol, lingerTime);
        }

        [PunRPC]
        public void SyncSlotDataWithClientsRpc(string[] pellys_gathered, string[] valuables_gathered, string[] monster_souls_gathered, Dictionary<long, string> locations_scouted, long pellys_required, bool valuable_hunt, bool monster_hunt, Dictionary<string, int> trapsUsed)
        {
            APSave.saveData ??= new APSaveData();
            //APSave.saveData.locationsChecked =                            // not needed by clients
            LocationUtils.SetPellysGathered(pellys_gathered.ToList<string>());               // needed for PhysGrabObjectPatch
            LocationUtils.SetValuablesGathered(valuables_gathered.ToList<string>());         // needed for PhysGrabObjectPatch
            LocationUtils.SetMonsterSoulsGathered(monster_souls_gathered.ToList<string>());  // needed for PhysGrabObjectPatch
            //APSave.saveData.shopItemsPurchased =                          // not used at all
            //APSave.saveData.shopStockSlotData = shop_stock;               // not needed by clients
            //APSave.saveData.shopStockReceived =                           // not needed by clients
            //APSave.saveData.itemsReceived =                               // not needed by clients
            //APSave.saveData.levelsUnlocked =                              // not needed by clients
            //APSave.saveData.itemReceivedIndex =                           // not needed by clients
            APSave.saveData.locationsScouted = locations_scouted.ToDictionary(kvp => kvp.Key, kvp => SerializableItemInfo.FromJson(kvp.Value));// needed for PhysGrabObjectPatch
            APSave.saveData.pellysRequired = pellys_required; // needed
            //APSave.saveData.pellySpawning = pelly_spawning;               // not needed by clients
            //APSave.saveData.levelQuota = level_quota;                     // not needed by clients
            //APSave.saveData.upgradeLocations = upgrade_locations;         // not used at all anymore
            APSave.saveData.valuableHunt = valuable_hunt;                   // needed
            APSave.saveData.monsterHunt = monster_hunt;                     // needed
            APSave.saveData.trapsUsed = trapsUsed;
            Plugin.Logger.LogInfo("Ap data synced with host");
        }
        [PunRPC]
        public void ClientChangeMonsterOrbName(string enemyName)
        {
            EnemyDespawnPatch.ChangeEnemyOrbNames(enemyName);
        }
        [PunRPC]
        public void SendClientDeathLink(string apPlayerWhoDied, string chosenPlayerSteamID)
        {
            RepoAP.Core.DeathLinkPatch.PosessDeathlink(apPlayerWhoDied, chosenPlayerSteamID);
        }
        [PunRPC]
        public void ClientDeathLinkFinished(string playerSteamIdWhoWasPosessed)
        {
            RepoAP.Core.DeathLinkPatch.DeathLinkFinished(playerSteamIdWhoWasPosessed);
        }
        [PunRPC]
        public void PingClientsWithNoise(string soundFieldName, Vector3 position)   // we can't pass a sound through an rpc
        {
            // we can do this programmatically if we don't publicize (although there's probably a better way)
            Sound noise = (Sound)AccessTools.Field(typeof(PlayerAvatar), soundFieldName)?.GetValue(PlayerAvatar.instance);
            if (noise == null) 
            {
                Plugin.Logger.LogError($"Unable to play sound. No field found with the name '{soundFieldName}'");
            }
            else 
                noise.Play(position, falloffMultiplier:2);
        }
    
        public void CallUpdateChargingStationCharge(GameObject inst, int newCharge)
        {
            PhotonView photonView = inst.GetComponent<PhotonView>();
            object[] p = new object[] { newCharge };
            photonView.RPC(nameof(CustomRPCs.UpdateChargingStationCharge), RpcTarget.All, newCharge);
        }

        [PunRPC]
        public void UpdateChargingStationCharge(int newCharge)
        {
            EnergyUtils.UpdateChargingStationCharge(newCharge);
        }

        [PunRPC]
        public void ClientTakeDamageFromDamageLink(/*string sourcePlayer, string uuid, */int amount,/* DateTime timestamp,*/ Vector3 hurtPosition)
        {
            //if (Vector3.Distance(PlayerAvatar.instance.transform.position, hurtPosition) >= 2f) return; // won't work
            //DamageLinkHandler.ClientIncomingDamageLinks.Add(new DamageLink(sourcePlayer, uuid, amount));
            Plugin.Logger.LogInfo("Trying to deal damage from DamageLink.");
            DamageLinkUtils.clientTakingLinkedDamage = true;
            if (amount >= PlayerAvatar.instance.playerHealth.health) amount = PlayerAvatar.instance.playerHealth.health - 1;
            PlayerAvatar.instance.playerHealth.Hurt(amount, false, -1, false);
            DamageLinkUtils.clientTakingLinkedDamage = false;
        }
        [PunRPC]
        public void ClientSendDamageForDamageLink(int amount)
        {
            Plugin.Logger.LogInfo("Trying to forward damage from another client for DamageLink.");
            DamageLinkUtils.SendDamageLinkDamage(amount);
        }
    }
}
