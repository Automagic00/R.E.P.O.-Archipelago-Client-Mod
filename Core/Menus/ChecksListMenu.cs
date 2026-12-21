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

            foreach (string pelly in LocationNames.pellys)
            {
                bool hasPelly =  LocationUtils.WasPellyGathered(pelly, mapName);
                pellyLabels.Add(GetPellyLabel(mapName, pelly, hasPelly));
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
                // In logic
                if (APSave.saveData.levelsUnlocked.ContainsKey(locationName))
                {
                    return "<size=12><color=" + greenColor + ">" + pellyName;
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
                // In logic
                if (APSave.saveData.levelsUnlocked.ContainsKey(locationName))
                {
                    return "<size=12><color=" + greenColor + ">" + valuable;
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
                bool hasOneCheckAvailable = false;
                
                List<string> pellyLabels = GetPellyLabelsForMap(LocationNames.headman_manor);
                foreach(string pellyLabel in pellyLabels)
                {
                    if (pellyLabel.Contains(greenColor))
                    {   
                        hasOneCheckAvailable = true;
                        break;
                    }
                }

                if (!hasOneCheckAvailable)
                {
                    List<string> valuablesGathered = LocationUtils.GetValuablesGathered();
                    foreach (string valuable in LocationNames.all_valuables_headman_manor)
                    {
                        // Is there something more in Logic
                        if (!valuablesGathered.Contains(valuable))
                        {
                            hasOneCheckAvailable = true;
                            break;
                        }
                    }
                }

                // At least one item is green
                if(hasOneCheckAvailable)
                    header = GetHeaderLabelGreen();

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
                bool hasOneCheckAvailable = false;
                
                List<string> pellyLabels = GetPellyLabelsForMap(LocationNames.mcjannek_station);
                foreach(string pellyLabel in pellyLabels)
                {
                    if (pellyLabel.Contains(greenColor))
                    {   
                        hasOneCheckAvailable = true;
                        break;
                    }
                }

                if (!hasOneCheckAvailable)
                {
                    List<string> valuablesGathered = LocationUtils.GetValuablesGathered();
                    foreach (string valuable in LocationNames.all_valuables_mcjannek_station)
                    {
                        // Is there something more in Logic
                        if (!valuablesGathered.Contains(valuable))
                        {
                            hasOneCheckAvailable = true;
                            break;
                        }
                    }
                    }
                
                // At least one item is green
                if(hasOneCheckAvailable)
                    header = GetHeaderLabelGreen();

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
                bool hasOneCheckAvailable = false;
                
                List<string> pellyLabels = GetPellyLabelsForMap(LocationNames.swiftbroom_academy);
                foreach(string pellyLabel in pellyLabels)
                {
                    if (pellyLabel.Contains(greenColor))
                    {   
                        hasOneCheckAvailable = true;
                        break;
                    }
                }

                if (!hasOneCheckAvailable)
                {
                    List<string> valuablesGathered = LocationUtils.GetValuablesGathered();
                    foreach (string valuable in LocationNames.all_valuables_swiftbroom_academy)
                    {
                        // Is there something more in Logic
                        if (!valuablesGathered.Contains(valuable))
                        {
                            hasOneCheckAvailable = true;
                            break;
                        }
                    }
                }
                
                // At least one item is green
                if(hasOneCheckAvailable)
                    header = GetHeaderLabelGreen();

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
                bool hasOneCheckAvailable = false;
                
                List<string> pellyLabels = GetPellyLabelsForMap(LocationNames.museum_of_human_art);
                foreach(string pellyLabel in pellyLabels)
                {
                    if (pellyLabel.Contains(greenColor))
                    {   
                        hasOneCheckAvailable = true;
                        break;
                    }
                }

                if (!hasOneCheckAvailable)
                {
                    List<string> valuablesGathered = LocationUtils.GetValuablesGathered();
                    foreach (string valuable in LocationNames.all_valuables_museum_of_human_art)
                    {
                        // Is there something more in Logic
                        if (!valuablesGathered.Contains(valuable))
                        {
                            hasOneCheckAvailable = true;
                            break;
                        }
                    }
                }
                
                // At least one item is green
                if(hasOneCheckAvailable)
                    header = GetHeaderLabelGreen();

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
                bool hasOneCheckAvailable = false;
                
                List<string> pellyLabels = GetPellyLabelsForMap(LocationNames.sunstone_valley_resort);
                foreach(string pellyLabel in pellyLabels)
                {
                    if (pellyLabel.Contains(greenColor))
                    {   
                        hasOneCheckAvailable = true;
                        break;
                    }
                }

                if (!hasOneCheckAvailable)
                {
                    List<string> valuablesGathered = LocationUtils.GetValuablesGathered();
                    foreach (string valuable in LocationNames.all_valuables_sunstone_valley_resort)
                    {
                        // Is there something more in Logic
                        if (!valuablesGathered.Contains(valuable))
                        {
                            hasOneCheckAvailable = true;
                            break;
                        }
                    }
                }
                
                // At least one item is green
                if(hasOneCheckAvailable)
                    header = GetHeaderLabelGreen();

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
        private static readonly Dictionary<string, List<int>> StrengthReqMap = new Dictionary<string, List<int>>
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

            int strToOverpower = StrengthReqMap[soulName][0];
            int strToPickup = StrengthReqMap[soulName][1];
            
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

            //long combat_logic = (long)Plugin.connection.slotData["combat_logic"];
            long combat_logic = 1;
            bool combatInLogic = false;

            if(combat_logic == 0) // easy requires guns or explosives
            {
                if(HasRangedUnlocked() || HasExplosivesUnlocked())
                    combatInLogic = true;
            }
            else if(combat_logic == 1) // medium requires guns, explosives, melee, or stun + enough strength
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
                        (combat_logic == 1 && HasEnoughStrengthForMonster(soul))) // soul is in logic if the stength table matches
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

            //long combat_logic = (long)Plugin.connection.slotData["combat_logic"];
            long combat_logic = 1;
            bool combatInLogic = false;

            if(combat_logic == 0) // easy requires guns or explosives
            {
                if(HasRangedUnlocked() || HasExplosivesUnlocked())
                    combatInLogic = true;
            }
            else if(combat_logic == 1) // medium requires guns, explosives, melee, or stun + enough strength
            {
                if(HasRangedUnlocked() || HasExplosivesUnlocked() || HasMeleeUnlocked())
                    combatInLogic = true;
            }
            else // hard always has combat in logic
                combatInLogic = true;

            // Is there something more in Logic
            if (!LocationUtils.GetMonsterSoulsGathered().Contains(soulName))
                if(combatInLogic || 
                    (combat_logic == 1 && HasEnoughStrengthForMonster(soulName))) // soul is in logic if the stength table matches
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
    }
}