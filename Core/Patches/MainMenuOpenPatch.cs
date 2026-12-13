using HarmonyLib;
using MenuLib;
using UnityEngine;
    
namespace RepoAP
{
    [HarmonyPatch(typeof(MainMenuOpen),"Start")]
    class MainMenuOpenStartPatch
    {
		[HarmonyPrefix]
        static void Prefix()
        {
			MenuAPI.AddElementToMainMenu(parent =>
			{
				//`parent` in this scenario represents the MainMenu


				//Popup Page
				//If caching is disabled then the page should be created on a button's press
				//If caching is enabled then you should assign it to a field and only create the page if the fields null, otherwise menus will duplicate over time
				//REPOPopupPage repoPage = null;
				

				//Opens the page
				//openOnTop:
				//If true, the previous page will not be set to inactive
				//If false, the previous page will be set to inactive
				//repoPage.OpenPage(openOnTop: false);
				//Sets the padding for the scroll box mask
				

				MenuAPI.CreateREPOButton("Archipelago", () => 
				{
					APConnectMenuBuilder.BuildPopup();
				}, parent, new Vector2(145f, 22f));
				//repoPage.maskPadding = new Padding(left: 0, top: 0, right: 0, bottom: 0);
				//Closes this page
				//closePagesAddedOnTop:
				//If true, all pages added on top will close too
				//If false, only this page will close

				//Sets the padding for the scroll box mask
				//Adds an element to the page
				//repoPage.AddElement(parent => MenuAPI.crea)
				
				
			});
		}
    }
}