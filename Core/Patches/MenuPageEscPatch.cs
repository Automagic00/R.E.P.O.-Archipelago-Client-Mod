using HarmonyLib;
using MenuLib;
using UnityEngine;

namespace RepoAP
{
    [HarmonyPatch(typeof(MenuPageEsc),"Start")]
    class MenuPageEscStartPatch
    {
		[HarmonyPrefix]
        static void Prefix()
        {
			if(!SemiFunc.IsMasterClientOrSingleplayer())
				return;

			MenuAPI.AddElementToEscapeMenu(parent =>
			{
				// parent is the Escape Menu
                MenuAPI.CreateREPOButton("AP Menu", () => 
				{
					APMenuBuilder.BuildPopup();
				}, parent, new Vector2(127f, 90f));
			});
		}
    }
}
