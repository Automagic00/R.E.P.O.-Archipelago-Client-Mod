using System.Drawing;
using HarmonyLib;
using MenuLib;
using MenuLib.MonoBehaviors;
using UnityEngine;
    
namespace RepoAP
{
    [HarmonyPatch(typeof(MainMenuOpen),"Start")]
    class MainMenuOpenStartPatch
    {
		private const string redColor = "#7a000e";
        private const string greenColor = "#00ad2e";
		private static REPOLabel connectionDot;
		private static Transform parentTransform;

		public static void UpdateConnectionDot()
		{
			if (!ArchipelagoConnection.connected)
				connectionDot = MenuAPI.CreateREPOLabel("<Size=12><color=" + redColor + ">●", parentTransform, new Vector2(250f, 32f));
			else
				connectionDot = MenuAPI.CreateREPOLabel("<Size=12><color=" + greenColor + ">●", parentTransform, new Vector2(250f, 32f));
		}

		[HarmonyPrefix]
        static void Prefix()
        {
			MenuAPI.AddElementToMainMenu(parent =>
			{
				parentTransform = parent;

				MenuAPI.CreateREPOButton("Archipelago", () => 
				{
					APConnectMenuBuilder.BuildPopup();
				}, parent, new Vector2(145f, 22f));
			});

			MenuAPI.AddElementToMainMenu(parent =>
			{
				UpdateConnectionDot();
			});
		}
    }
}