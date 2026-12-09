using MenuLib;
using MenuLib.MonoBehaviors;
using UnityEngine;

namespace RepoAP
{
    public static class LinkServicesMenuBuilder
    {
		public static void BuildPopup()
		{
            float startingX = 385f;
            float spacingY = -30f;
            float currY = 260f;

			REPOPopupPage repoPage = MenuAPI.CreateREPOPopupPage("Link Services", REPOPopupPage.PresetSide.Right, shouldCachePage: false, pageDimmerVisibility: true, spacing: 1.5f);
			
			/*
            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("Damage Link", () =>
			{
                repoPage.ClosePage(false);
				//BuildNextPopup();
			}, parent, new Vector2(startingX, currY)));
            */
            currY += spacingY;

            /*
            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("Stamina Link", () =>
			{
                repoPage.ClosePage(false);
				//BuildNextPopup();
			}, parent, new Vector2(startingX, currY)));
            */
            currY += spacingY;

            /*
            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("Ring Link", () =>
			{
                repoPage.ClosePage(false);
				//BuildNextPopup();
			}, parent, new Vector2(startingX, currY)));
            */
            currY += spacingY;

            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("Energy Link", () =>
			{
                repoPage.ClosePage(false);
				EnergyLinkMenuBuilder.BuildPopup();
			}, parent, new Vector2(startingX, currY)));
            currY += spacingY;

            /*
            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("Death Link", () =>
			{
                repoPage.ClosePage(false);
				//BuildNextPopup();
			}, parent, new Vector2(startingX, currY)));
            */
            currY += spacingY;

            /*
            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("Trap Link", () =>
			{
                repoPage.ClosePage(false);
				//BuildNextPopup();
			}, parent, new Vector2(startingX, currY)));
            */
            
            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("<size=16>Back", () =>
			{
                repoPage.ClosePage(false);
                APMenuBuilder.BuildPopup();
			}, parent, new Vector2(startingX, 40f)));

            repoPage.OpenPage(true);
        }
    }
}