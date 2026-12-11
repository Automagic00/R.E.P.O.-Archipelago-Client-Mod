using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using MenuLib;
using MenuLib.MonoBehaviors;
using MenuLib.Structs;
using UnityEngine;

namespace RepoAP
{
    // AP Menu is on the escape menu
    public static class APMenuBuilder
    {
		public static void BuildPopup()
		{
            float startingX = 385f;
            float spacingY = -30f;
            float currY = 275f;

			REPOPopupPage repoPage = MenuAPI.CreateREPOPopupPage("AP Menu", REPOPopupPage.PresetSide.Right, shouldCachePage: false, pageDimmerVisibility: true, spacing: 1.5f);
			
			repoPage.AddElement(parent => MenuAPI.CreateREPOLabel("<size=12><color=#00ad2e>Connected as: " + Plugin.apSlot, parent, new Vector2(startingX + 10f, currY)));
			currY += spacingY + 5f;
            
            /*
            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("Map Selection", () =>
			{
                repoPage.ClosePage(false);
				//BuildNextPopup();
			}, parent, new Vector2(startingX, currY)));
            */
            currY += spacingY;

            /*
            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("Checks List", () =>
			{
                repoPage.ClosePage(false);
				//BuildNextPopup();
			}, parent, new Vector2(startingX, currY)));
            */
            currY += spacingY;

            /*
            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("Items Received", () =>
			{
                repoPage.ClosePage(false);
				//BuildNextPopup();
			}, parent, new Vector2(startingX, currY)));
            */
            currY += spacingY;

            /*
            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("AP Settings", () =>
			{
                repoPage.ClosePage(false);
				//BuildNextPopup();
			}, parent, new Vector2(startingX, currY)));
            */
            currY += spacingY;

            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("Link Services", () =>
			{
                repoPage.ClosePage(false);
				LinkServicesMenuBuilder.BuildPopup();
			}, parent, new Vector2(startingX, currY)));
            currY += spacingY;

            /*
            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("Player Stats", () =>
			{
                repoPage.ClosePage(false);
				//BuildNextPopup();
			}, parent, new Vector2(startingX, currY)));
            */
            
            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("<size=16>Back", () =>
			{
                repoPage.ClosePage(false);
			}, parent, new Vector2(startingX, 40f)));

            repoPage.OpenPage(true);
        }
    }
}