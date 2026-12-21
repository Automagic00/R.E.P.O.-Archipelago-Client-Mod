using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Archipelago.MultiClient.Net;
using HarmonyLib;

namespace RepoAP.APLinks
{
    class DamageLinkUtils
    {
        public static DamageLinkService damageLinkService;

        public static bool clientTakingLinkedDamage = false;

        internal static bool DamageLinkEnabled()
        {
            return false;
            //return (Plugin.BoundConfig.OverrideMWDamagelink.Value && Plugin.BoundConfig.Damagelink.Value) || (!Plugin.BoundConfig.OverrideMWDamagelink.Value && (bool)Plugin.connection?.slotData["damage_link"]);
        }

        public static void InitDamageLink(ArchipelagoSession session)
        {
            damageLinkService = new DamageLinkService(session.Socket, session.ConnectionInfo);
            if (DamageLinkEnabled())
            {
                damageLinkService.EnableDamageLink();
            }
            damageLinkService.OnDamageLinkReceived -= HandleIncomingDamageLink;
            damageLinkService.OnDamageLinkReceived += HandleIncomingDamageLink;
        }

        public static void TeardownDamageLink()
        {
            if(damageLinkService != null)
            {
                damageLinkService.OnDamageLinkReceived -= HandleIncomingDamageLink;
                damageLinkService = null;
            }
        }

        public static void HandleIncomingDamageLink(DamageLink damageLink)
        {
            MainThreadDispatcher.Enqueue(() =>
            {
                DealDamageLinkDamage(damageLink);
            });
        }

        public static void DealDamageLinkDamage(DamageLink damageLink)
        {
            if (!SemiFunc.IsMasterClientOrSingleplayer() || (!SemiFunc.RunIsLevel() && !SemiFunc.RunIsShop()) || SemiFunc.IsLevelArena(RunManager.instance.levelPrevious)) return;

            if (!GameManager.Multiplayer())
            {
                PlayerAvatar playerToHurt = PlayerAvatar.instance;
                if (playerToHurt.isDisabled)
                {
                    damageLinkService.SetDamaging(false);
                    return;
                }

                int damageToDeal = damageLink.DamageAmount;
                if (damageToDeal > 75) damageToDeal = 75;
                if (damageToDeal >= playerToHurt.playerHealth.health) damageToDeal = playerToHurt.playerHealth.health - 1;

                damageLinkService.SetDamaging(true);
                PlayerAvatar.instance.playerHealth.Hurt(damageToDeal, false);
            }
            else
            {
                List<PlayerAvatar> candidatePlayers = GameDirector.instance.PlayerList.Where(player => !player.isDisabled).ToList();
                if (candidatePlayers.Count < 1)
                {
                    damageLinkService.SetDamaging(false);
                    return;
                }
                int totalDamageToDeal = damageLink.DamageAmount > 100 ? 100 : damageLink.DamageAmount;
                int damageToDealPerPlayer = totalDamageToDeal / candidatePlayers.Count;
                if (totalDamageToDeal <= 0) totalDamageToDeal = 1;
                damageLinkService.SetDamaging(true);
                Plugin.customRPCManager.CallClientTakeDamageFromDamageLink(Plugin.customRPCManagerObject, /*damageLink*/damageToDealPerPlayer, PlayerAvatar.instance.transform.position);
            }
            damageLinkService.SetDamaging(false); // just for good measure

            Plugin.Logger.LogDebug("Should have taken damage from damagelink");
        }

        public static void SendDamageLinkDamage(int damage)
        {
            if (!SemiFunc.IsMasterClientOrSingleplayer() || Plugin.connection?.session == null || 
                (!SemiFunc.RunIsLevel() && !SemiFunc.RunIsShop()) || SemiFunc.IsLevelArena(RunManager.instance.levelPrevious)) return;
            if (!DamageLinkEnabled() || damage <= 0) return;
            if (damageLinkService.IsDamaging())
            {
                Plugin.Logger.LogDebug("DamageLink damage came from self. Not sending.");
                return;
            }
            Plugin.Logger.LogDebug($"Sending a damage link for {damage} damage");
            damageLinkService.SendDamageLink(new DamageLink(
                Plugin.connection.session.Players.ActivePlayer.Name,
                Plugin.connection.session.ConnectionInfo.Uuid,
                damage));
            damageLinkService.SetDamaging(false);
        }
    }

    [HarmonyPatch(typeof(PlayerHealth))]
    class DamageLinkPatches
    {

        [HarmonyPostfix, HarmonyPatch(nameof(PlayerHealth.Hurt))]
        static void HurtPlayerPatch(ref int damage)
        {
            if (SemiFunc.IsMasterClientOrSingleplayer())
            {
                if (!DamageLinkUtils.clientTakingLinkedDamage)
                    DamageLinkUtils.SendDamageLinkDamage(damage);
            }
            else
            {
                if (damage <= 0) return;
                if (DamageLinkUtils.clientTakingLinkedDamage)
                {
                    Plugin.Logger.LogDebug("Client is taking linked damage. Not sending damage info to host.");
                    DamageLinkUtils.clientTakingLinkedDamage = false;
                    return;
                }

                Plugin.customRPCManager.CallClientSendDamageForDamageLink(Plugin.customRPCManagerObject, damage);
            }
        }
    }
}
