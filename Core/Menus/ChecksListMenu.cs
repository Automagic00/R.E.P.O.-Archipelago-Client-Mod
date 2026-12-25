using MenuLib;
using MenuLib.MonoBehaviors;
using MenuLib.Structs;
using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace RepoAP
{
    // AP Menu is on the escape menu
    public static class ChecksListMenuBuilder
    {
        private const string whiteColor = "#edebe6"; // white means collected
        private const string redColor = "#7a000e";  // red means not accessible
        private const string yellowColor = "#efff0be3";  // yellow means glitched logic
        private const string greenColor = "#00ad2e";    // green means accessible

        private static REPOPopupPage repoPage = null;
        private static bool headmanManorExpanded = false;
        private static bool mcjannekStationEpanded = false;
        private static bool swiftbroomAcademyExpanded = false;
        private static bool museumOfHumanArtExpanded = false;
        private static bool sunstoneValleyResortExpanded = false;
        private static bool soulsExpanded = false;
        private static bool shopExpanded = false;

        // Menu Lib doesn't provide an expandable list object, so there's no way to accurately scroll to the item that was clicked on without hardcoding a bunch of stuff
        // We'll just have to deal with it for now...

        public static void RefreshPage()
        {
            // Only refresh if the page was open
            if(repoPage != null && repoPage.gameObject.activeInHierarchy)
            {
                repoPage.ClosePage(true);
                BuildPopup();
            }
        }

        public static void BuildPopup()
		{
            const float indentedX = 25f;

			repoPage = MenuAPI.CreateREPOPopupPage("Checks List", REPOPopupPage.PresetSide.Right, shouldCachePage: false, pageDimmerVisibility: true, spacing: 0f);
			repoPage.maskPadding = new Padding( left: 0f, top: 0f, right: 0f, bottom: 60f);
            
            // Headman Manor items
            repoPage.AddElementToScrollView(scrollView => 
            {
                REPOButton headerButton = MenuAPI.CreateREPOButton(
                    GetHeaderLabelManor(), () =>
                {
                    headmanManorExpanded = !headmanManorExpanded;
                    RefreshPage();
                }, scrollView, new Vector2(0f, 15f));

                scrollView.GetComponent<REPOScrollView>().spacing = -20f;
            
                return headerButton.rectTransform;
            },
            10f, 10f);

            if(headmanManorExpanded)
            {
                if (APSave.saveData.pellySpawning)
                {
                    List<string> pellyLabels = GetPellyLabelsForMap(LocationNames.headman_manor);

                    foreach(string pellyLabel in pellyLabels)
                    {
                        repoPage.AddElementToScrollView(scrollView =>
                        {
                            var label = MenuAPI.CreateREPOLabel(
                                pellyLabel,
                                scrollView,
                                new Vector2(indentedX, 0)
                            );
                
                            return label.rectTransform;
                        });
                    }
                }
                
                foreach (string valuable in LocationNames.all_valuables_headman_manor)
                {
                    string valuableLabel = GetValuableLabel(LocationNames.headman_manor, valuable);
                    
                    repoPage.AddElementToScrollView(scrollView =>
                    {
                        var label = MenuAPI.CreateREPOLabel(
                            valuableLabel,
                            scrollView,
                            new Vector2(indentedX, 0)
                        );
            
                        return label.rectTransform;
                    });
                    
                }
            }

            // McJannek Station items
            repoPage.AddElementToScrollView(scrollView => 
            {
                REPOButton headerButton = MenuAPI.CreateREPOButton(
                    GetHeaderLabelMcjannek(), () =>
                {
                    mcjannekStationEpanded = !mcjannekStationEpanded;
                    RefreshPage();
                }, scrollView, new Vector2(0f, 15f));
            
                return headerButton.rectTransform;
            },
            10f, 10f); // extra y padding

            if(mcjannekStationEpanded)
            {
                if (APSave.saveData.pellySpawning)
                {
                    List<string> pellyLabels = GetPellyLabelsForMap(LocationNames.mcjannek_station);

                    foreach(string pellyLabel in pellyLabels)
                    {
                        repoPage.AddElementToScrollView(scrollView =>
                        {
                            var label = MenuAPI.CreateREPOLabel(
                                pellyLabel,
                                scrollView,
                                new Vector2(indentedX, 0)
                            );
                
                            return label.rectTransform;
                        });
                    }
                }

                foreach (string valuable in LocationNames.all_valuables_mcjannek_station)
                {
                    string valuableLabel = GetValuableLabel(LocationNames.mcjannek_station, valuable);
                    
                    repoPage.AddElementToScrollView(scrollView =>
                    {
                        var label = MenuAPI.CreateREPOLabel(
                            valuableLabel,
                            scrollView,
                            new Vector2(indentedX, 0)
                        );
            
                        return label.rectTransform;
                    });
                    
                }
            }

            // Academy items
            repoPage.AddElementToScrollView(scrollView => 
            {
                REPOButton headerButton = MenuAPI.CreateREPOButton(
                    GetHeaderLabelAcademy(), () =>
                {
                    swiftbroomAcademyExpanded = !swiftbroomAcademyExpanded;
                    RefreshPage();
                }, scrollView, new Vector2(0f, 15f));

                return headerButton.rectTransform;
            },
            10f, 10f);

            if(swiftbroomAcademyExpanded)
            {
                if (APSave.saveData.pellySpawning)
                {
                    List<string> pellyLabels = GetPellyLabelsForMap(LocationNames.swiftbroom_academy);

                    foreach(string pellyLabel in pellyLabels)
                    {
                        repoPage.AddElementToScrollView(scrollView =>
                        {
                            var label = MenuAPI.CreateREPOLabel(
                                pellyLabel,
                                scrollView,
                                new Vector2(indentedX, 0)
                            );
                
                            return label.rectTransform;
                        });
                    }
                }

                foreach (string valuable in LocationNames.all_valuables_swiftbroom_academy)
                {
                    string valuableLabel = GetValuableLabel(LocationNames.swiftbroom_academy, valuable);
                    
                    repoPage.AddElementToScrollView(scrollView =>
                    {
                        var label = MenuAPI.CreateREPOLabel(
                            valuableLabel,
                            scrollView,
                            new Vector2(indentedX, 0)
                        );
            
                        return label.rectTransform;
                    });
                    
                }
            }

            // Museum items
            repoPage.AddElementToScrollView(scrollView => 
            {
                REPOButton headerButton = MenuAPI.CreateREPOButton(
                    GetHeaderLabelMuseum(), () =>
                {
                    museumOfHumanArtExpanded = !museumOfHumanArtExpanded;
                    RefreshPage();
                }, scrollView, new Vector2(0f, 15f));

                return headerButton.rectTransform;
            },
            10f, 10f);

            if(museumOfHumanArtExpanded)
            {
                if (APSave.saveData.pellySpawning)
                {
                    List<string> pellyLabels = GetPellyLabelsForMap(LocationNames.museum_of_human_art);

                    foreach(string pellyLabel in pellyLabels)
                    {
                        repoPage.AddElementToScrollView(scrollView =>
                        {
                            var label = MenuAPI.CreateREPOLabel(
                                pellyLabel,
                                scrollView,
                                new Vector2(indentedX, 0)
                            );
                
                            return label.rectTransform;
                        });
                    }
                }

                foreach (string valuable in LocationNames.all_valuables_museum_of_human_art)
                {
                    string valuableLabel = GetValuableLabel(LocationNames.museum_of_human_art, valuable);
                    
                    repoPage.AddElementToScrollView(scrollView =>
                    {
                        var label = MenuAPI.CreateREPOLabel(
                            valuableLabel,
                            scrollView,
                            new Vector2(indentedX, 0)
                        );
            
                        return label.rectTransform;
                    });
                    
                }
            }

            // Sunstone Valley Manor items
            repoPage.AddElementToScrollView(scrollView => 
            {
                REPOButton headerButton = MenuAPI.CreateREPOButton(
                    GetHeaderLabelSunstone(), () =>
                {
                    sunstoneValleyResortExpanded = !sunstoneValleyResortExpanded;
                    RefreshPage();
                }, scrollView, new Vector2(0f, 15f));

                return headerButton.rectTransform;
            },
            10f, 10f);

            if(sunstoneValleyResortExpanded)
            {
                if (APSave.saveData.pellySpawning)
                {
                    List<string> pellyLabels = GetPellyLabelsForMap(LocationNames.sunstone_valley_resort);

                    foreach(string pellyLabel in pellyLabels)
                    {
                        repoPage.AddElementToScrollView(scrollView =>
                        {
                            var label = MenuAPI.CreateREPOLabel(
                                pellyLabel,
                                scrollView,
                                new Vector2(indentedX, 0)
                            );
                
                            return label.rectTransform;
                        });
                    }
                }

                foreach (string valuable in LocationNames.all_valuables_sunstone_valley_resort)
                {
                    string valuableLabel = GetValuableLabel(LocationNames.sunstone_valley_resort, valuable);
                    
                    repoPage.AddElementToScrollView(scrollView =>
                    {
                        var label = MenuAPI.CreateREPOLabel(
                            valuableLabel,
                            scrollView,
                            new Vector2(indentedX, 0)
                        );
            
                        return label.rectTransform;
                    });
                    
                }
            }

            // Soul items
            repoPage.AddElementToScrollView(scrollView => 
            {
                REPOButton headerButton = MenuAPI.CreateREPOButton(
                    GetHeaderLabelSouls(), () =>
                {
                    soulsExpanded = !soulsExpanded;
                    RefreshPage();
                }, scrollView, new Vector2(0f, 15f));

                return headerButton.rectTransform;
            },
            10f, 10f);

            if(soulsExpanded)
            {
                foreach (string soul in LocationNames.all_monster_souls)
                {
                    string soulLabel = GetSoulLabel(soul);
                    
                    repoPage.AddElementToScrollView(scrollView =>
                    {
                        var label = MenuAPI.CreateREPOLabel(
                            soulLabel,
                            scrollView,
                            new Vector2(indentedX, 0)
                        );
            
                        return label.rectTransform;
                    });
                    
                }
            }

            // Shop items
            repoPage.AddElementToScrollView(scrollView => 
            {
                REPOButton headerButton = MenuAPI.CreateREPOButton(
                    GetHeaderLabelShop(), () =>
                {
                    shopExpanded = !shopExpanded;
                    RefreshPage();
                }, scrollView, new Vector2(0f, 15f));

                return headerButton.rectTransform;
            },
            10f, 10f);

            if(shopExpanded)
            {
                long totalShopChecks = (long)Plugin.connection.slotData["upgrade_locations"];

                for(int id = 1; id <= totalShopChecks; ++id)
                {
                    string shopItemLabel = GetShopItemLabel(id);

                    repoPage.AddElementToScrollView(scrollView =>
                    {
                        var label = MenuAPI.CreateREPOLabel(
                            shopItemLabel,
                            scrollView,
                            new Vector2(indentedX, 0)
                        );
            
                        return label.rectTransform;
                    });
                    
                }
            }
            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("<size=16>Back", () =>
			{
                repoPage.ClosePage(false);
                APMenuBuilder.BuildPopup();
			}, parent, new Vector2(395f, 40f)));

            repoPage.OpenPage(true);
        }

        private static List<string> GetPellyLabelsForMap(string mapName)
        {
            List<string> pellyLabels = new List<string>();

            foreach (string pellyType in LocationNames.all_pelly_types)
            {
                bool hasPelly = LocationUtils.WasPellyGathered(pellyType, mapName);
                pellyLabels.Add(GetPellyLabel(mapName, pellyType, hasPelly));
            }

            return pellyLabels;
        }

        private static string GetPellyLabel(string locationName, string pellyName, bool hasPelly)
        {
            // Collected
            if (hasPelly)
            {
                return "<size=12><color=" + whiteColor + ">" + pellyName;
            }
            // Not collected
            else
            {
                // Map Unlocked
                if (APSave.saveData.levelsUnlocked.ContainsKey(locationName))
                {
                    // In logic
                    if(HasEnoughStrengthForItem(pellyName) || 
                                APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.feather_drone])) ||
                                APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.zero_grav_drone])))
                        return "<size=12><color=" + greenColor + ">" + pellyName;
                    // Glitched logic
                    else
                        return "<size=12><color=" + yellowColor + ">" + pellyName;
                }
                // Not in logic
                else
                {
                    return "<size=12><color=" + redColor + ">" + pellyName;
                }
            }
        }

        private static string GetValuableLabel(string locationName, string valuable)
        {
            // Collected
            if (LocationUtils.GetValuablesGathered().Contains(valuable))
            {
                return "<size=12><color=" + whiteColor + ">" + valuable;
            }
            // Not collected
            else
            {
                // Map Unlocked
                if (APSave.saveData.levelsUnlocked.ContainsKey(locationName))
                {
                    // In logic
                    if(HasEnoughStrengthForItem(valuable) || 
                    APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.feather_drone])) ||
                    APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.zero_grav_drone])))
                        return "<size=12><color=" + greenColor + ">" + valuable;
                    
                    // Glitched Logic
                    else
                        return "<size=12><color=" + yellowColor + ">" + valuable;
                }
                // Not in logic
                else
                {
                    return "<size=12><color=" + redColor + ">" + valuable;
                }
            }
        }

        private static string GetHeaderLabelRed()
        {
            return "<size=14><color=" + redColor + ">";
        }

        private static string GetHeaderLabelYellow()
        {
            return "<size=14><color=" + yellowColor + ">";
        }

        private static string GetHeaderLabelGreen()
        {
            return "<size=14><color=" + greenColor + ">";
        }

        private static string GetHeaderLabelWhite()
        {
            return "<size=14><color=" + whiteColor + ">";
        }

        private static string GetHeaderLabelManor()
        {
            string header = "";

            // Is level unlocked
            if (!APSave.saveData.levelsUnlocked.ContainsKey(LocationNames.headman_manor))
            {
                header = GetHeaderLabelRed();
            }
            else
            {
                bool hasOneCheckInLogic = false;
                bool hasOneCheckInGlitchedLogic = false;

                List<string> pellyLabels = GetPellyLabelsForMap(LocationNames.headman_manor);
                foreach(string pellyLabel in pellyLabels)
                {
                    if (pellyLabel.Contains(greenColor))
                    {   
                        hasOneCheckInLogic = true;
                        break;
                    }
                    else if(pellyLabel.Contains(yellowColor))
                        hasOneCheckInGlitchedLogic = true;
                }

                if (!hasOneCheckInLogic)
                {
                    List<string> valuablesGathered = LocationUtils.GetValuablesGathered();
                    foreach (string valuable in LocationNames.all_valuables_headman_manor)
                    {
                        // Is there something more we can get
                        if (!valuablesGathered.Contains(valuable))
                        {
                            hasOneCheckInGlitchedLogic = true;
                            if(HasEnoughStrengthForItem(valuable) || 
                                APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.feather_drone])) ||
                                APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.zero_grav_drone])))
                            {
                                hasOneCheckInLogic = true;
                                break;
                            }
                        }
                    }
                }

                // At least one item is green
                if(hasOneCheckInLogic)
                    header = GetHeaderLabelGreen();

                // No greens left, but there's more yellows 
                else if(hasOneCheckInGlitchedLogic)
                    header = GetHeaderLabelYellow();

                // We must have all items collected
                else
                    header = GetHeaderLabelWhite();
            }

            if(headmanManorExpanded)
                header += "▼ " + LocationNames.headman_manor.Trim();
            else
                header += "▶ " + LocationNames.headman_manor.Trim();

            return header;
        }

        private static string GetHeaderLabelMcjannek()
        {
            string header = "";

            // Is level unlocked
            if (!APSave.saveData.levelsUnlocked.ContainsKey(LocationNames.mcjannek_station))
            {
                header = GetHeaderLabelRed();
            }
            else
            {
                bool hasOneCheckInLogic = false;
                bool hasOneCheckInGlitchedLogic = false;

                List<string> pellyLabels = GetPellyLabelsForMap(LocationNames.mcjannek_station);
                foreach(string pellyLabel in pellyLabels)
                {
                    if (pellyLabel.Contains(greenColor))
                    {   
                        hasOneCheckInLogic = true;
                        break;
                    }
                    else if(pellyLabel.Contains(yellowColor))
                        hasOneCheckInGlitchedLogic = true;
                }

                if (!hasOneCheckInLogic)
                {
                    List<string> valuablesGathered = LocationUtils.GetValuablesGathered();
                    foreach (string valuable in LocationNames.all_valuables_mcjannek_station)
                    {
                        // Is there something more we can get
                        if (!valuablesGathered.Contains(valuable))
                        {
                            hasOneCheckInGlitchedLogic = true;
                            if(HasEnoughStrengthForItem(valuable) || 
                                APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.feather_drone])) ||
                                APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.zero_grav_drone])))
                            {
                                hasOneCheckInLogic = true;
                                break;
                            }
                        }
                    }
                }

                // At least one item is green
                if(hasOneCheckInLogic)
                    header = GetHeaderLabelGreen();

                // No greens left, but there's more yellows 
                else if(hasOneCheckInGlitchedLogic)
                    header = GetHeaderLabelYellow();

                // We must have all items collected
                else
                    header = GetHeaderLabelWhite();
            }

            if(mcjannekStationEpanded)
                header += "▼ " + LocationNames.mcjannek_station.Trim();
            else
                header += "▶ " + LocationNames.mcjannek_station.Trim();

            return header;
        }
        
        private static string GetHeaderLabelAcademy()
        {
            string header = "";

            // Is level unlocked
            if (!APSave.saveData.levelsUnlocked.ContainsKey(LocationNames.swiftbroom_academy))
            {
                header = GetHeaderLabelRed();
            }
            else
            {
                bool hasOneCheckInLogic = false;
                bool hasOneCheckInGlitchedLogic = false;

                List<string> pellyLabels = GetPellyLabelsForMap(LocationNames.swiftbroom_academy);
                foreach(string pellyLabel in pellyLabels)
                {
                    if (pellyLabel.Contains(greenColor))
                    {   
                        hasOneCheckInLogic = true;
                        break;
                    }
                    else if(pellyLabel.Contains(yellowColor))
                        hasOneCheckInGlitchedLogic = true;
                }

                if (!hasOneCheckInLogic)
                {
                    List<string> valuablesGathered = LocationUtils.GetValuablesGathered();
                    foreach (string valuable in LocationNames.all_valuables_swiftbroom_academy)
                    {
                        // Is there something more we can get
                        if (!valuablesGathered.Contains(valuable))
                        {
                            hasOneCheckInGlitchedLogic = true;
                            if(HasEnoughStrengthForItem(valuable) || 
                                APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.feather_drone])) ||
                                APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.zero_grav_drone])))
                            {
                                hasOneCheckInLogic = true;
                                break;
                            }
                        }
                    }
                }
                
                // At least one item is green
                if(hasOneCheckInLogic)
                    header = GetHeaderLabelGreen();

                // No greens left, but there's more yellows 
                else if(hasOneCheckInGlitchedLogic)
                    header = GetHeaderLabelYellow();

                // We must have all items collected
                else
                    header = GetHeaderLabelWhite();
            }

            if(swiftbroomAcademyExpanded)
                header += "▼ " + LocationNames.swiftbroom_academy.Trim();
            else
                header += "▶ " + LocationNames.swiftbroom_academy.Trim();

            return header;
        }

        private static string GetHeaderLabelMuseum()
        {
            string header = "";

            // Is level unlocked
            if (!APSave.saveData.levelsUnlocked.ContainsKey(LocationNames.museum_of_human_art))
            {
                header = GetHeaderLabelRed();
            }
            else
            {
                bool hasOneCheckInLogic = false;
                bool hasOneCheckInGlitchedLogic = false;

                List<string> pellyLabels = GetPellyLabelsForMap(LocationNames.museum_of_human_art);
                foreach(string pellyLabel in pellyLabels)
                {
                    if (pellyLabel.Contains(greenColor))
                    {   
                        hasOneCheckInLogic = true;
                        break;
                    }
                    else if(pellyLabel.Contains(yellowColor))
                        hasOneCheckInGlitchedLogic = true;
                }

                if (!hasOneCheckInLogic)
                {
                    List<string> valuablesGathered = LocationUtils.GetValuablesGathered();
                    foreach (string valuable in LocationNames.all_valuables_museum_of_human_art)
                    {
                        // Is there something more we can get
                        if (!valuablesGathered.Contains(valuable))
                        {
                            hasOneCheckInGlitchedLogic = true;
                            if(HasEnoughStrengthForItem(valuable) || 
                                APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.feather_drone])) ||
                                APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.zero_grav_drone])))
                            {
                                hasOneCheckInLogic = true;
                                break;
                            }
                        }
                    }
                }
                
                // At least one item is green
                if(hasOneCheckInLogic)
                    header = GetHeaderLabelGreen();

                // No greens left, but there's more yellows 
                else if(hasOneCheckInGlitchedLogic)
                    header = GetHeaderLabelYellow();

                // We must have all items collected
                else
                    header = GetHeaderLabelWhite();
            }

            if(museumOfHumanArtExpanded)
                header += "▼ " + LocationNames.museum_of_human_art.Trim();
            else
                header += "▶ " + LocationNames.museum_of_human_art.Trim();

            return header;
        }

        private static string GetHeaderLabelSunstone()
        {
            string header = "";

            // Is level unlocked
            if (!APSave.saveData.levelsUnlocked.ContainsKey(LocationNames.sunstone_valley_resort))
            {
                header = GetHeaderLabelRed();
            }
            else
            {
                bool hasOneCheckInLogic = false;
                bool hasOneCheckInGlitchedLogic = false;

                List<string> pellyLabels = GetPellyLabelsForMap(LocationNames.sunstone_valley_resort);
                foreach(string pellyLabel in pellyLabels)
                {
                    if (pellyLabel.Contains(greenColor))
                    {   
                        hasOneCheckInLogic = true;
                        break;
                    }
                    else if(pellyLabel.Contains(yellowColor))
                        hasOneCheckInGlitchedLogic = true;
                }

                if (!hasOneCheckInLogic)
                {
                    List<string> valuablesGathered = LocationUtils.GetValuablesGathered();
                    foreach (string valuable in LocationNames.all_valuables_sunstone_valley_resort)
                    {
                        // Is there something more we can get
                        if (!valuablesGathered.Contains(valuable))
                        {
                            hasOneCheckInGlitchedLogic = true;
                            if(HasEnoughStrengthForItem(valuable) || 
                                APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.feather_drone])) ||
                                APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.zero_grav_drone])))
                            {
                                hasOneCheckInLogic = true;
                                break;
                            }
                        }
                    }
                }
                
                // At least one item is green
                if(hasOneCheckInLogic)
                    header = GetHeaderLabelGreen();

                // No greens left, but there's more yellows 
                else if(hasOneCheckInGlitchedLogic)
                    header = GetHeaderLabelYellow();

                // We must have all items collected
                else
                    header = GetHeaderLabelWhite();
            }

            if(sunstoneValleyResortExpanded)
                header += "▼ " + LocationNames.sunstone_valley_resort.Trim();
            else
                header += "▶ " + LocationNames.sunstone_valley_resort.Trim();

            return header;
        }
    
        private static bool HasRangedUnlocked()
        {
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.human_gun])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.gun])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.shotgun])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.photon_blaster])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.cart_cannon])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.cart_laser])))
                return true;
            return false;
        }

        private static bool HasExplosivesUnlocked()
        {
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.grenade])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.human_grenade])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.duct_taped_grenade])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.explosive_mine])))
                return true;

            return false;
        }

        private static bool HasMeleeUnlocked()
        {
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.baseball_bat])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.frying_pan])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.frying_pan])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.sword])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.human_adventure_cable])))
                return true;
            
            return false;
        }

        private static bool HasStunUnlocked()
        {
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.prodzap])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.tranq_gun])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.pulse_pistol])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.photon_blaster])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.boltzap])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.shock_grenade])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.stun_grenade])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.stun_mine])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.roll_drone])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.roll_staff])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.void_staff])))
                return true;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.zero_grav_staff])))
                return true;

            return false;
        }

        // First number is strength required to overpower them
        // Second number is strength required to pick up when stunned 
        // -1 means they cant be picked up in that state
        private static readonly Dictionary<string, List<int>> StrengthReqForSoulMap = new Dictionary<string, List<int>>
        {
            { LocationNames.animal_soul, new List<int> { 4, 4 } },
            { LocationNames.apex_predator_soul, new List<int> { -1, 0 } },
            { LocationNames.bella_soul, new List<int> { 9, 9 } },
            { LocationNames.birthday_boy_soul, new List<int> { 4, 4 } },
            { LocationNames.bowtie_soul, new List<int> { 7, 7 } },
            { LocationNames.chef_soul, new List<int> { 9, 9 } },
            { LocationNames.cleanup_crew_soul, new List<int> { 13, 13 } },
            { LocationNames.clown_soul, new List<int> { 13, 13 } },
            { LocationNames.elsa_soul, new List<int> { -1, 0 } },
            { LocationNames.gambit_soul, new List<int> { 9, 9 } },
            { LocationNames.headgrab_soul, new List<int> { 4, 4 } },
            { LocationNames.headman_soul, new List<int> { 13, 13 } },
            { LocationNames.heart_hugger_soul, new List<int> { 9, 9 } },
            { LocationNames.hidden_soul, new List<int> { 4, 4 } },
            { LocationNames.huntsman_soul, new List<int> { 9, 9 } },
            { LocationNames.loom_soul, new List<int> { 13, 13 } },
            { LocationNames.mentalist_soul, new List<int> { 4, 4 } },
            { LocationNames.oogly_soul, new List<int> { 9, 9 } },
            { LocationNames.peeper_soul, new List<int> { -1, -1 } },
            { LocationNames.reaper_soul, new List<int> { 9, 9 } },
            { LocationNames.robe_soul, new List<int> { 13, 13 } },
            { LocationNames.rugrat_soul, new List<int> { 4, 4 } },
            { LocationNames.shadow_child_soul, new List<int> { 9, 9 } },
            { LocationNames.spewer_soul, new List<int> { 4, 4 } },
            { LocationNames.tick_soul, new List<int> { 0, 0 } },
            { LocationNames.trudge_soul, new List<int> { 13, 13 } },
            { LocationNames.upscream_soul, new List<int> { 4, 4 } },
            { LocationNames.pony_soul, new List<int> { 9, 9 } }
        };

        private static bool HasEnoughStrengthForMonster(string soulName)
        {
            
            int numStrengthUnlocks = 0;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.upgrade_strength])))
            {
                numStrengthUnlocks = APSave.saveData.itemsReceived[ItemData.AddBaseId((ItemData.itemNameToID[ItemNames.upgrade_strength]))];
            }

            int strToOverpower = StrengthReqForSoulMap[soulName][0];
            int strToPickup = StrengthReqForSoulMap[soulName][1];
            
            if(strToOverpower == -1) // Cannot overpower
            {
                if(strToPickup == -1)   // Cannot stun either
                {
                    return false;
                }
                if(HasStunUnlocked() && strToPickup <= numStrengthUnlocks) // Stun + Strength required
                {
                    return true;
                }
                else // Either no stun or not enugh strnegth
                {
                    return false;
                }
            }
            else if(strToOverpower <= numStrengthUnlocks) // Can Overpower
            {
                return true;
            }
            else if(HasStunUnlocked() && strToPickup <= numStrengthUnlocks) // Can stun and pick up
            {
                return true;
            }

            // No in logic way to use strength to kill
            return false;
        }

        private static string GetHeaderLabelSouls()
        {
            string header = "";

            long combatLogic = (long)Plugin.connection.slotData["combat_logic"];
            bool combatInLogic = false;

            if(combatLogic == 0) // easy requires guns or explosives
            {
                if(HasRangedUnlocked() || HasExplosivesUnlocked())
                    combatInLogic = true;
            }
            else if(combatLogic == 1) // medium requires guns, explosives, melee, or stun + enough strength
            {
                if(HasRangedUnlocked() || HasExplosivesUnlocked() || HasMeleeUnlocked())
                    combatInLogic = true;
            }
            else // hard always has combat in logic
                combatInLogic = true;

            bool hasOneCheckAvailable = false;
            bool isMissingSoul = false;

            List<string> monsterSoulsGathered = LocationUtils.GetMonsterSoulsGathered();
            foreach (string soul in LocationNames.all_monster_souls)
            {
                // Is there something more in Logic
                if (!monsterSoulsGathered.Contains(soul))
                    if(combatInLogic || 
                        (combatLogic == 1 && HasEnoughStrengthForMonster(soul))) // soul is in logic if the stength table matches
                {
                    hasOneCheckAvailable = true;
                    break;
                }
                else
                {
                    isMissingSoul = true;
                }
            }
                
            // At least one item is green
            if(hasOneCheckAvailable)
                header = GetHeaderLabelGreen();

            // No green items but we're missing some souls still
            else if(isMissingSoul)
                header = GetHeaderLabelYellow(); // Can always get every soul, even if it's not in logic right now

            // We must have all souls collected
            else
                header = GetHeaderLabelWhite();

            if(soulsExpanded)
                header += "▼ " + "Souls";
            else
                header += "▶ " + "Souls";

            return header;
        }
    
        private static string GetSoulLabel(string soulName)
        {
            if(LocationUtils.GetMonsterSoulsGathered().Contains(soulName))
                return "<size=12><color=" + whiteColor + ">" + soulName;

            long combatLogic = (long)Plugin.connection.slotData["combat_logic"];
            bool combatInLogic = false;

            if(combatLogic == 0) // easy requires guns or explosives
            {
                if(HasRangedUnlocked() || HasExplosivesUnlocked())
                    combatInLogic = true;
            }
            else if(combatLogic == 1) // medium requires guns, explosives, melee, or stun + enough strength
            {
                if(HasRangedUnlocked() || HasExplosivesUnlocked() || HasMeleeUnlocked())
                    combatInLogic = true;
            }
            else // hard always has combat in logic
                combatInLogic = true;

            // Is there something more in Logic
            if (!LocationUtils.GetMonsterSoulsGathered().Contains(soulName))
                if(combatInLogic || 
                    (combatLogic == 1 && HasEnoughStrengthForMonster(soulName))) // soul is in logic if the stength table matches
                    return "<size=12><color=" + greenColor + ">" + soulName;

            return "<size=12><color=" + yellowColor + ">" + soulName; // Can always get every soul, even if it's not in logic right now
        }
    
        private static string GetHeaderLabelShop()
        {
            string header = "";

            int shopStockReceived = Plugin.connection.session.Items.AllItemsReceived
                .Count(item => Plugin.connection.session.Items.GetItemName(item.ItemId) == ItemNames.shop_stock);
            long currPossibleShopChecks = APSave.saveData.shopStockSlotData * (shopStockReceived + 1);
            long totalPossibleShopChecks = LocationUtils.GetLocationsMatchingPrefix("Upgrade Purchase").Count;

            // Special case for if there's dupes or if the player used commands to get more shop stock
            if(currPossibleShopChecks > totalPossibleShopChecks)
                currPossibleShopChecks = totalPossibleShopChecks;

            bool hasAllPossibleShopChecks = Enumerable.Range(1, (int)currPossibleShopChecks)
                .All(i => Plugin.connection.session.Locations.AllLocationsChecked
                    .Contains(ItemData.AddBaseId(i)));

            bool hasAllShopChecks = Enumerable.Range(1, (int)totalPossibleShopChecks)
                .All(i => Plugin.connection.session.Locations.AllLocationsChecked
                    .Contains(ItemData.AddBaseId(i)));

            
            // Player has not purchased every item available yet
            if (!hasAllPossibleShopChecks)
            {
                header = GetHeaderLabelGreen();
            }

            // Player has purchased every item available right now but there's more to purchase later
            else if(hasAllPossibleShopChecks && totalPossibleShopChecks != currPossibleShopChecks &&
                !hasAllShopChecks) // special case for shop checks that were gotten out of logic (collects, releases, or cheating)
            {
                header = GetHeaderLabelRed();
            }

            // Player has purchased every item
            else
            {
                header = GetHeaderLabelWhite();
            }

            if(shopExpanded)
                header += "▼ " + "Shop Upgrades";
            else
                header += "▶ " + "Shop Upgrades";

            return header;
        }

        private static string GetShopItemLabel(int id)
        {
            int shopStockReceived = Plugin.connection.session.Items.AllItemsReceived
                .Count(item => Plugin.connection.session.Items.GetItemName(item.ItemId) == ItemNames.shop_stock);
            long currPossibleShopChecks = APSave.saveData.shopStockSlotData * (shopStockReceived + 1);
            long totalPossibleShopChecks = LocationUtils.GetLocationsMatchingPrefix("Upgrade Purchase").Count;

            // Special case for if there's dupes or if the player used commands to get more shop stock
            if(currPossibleShopChecks > totalPossibleShopChecks)
                currPossibleShopChecks = totalPossibleShopChecks;

            if(Plugin.connection.session.Locations.AllLocationsChecked.Contains(ItemData.AddBaseId(id)))
                return "<size=12><color=" + whiteColor + ">Upgrade " + id;
            else if(id <= currPossibleShopChecks)
                return "<size=12><color=" + greenColor + ">Upgrade " + id;
            else 
                return "<size=12><color=" + redColor + ">Upgrade " + id;
        }

        private static readonly string Light = "Light";
        private static readonly string LightP = "Light+";
        private static readonly string LightPP = "Light++";
        private static readonly string Medium = "Medium";
        private static readonly string MediumP = "Medium+";
        private static readonly string MediumPP = "Medium++";
        private static readonly string MediumPPP = "Medium+++";
        private static readonly string MediumPPPP = "Medium++++";
        private static readonly string Heavy = "Heavy";
        private static readonly string HeavyP = "Heavy+";
        private static readonly string HeavyPP = "Heavy++";
        private static readonly string VeryHeavy = "VeryHeavy";

        private static readonly Dictionary<string, int> ValuableWeightToStrengthMap = new Dictionary<string, int>
        {
            {Light, 0},
            {LightP, 0},
            {LightPP, 0},
            {Medium, 0},
            {MediumP, 1},
            {MediumPP, 1},
            {MediumPPP, 2},
            {MediumPPPP, 2},
            {Heavy, 2},
            {HeavyP, 3},
            {HeavyPP, 3},
            {VeryHeavy, 4}
        };

        private static readonly Dictionary<string, int> StrengthReqForItemMap = new Dictionary<string, int>
        {
            // Pellys
            { LocationNames.standard_pelly, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.glass_pelly, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.gold_pelly, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyP] },

            // Headman Manor
            { LocationNames.goblet, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.uranium_mug, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.emerald_bracelet, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.ocarina, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.pocket_watch, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.music_box, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.instrument, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumP] },
            { LocationNames.doll, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.uranium_plate, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.globe, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.frog, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.toy_monkey, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.money, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.small_vase, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.radio, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.gramophone, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumP] },
            { LocationNames.ship_in_a_bottle, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.kettle, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightP] },
            { LocationNames.old_camera, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.magnifying_glass, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightPP] },
            { LocationNames.map, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightPP] },
            { LocationNames.vase, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.bottle, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.clown_doll, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPP] },
            { LocationNames.trophy, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.television, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Heavy] },
            { LocationNames.diamond_display, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.scream_doll, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumP] },
            { LocationNames.telescope, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPP] },
            { LocationNames.chunky_vase, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyPP] },
            { LocationNames.big_vase, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Heavy] },
            { LocationNames.piano, ValuableWeightToStrengthMap[ChecksListMenuBuilder.VeryHeavy] },
            { LocationNames.animal_crate, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Heavy] },
            { LocationNames.harp, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Heavy] },
            { LocationNames.painting, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Heavy] },
            { LocationNames.grandfather_clock, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Heavy] },
            { LocationNames.dinosaur, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Heavy] },
            { LocationNames.golden_statue, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyP] },
            { LocationNames.coffin, ValuableWeightToStrengthMap[ChecksListMenuBuilder.VeryHeavy] },

            // McJannek Station
            { LocationNames.keycard, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightPP] },
            { LocationNames.uranium_petri_dish, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.eraser, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightPP] },
            { LocationNames.pills, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.stapler, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.usb_stick, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.coffee_cup, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightP] },
            { LocationNames.smartwatch, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightPP] },
            { LocationNames.phone, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.bonsai, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.hdd, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPP] },
            { LocationNames.calculator, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.vhs, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightPP] },
            { LocationNames.camera, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.laptop, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.sample, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.sample_pack, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPP] },
            { LocationNames.fan, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.computer, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPP] },
            { LocationNames.printer_3d, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.propane_tank, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.scale, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPP] },
            { LocationNames.flashlight, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumP] },
            { LocationNames.fire_extinguisher, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumP] },
            { LocationNames.icepick, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPP] },
            { LocationNames.barrel, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Heavy] },
            { LocationNames.sample_cooler, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.big_sample, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.creature_leg, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyP] },
            { LocationNames.guitar, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.ice_saw, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.flamethrower, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Heavy] },
            { LocationNames.ice_block, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyP] },
            { LocationNames.snow_bike, ValuableWeightToStrengthMap[HeavyP] },
            { LocationNames.centrifuge, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyPP] },
            { LocationNames.sample_cooler_wide, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyPP] },
            { LocationNames.science_station, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyP] },
            { LocationNames.heavy_water, ValuableWeightToStrengthMap[ChecksListMenuBuilder.VeryHeavy] },
            { LocationNames.jackhammer, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.server_rack, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyP] },
            { LocationNames.cryo_pod, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyP] },

            // Swiftbroom Academy
            { LocationNames.eye_ball, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightP] },
            { LocationNames.diamond, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.bird_skull, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightP] },
            { LocationNames.bug, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.glowing_jar, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.small_gem, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.small_potion, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.chomp_book, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.love_potion, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.red_mushroom, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightP] },
            { LocationNames.pendant, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightP] },
            { LocationNames.fortune_card, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightP] },
            { LocationNames.levitation_potion, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightP] },
            { LocationNames.gem_box, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.crown, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.power_crystal, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.time_glass, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.goblin_head, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.tentacle, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.star_wand, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.poison_chalice, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPP] },
            { LocationNames.crystal, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.crystal_ball, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.eye_of_orpigox, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPPP] },
            { LocationNames.cube_of_knowledge, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyPP] },
            { LocationNames.master_potion, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.unicorn_horn, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumP] },
            { LocationNames.forever_candle, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Heavy] },
            { LocationNames.cauldron_box, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Heavy] },
            { LocationNames.spider_potion, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.griffin_statue, ValuableWeightToStrengthMap[ChecksListMenuBuilder.VeryHeavy] },
            { LocationNames.dragon_skull, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyPP] },
            { LocationNames.alchemy_staion, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Heavy] },
            { LocationNames.goblin_arm, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyP] },
            { LocationNames.dumgolfs_staff, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPPP] },
            { LocationNames.sword, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.broom, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPPP] },
            { LocationNames.troll_finger, ValuableWeightToStrengthMap[ChecksListMenuBuilder.VeryHeavy] },

            // Museum of Human Art
            { LocationNames.tooth, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.silverfish, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.rubendoll, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.goldfish, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.fish, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.cool_brain, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.toast, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.goldtooth, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.wire_figure, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightP] },
            { LocationNames.flesh_blob, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.banana_bow, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightPP] },
            { LocationNames.cubic_tower, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightP] },
            { LocationNames.car, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.ladybug, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPP] },
            { LocationNames.duck_man, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightP] },
            { LocationNames.cube_ball, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightP] },
            { LocationNames.cocktail, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.pimpleguy, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.plane, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.pacifier, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.monkeybox, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPP] },
            { LocationNames.gumball, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPP] },
            { LocationNames.handface, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.cubic_sculpture, ValuableWeightToStrengthMap[MediumPPP] },
            { LocationNames.teeth_bot, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumP] },
            { LocationNames.uranium_mug_deluxe, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPPP] },
            { LocationNames.golden_swirl, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyPP] },
            { LocationNames.boombox, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.gem_burger, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPPP] },
            { LocationNames.baby_head, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.egg, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.horse, ValuableWeightToStrengthMap[ChecksListMenuBuilder.VeryHeavy] },
            { LocationNames.worm, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyP] },
            { LocationNames.vinyl, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyPP] },
            { LocationNames.tray, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Heavy] },
            { LocationNames.milk, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Heavy] },
            { LocationNames.tall_guy, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyP] },
            { LocationNames.blender, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.traffic_light, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyP] },

            // Sunstone Valley Resort
            { LocationNames.golden_coin, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.golden_horse_shoe, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.golden_lock, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.lighter, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.magnet, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightPP] },
            { LocationNames.snow_globe, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightPP] },
            { LocationNames.mouth_harp, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Light] },
            { LocationNames.fossil, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.gold_bar, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPP] },
            { LocationNames.horse_on_wheels, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.lunch_box, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.post_card, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.sippy_cup, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightPP] },
            { LocationNames.snake_in_a_can, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.harmonica, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.pan_flute, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Medium] },
            { LocationNames.backpack, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightPP] },
            { LocationNames.cowboy_action_figure, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumP] },
            { LocationNames.cowboy_boot_trophy, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.fluffy_buddy, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightPP] },
            { LocationNames.mineral_case, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.rattlesnake, ValuableWeightToStrengthMap[ChecksListMenuBuilder.LightP] },
            { LocationNames.suitcase, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPP] },
            { LocationNames.banjo, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.golden_shovel, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPP] },
            { LocationNames.golden_wheel, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.energy_crystal_chunk, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyP] },
            { LocationNames.rocking_chair, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.distillery, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyPP] },
            { LocationNames.popcorn_stand, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyPP] },
            { LocationNames.golfcart, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyPP] },
            { LocationNames.shooting_cowboy, ValuableWeightToStrengthMap[ChecksListMenuBuilder.MediumPPP] },
            { LocationNames.bird_cage, ValuableWeightToStrengthMap[ChecksListMenuBuilder.Heavy] },
            { LocationNames.explosive_tower, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyP] },
            { LocationNames.zero_grav_crystal, ValuableWeightToStrengthMap[ChecksListMenuBuilder.HeavyP] }
        };

        private static bool HasEnoughStrengthForItem(string itemName)
        {
            int numStrengthUnlocks = 0;
            if(APSave.saveData.itemsReceived.ContainsKey(ItemData.AddBaseId(ItemData.itemNameToID[ItemNames.upgrade_strength])))
            {
                numStrengthUnlocks = APSave.saveData.itemsReceived[ItemData.AddBaseId((ItemData.itemNameToID[ItemNames.upgrade_strength]))];
            }

            if(numStrengthUnlocks >= StrengthReqForItemMap[itemName])
                return true;
            else
                return false;
        }
    }
}