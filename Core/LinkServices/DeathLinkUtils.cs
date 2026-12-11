using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.BounceFeatures.DeathLink;
using RepoAP.Core;

namespace RepoAP 
{
    public class DeathLinkUtils // DeathLink has too many namespace conflicts with AP so we use -Utils to distinguish
    {

        public static DeathLinkService deathLinkService;

        public static void InitDeathLink(ArchipelagoSession session)
        {
            if (DeathLinkEnabled())
            {
                deathLinkService = session.CreateDeathLinkService();
                deathLinkService.EnableDeathLink();
                
                // Prevent duplicate subscriptions if initialized more than once
                deathLinkService.OnDeathLinkReceived -= HandleIncomingDeathlink;
                deathLinkService.OnDeathLinkReceived += HandleIncomingDeathlink;
            }
        }

        public static void TeardownDeathLink()
        {
            if(deathLinkService != null)
            {
                deathLinkService.OnDeathLinkReceived -= HandleIncomingDeathlink;
                deathLinkService = null;
            }
        }

        public static void SendDeathLink()
        {
            if (Plugin.GetConnection().connected && SemiFunc.IsMasterClientOrSingleplayer() && DeathLinkEnabled() && deathLinkService != null)
            {
                deathLinkService.SendDeathLink(new DeathLink(Plugin.GetConnection().session.Players.ActivePlayer.Name, $"{Plugin.GetConnection().session.Players.ActivePlayer.Name} got scrapped by the Taxman."));
            }
        }

        public static void HandleIncomingDeathlink(DeathLink deathLinkObject)
        {
            MainThreadDispatcher.Enqueue(() =>
            {
                if (SemiFunc.IsMasterClientOrSingleplayer() && !SemiFunc.MenuLevel())
                {
                    Plugin.Logger.LogInfo("Received death link");
                    DeathLinkPatch.ProcessIncomingDeathLink(deathLinkObject);
                }
            });
        }

        internal static bool DeathLinkEnabled()
        {
            return (Plugin.BoundConfig.OverrideMWDeathlink.Value && Plugin.BoundConfig.Deathlink.Value) || (!Plugin.BoundConfig.OverrideMWDeathlink.Value && (bool)Plugin.connection.slotData["death_link"]);
        }
    }
}