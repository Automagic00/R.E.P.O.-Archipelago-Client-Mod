/*
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Converters;
using Archipelago.MultiClient.Net.Helpers;
using Archipelago.MultiClient.Net.Models;
using Archipelago.MultiClient.Net.Packets;
using Newtonsoft.Json.Linq;
using Photon.Pun;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using static ModulePropSwitch;
using static RepoAP.ArchipelagoConnection;
using static RepoAP.Plugin;
using static System.Collections.Specialized.BitVector32;

// This mimics the whole structure of the DeathLink and DeathLinkService at
// https://github.com/ArchipelagoMW/Archipelago.MultiClient.Net/blob/main/Archipelago.MultiClient.Net/BounceFeatures/DeathLink/
// If Archipelago.MultiClient.Net adds a service for it in the future (highly likely), we can get rid of this and use theirs

namespace RepoAP.APLinks {

	public class EnergyLinkUtils
	{
        public static EnergyLinkService energyLinkService;
		public static int EnergyLinkCharge = 0;

		internal static bool EnergyLinkEnabled()
        {
			//TODO
			return (bool)Plugin.connection?.slotData?.ContainsKey("EnergyLink");
            //return (Plugin.BoundConfig.OverrideMWDamagelink.Value && Plugin.BoundConfig.Damagelink.Value) || (!Plugin.BoundConfig.OverrideMWDamagelink.Value && (bool)Plugin.connection.slotData["damage_link"]);
        }

		public static void OnEnergyLinkUpdated(JToken originalValue, JToken newValue, Dictionary<string, JToken> additionalArguments)
		{
			Debug.Log($"EnergyLink changed from {originalValue} to {newValue}");

			int newEnergy = newValue.ToObject<int>();
		}

		internal static void InitEnergyLink(ArchipelagoSession session) 
        {
            energyLinkService = session.CreateEnergyLinkService();
            energyLinkService.EnableEnergyLink();
            energyLinkService.OnEnergyLinkReceived += EnergyLinkHandler.OnEnergyLinkReceived;
        }

		internal static void DeleteEnergyLink() 
        {
			if(energyLinkService == null)
				return;
				
			energyLinkService.DisableEnergyLink();
			energyLinkService.OnEnergyLinkReceived -= EnergyLinkHandler.OnEnergyLinkReceived;
			energyLinkService = null;

			RepoAP.Plugin.connection.session.DataStorage["EnergyLink"].OnValueChanged -= OnEnergyLinkUpdated;
        }
	}


	public class EnergyLinkService {
		//
		// Summary:
		//     event for clients to hook into and decide what to do with the received EnergyLink
		public delegate void EnergyLinkReceivedHandler(EnergyLink EnergyLink);

		private readonly IArchipelagoSocketHelper socket;
		private readonly IConnectionInfoProvider connectionInfoProvider;

		private EnergyLink lastSentEnergyLink;

		//
		// Summary:
		//     whenever one is received from the server as a bounce packet.
		public event EnergyLinkReceivedHandler OnEnergyLinkReceived;

		internal EnergyLinkService(IArchipelagoSocketHelper socket, IConnectionInfoProvider connectionInfoProvider) {
			this.socket = socket;
			this.connectionInfoProvider = connectionInfoProvider;
			socket.PacketReceived += OnPacketReceived;
		}

		public void OnPacketReceived(ArchipelagoPacketBase packet) {
			Debug.Log("OnPacketReceived called");

			Debug.Log($"Has handler? {OnEnergyLinkReceived != null}"); 
			if (packet is not BouncedPacket bouncedPacketT)
				Debug.Log($"Packet type: {packet.GetType().Name}");
			else
				Debug.Log($"Tags contains EnergyLink? {bouncedPacketT.Tags.Contains("EnergyLink")}");
			if(this.OnEnergyLinkReceived == null)
				Debug.Log("OnEnergyLinkReceived is null");

			if (packet is BouncedPacket bouncedPacket && bouncedPacket.Tags.Contains("EnergyLink") && 
				EnergyLink.TryParse(bouncedPacket.Data, out var energyLink) && 
				(!(lastSentEnergyLink != null) || !(lastSentEnergyLink == energyLink)) && 
				this.OnEnergyLinkReceived != null) 
			{
				this.OnEnergyLinkReceived(energyLink);
			}
		}

		//
		// Summary:
		//     Formats and sends a Bounce packet using the provided EnergyLink object.
		//
		// Parameters:
		//   EnergyLink:
		//     the information of the EnergyLink which occurred. Must at least contain the EnergyLink.Source.
		//
		//
		// Exceptions:
		//   T:Archipelago.MultiClient.Net.Exceptions.ArchipelagoSocketClosedException:
		//     The websocket connection is not alive

		public void SendEnergyLink(EnergyLink EnergyLink) {
			BouncePacket bouncePacket = new BouncePacket {
				Games = new List<string> { "R.E.P.O" },
				Slots = new List<int> { connectionInfoProvider.Slot },
				Tags = new List<string> { "EnergyLink" },
				Data = new Dictionary<string, JToken>
				{
					{ "deltaEnergy", EnergyLink.DeltaEnergy },
					{ "time", EnergyLink.Timestamp.ToUnixTimeStamp() },
					{ "source", EnergyLink.Source }
				}
			};
			if (EnergyLink.Cause != null) {
				bouncePacket.Data.Add("cause", EnergyLink.Cause);
			}

			lastSentEnergyLink = EnergyLink;
			

			Debug.Log("Sending EnergyLink Packet");
			connection.session.Socket.SendPacketAsync(bouncePacket);
			Debug.Log("Sent EnergyLink Packet");

		}

		public BouncedPacket DebugGetAsBouncedPacket(EnergyLink EnergyLink) {
			BouncedPacket bouncePacket = new BouncedPacket {
				Games = new List<string> { "R.E.P.O" },
				Slots = new List<int> { connectionInfoProvider.Slot },
				Tags = new List<string> { "EnergyLink" },
				Data = new Dictionary<string, JToken>
				{
					{ "deltaEnergy", EnergyLink.DeltaEnergy },
					{ "time", EnergyLink.Timestamp.ToUnixTimeStamp() },
					{ "source", EnergyLink.Source }
				}
			};
			if (EnergyLink.Cause != null) {
				bouncePacket.Data.Add("cause", EnergyLink.Cause);
			}

			return bouncePacket;
		}

		//
		// Summary:
		//     Adds "EnergyLink" to your Archipelago.MultiClient.Net.ArchipelagoSession's tags
		//     EnergyLinkService.OnEnergyLinkReceived
		//     events
		public void EnableEnergyLink() {
			if (Array.IndexOf(connectionInfoProvider.Tags, "EnergyLink") == -1) 
			{
				connectionInfoProvider.UpdateConnectionOptions(connectionInfoProvider.Tags.Concat(new string[1] { "EnergyLink" }).ToArray());
				Debug.Log("Conection Tags have been updated to:" + string.Join(", ", connectionInfoProvider.Tags));
			}
		}

		//
		// Summary:
		//     Removes the "EnergyLink" tag from your Archipelago.MultiClient.Net.ArchipelagoSession
		//     and opts out of further EnergyLinkService.OnEnergyLinkReceived
		//     events
		public void DisableEnergyLink() {
			if(connectionInfoProvider == null)
				return;

			if (Array.IndexOf(connectionInfoProvider.Tags, "EnergyLink") != -1) 
			{
				connectionInfoProvider.UpdateConnectionOptions(connectionInfoProvider.Tags.Where((string t) => t != "EnergyLink").ToArray());
				Debug.Log("Conection Tags have been updated to:" + string.Join(", ", connectionInfoProvider.Tags));
			}
		}
	}

	public static class EnergyLinkProvider {
		// ReSharper disable once UnusedMember.Global
		/// <summary>
		///     creates and returns a <see cref="EnergyLinkService"/> for this <paramref name="session"/>.
		/// </summary>
		public static EnergyLinkService CreateEnergyLinkService(this ArchipelagoSession session) {
			return new EnergyLinkService(session.Socket, session.ConnectionInfo);
		}
	}

	class EnergyLinkHandler
	{
		public static void OnEnergyLinkReceived(EnergyLink energyLinkObject)
		{
			// todo

			//Plugin.connection.
			Debug.Log("Recieved Energy Link");
			if (energyLinkObject != null) 
			{
				// Charging Station stuff
				// refer to https://thunderstore.io/c/repo/p/Jettcodey/Extract_Crystals_In_Levels/source/ for guidance
				// TODO check that visual and multiplayer connections work with this 
				if (energyLinkObject.DeltaEnergy != 0) {
					if (GameManager.Multiplayer() && !PhotonNetwork.IsMasterClient) 
					{
						return;
					}

					Debug.Log("Starting logic to update charging station");

					try 
					{
						int currentCharge = EnergyLinkUtils.EnergyLinkCharge;
						int newCharge = 0;

						// Update Charge Station save value
						{

							StatsManager.instance.runStats.TryGetValue("chargingStationChargeTotal", out currentCharge);

							newCharge = currentCharge + energyLinkObject.DeltaEnergy;
							
							Debug.Log("chargingStationCharge is: " + currentCharge.ToString());
							Debug.Log("chargingStationCharge will be: " + newCharge.ToString());
							
							EnergyLinkUtils.EnergyLinkCharge = newCharge;
							StatsManager.instance.runStats["chargingStationChargeTotal"] = newCharge;
							StatsManager.instance.runStats["chargingStationCharge"] = newCharge;
							
							Debug.Log("chargingStationCharge is now : " + (StatsManager.instance.runStats["chargingStationChargeTotal"]).ToString());
						}

						// Update Charge Station Visually (if loaded)
						ChargingStation chargingStation = ChargingStation.instance;
						if (chargingStation != null) 
						{
							Debug.Log("chargingStation instance is not null");
							
							PhotonView component = ((Component)chargingStation).GetComponent<PhotonView>();
							if ((UnityEngine.Object)(object)component != (UnityEngine.Object)null) {
								MethodInfo method = typeof(ChargingStation).GetMethod("ChargingStationSegmentChangedRPC", BindingFlags.Instance | BindingFlags.NonPublic);
								if (method != null) {
									Debug.Log("Calling ChargingStationSegmentChangedRPC method");
									
									method.Invoke(chargingStation, new object[2] 
									{ 
										(byte)(newCharge),
										default(PhotonMessageInfo)
									});
								}
							}
							FieldInfo field = typeof(ChargingStation).GetField("chargeInt", BindingFlags.Instance | BindingFlags.NonPublic);
							if (field != null) {
								
								Debug.Log("field instance is not null");
								
								field.SetValue(chargingStation, newCharge / 10);
							}
							FieldInfo field2 = typeof(ChargingStation).GetField("chargeTotal", BindingFlags.Instance | BindingFlags.NonPublic);
							if (field2 != null) {
								
								Debug.Log("field2 instance is not null");
								
								field2.SetValue(chargingStation, newCharge);
							}
							FieldInfo field3 = typeof(ChargingStation).GetField("chargeFloat", BindingFlags.Instance | BindingFlags.NonPublic);
							if (field3 != null) {
								
								Debug.Log("field3 instance is not null");
								
								field3.SetValue(chargingStation, (float)newCharge / 100f);
							}
							FieldInfo field4 = typeof(ChargingStation).GetField("chargeSegmentCurrent", BindingFlags.Instance | BindingFlags.NonPublic);
							if (field4 != null) {
								
								Debug.Log("field4 instance is not null");
								
								field4.SetValue(chargingStation, Mathf.RoundToInt((float)newCharge / 100f * 40f));
							}
							FieldInfo field5 = typeof(ChargingStation).GetField("chargeScaleTarget", BindingFlags.Instance | BindingFlags.NonPublic);
							if (field5 != null) {
								Debug.Log("field5 instance is not null");
								
								field5.SetValue(chargingStation, (float)newCharge / 100f);
							}
						}
					}
					catch (Exception ex) {
						Debug.LogException(ex);
					}
				}
			}
		}
	}
}
*/