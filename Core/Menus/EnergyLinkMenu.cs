using MenuLib;
using MenuLib.MonoBehaviors;
using RepoAP.APLinks;
using UnityEngine;

namespace RepoAP
{
    public static class EnergyLinkMenuBuilder
    {
        private static REPOLabel truckEnergyLabel;
        private static REPOLabel bankEnergyLabel;
        private static REPOButton updateButton;
        private static REPOLabel withdrawWarningLabel;
        private static Transform parentTransform;

        private static int sliderValue;
        private const string goldColor = "#bf7c08";
        private const string whiteColor = "#edebe6";

        private const string redColor = "#7a000e";
        private const string greenColor = "#00ad2e";

		public static void BuildPopup()
		{
            
            REPOPopupPage repoPage = MenuAPI.CreateREPOPopupPage("Energy Link", REPOPopupPage.PresetSide.Right, shouldCachePage: false, pageDimmerVisibility: true, spacing: 1.5f);

            if (EnergyLink.EnergyLinkEnabled())
            {
                sliderValue = EnergyUtils.GetTruckEnergy();

                repoPage.AddElement(parent =>
                {
                    parentTransform = parent;
                    MenuAPI.CreateREPOLabel("<size=12><color=" + greenColor + ">Enabled", parent, new Vector2(395f, 260f));
                });

                repoPage.AddElement(parent => truckEnergyLabel = MenuAPI.CreateREPOLabel("placeholder text", parent, new Vector2(395f, 235f)));

                repoPage.AddElement(parent => bankEnergyLabel = MenuAPI.CreateREPOLabel("placeholder text", parent, new Vector2(395f, 210f)));
                
                repoPage.AddElement(parent => MenuAPI.CreateREPOLabel("<size=9><color=" + greenColor + ">1 <color=" + whiteColor + ">REPO enery unit is <color=" + 
                    greenColor + ">100 mil <color=" + whiteColor + ">AP energy units", parent, new Vector2(395f, 195f)));

                repoPage.AddElement(parent => MenuAPI.CreateREPOSlider("Desired Truck Energy", "<size=12>Less than your current will deposit, more will withdraw", 
                    OnSliderValueChanged, parent, new Vector2(395f, 150f), 0, 100, EnergyUtils.GetTruckEnergy()));

                repoPage.AddElement(parent => updateButton = MenuAPI.CreateREPOButton("placeholder text", () =>
                {
                    ;
                }, parent, new Vector2(585f, 120f)));

                repoPage.AddElement(parent => withdrawWarningLabel = MenuAPI.CreateREPOLabel("", parent, new Vector2(395f, 100f)));

                UpdateAllText();
            }

            else
            {
                repoPage.AddElement(parent => MenuAPI.CreateREPOLabel("<size=12><color=" + greenColor + ">Disabled", parent, new Vector2(395f, 260f)));
            }
			
            repoPage.AddElement(parent => MenuAPI.CreateREPOButton("<size=16>Back", () =>
			{
                repoPage.ClosePage(false);
                LinkServicesMenuBuilder.BuildPopup();
			}, parent, new Vector2(395f, 40f)));

            repoPage.OpenPage(true);
        }

        private static void OnSliderValueChanged(int value)
        {
            sliderValue = value;
            UpdateAllText();
        }

        private static bool isWithdrawing()
        {
            return sliderValue > EnergyUtils.GetTruckEnergy();
        }

        private static bool isDepositing()
        {
            return sliderValue < EnergyUtils.GetTruckEnergy();
        }

        public static void UpdateAllText()
        {
            if (!EnergyLink.EnergyLinkEnabled()) // Shouldn't happen but just in case
                return;

            if(truckEnergyLabel != null)
                UnityEngine.Object.Destroy(truckEnergyLabel.gameObject);

            truckEnergyLabel = MenuAPI.CreateREPOLabel("<size=12><color=" + whiteColor + ">Current Truck Energy: <size=20><color=" + goldColor + ">" + EnergyUtils.GetTruckEnergy(), parentTransform, new Vector2(395f, 235f));

            if(bankEnergyLabel != null)
                UnityEngine.Object.Destroy(bankEnergyLabel.gameObject);
            bankEnergyLabel = MenuAPI.CreateREPOLabel("<size=12><color=" + whiteColor + ">Global Bank Energy: <size=20><color=" + goldColor + ">" + EnergyLink.ConvertAPEnergyToREPOEnergy(EnergyLink.GetGlobalBankEnergy()), parentTransform, new Vector2(395f, 210f));

            if(updateButton != null)
                UnityEngine.Object.Destroy(updateButton.gameObject);

            if(withdrawWarningLabel != null)
                UnityEngine.Object.Destroy(withdrawWarningLabel.gameObject);

            if(isDepositing())
            {
                updateButton = MenuAPI.CreateREPOButton("<size=20><color=" + greenColor + ">Deposit", () =>
                {
                    OnWithdrawDepositClicked();
                }, parentTransform, new Vector2(585f, 120f));

            }
            else if(isWithdrawing())
            {
                if(EnergyLink.CanAddEnergyToGlobalBank(EnergyUtils.GetTruckEnergy() - sliderValue))
                {
                    updateButton = MenuAPI.CreateREPOButton("<size=20><color=" + greenColor + ">Withdraw", () =>
                    {
                        OnWithdrawDepositClicked();
                    }, parentTransform, new Vector2(585f, 120f));
                }
                else
                {
                    updateButton = MenuAPI.CreateREPOButton("<size=20><color=" + redColor + ">Withdraw", () =>
                    {
                        ;
                    }, parentTransform, new Vector2(585f, 120f));

                    withdrawWarningLabel = MenuAPI.CreateREPOLabel("<size=16><color=" + redColor + ">Bank does not have enough funds", parentTransform, new Vector2(395f, 100f));
                }
            }
            else
            {
                updateButton = MenuAPI.CreateREPOButton("<size=20><color=" + whiteColor + ">No Change", () =>
                {
                    ;
                }, parentTransform, new Vector2(585f, 120f));
            }
        }

        private static void OnWithdrawDepositClicked()
        {
            if (!EnergyLink.EnergyLinkEnabled())
                return;

            if(isDepositing())
            {
                Plugin.Logger.LogInfo("Deposit Clicked, depositing amount: " + (EnergyUtils.GetTruckEnergy() - sliderValue));
            }
            else if(isWithdrawing())
            {
                Plugin.Logger.LogInfo("Withdraw Clicked, withdrawing amount: " + (sliderValue - EnergyUtils.GetTruckEnergy()));
            }

            int deltaEnergy = EnergyUtils.GetTruckEnergy() - sliderValue;

            EnergyUtils.AddEnergyToTruck(deltaEnergy * -1);

            EnergyLink.AddEnergyToGlobalBank(deltaEnergy);

            UpdateAllText();
        }

    }
}