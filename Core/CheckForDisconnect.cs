using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HarmonyLib;
using Photon.Pun;
using UnityEngine;

namespace RepoAP
{
    [HarmonyPatch(typeof(PlayerController),"Update")]
    class CheckForDisconnect
    {
        static double timeSinceLastCheck = 5.0f;
        [HarmonyPostfix]
        static void CheckDC()
        {
            if (!SemiFunc.IsMasterClientOrSingleplayer() || SemiFunc.MenuLevel() || ArchipelagoConnection.Connected)
                return;

            if (Plugin.reconnectTask == null && timeSinceLastCheck >= 5.0f)
            {
                Plugin.Logger.LogInfo("Disconnected from multiworld server mid-level. Attempting to reconnect...");
                Plugin.reconnectTask = Plugin.connection.ClientDisconnected();
            }
            else if (Plugin.reconnectTask != null && Plugin.reconnectTask.Status >= TaskStatus.RanToCompletion)
            {
                Plugin.reconnectTask = null;
                timeSinceLastCheck = 0.0f;
            }
            else
            {
                timeSinceLastCheck += Time.deltaTime;
            }
        }
    }

}
