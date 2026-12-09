using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Photon.Pun;
using UnityEngine;
using Archipelago.MultiClient.Net;
using Archipelago.MultiClient.Net.Converters;
using Archipelago.MultiClient.Net.Helpers;
using Archipelago.MultiClient.Net.Models;
using Archipelago.MultiClient.Net.Packets;
using static RepoAP.Plugin;
using Photon.Realtime;

namespace RepoAP.APLinks
{
    // Base class for all links to inherit from
    public class LinkBase : IEquatable<LinkBase> 
    {
        //
		// Summary:
		//     The Timestamp of the created EnergyLink object
		public DateTime Timestamp { get; internal set; }

		//
		// Summary:
		//     The name of the player who sent the EnergyLink
		public string Source { get; internal set; }

		//
		// Summary:
		//     The full text to print for players receiving the EnergyLink. Can be null
		public string Cause { get; internal set; }

        public LinkBase(string sourcePlayer, string cause = null) 
        {
			Timestamp = DateTime.UtcNow;
			Source = sourcePlayer;
			Cause = cause;
		}

        internal static bool TryParse(Dictionary<string, JToken> data, out LinkBase linkBase) 
        {
            try 
            {
                if (!data.TryGetValue("time", out var timeVal) ||
                    !data.TryGetValue("source", out var sourceVal)) 
                {
                    linkBase = null;
                    return false;
                }

                string cause = null;
                if (data.TryGetValue("cause", out var causeVal)) 
                {
                    cause = causeVal.ToString();
                }

                linkBase = new LinkBase(sourceVal.ToString(), cause) 
                {
                    Timestamp = UnixTimeConverter.UnixTimeStampToDateTime(timeVal.ToObject<double>())
                };
                return true;
            }
            catch 
            {
                linkBase = null;
                return false;
            }
        }

        public virtual bool Equals(LinkBase other) 
        {
			if ((object)other == null) 
            {
				return false;
			}

			if ((object)this != other) 
            {
				return false;
			}

			if (Source != other.Source ||
                Cause != other.Cause ||
				!Timestamp.Date.Equals(other.Timestamp.Date) || 
				Timestamp.Hour != other.Timestamp.Hour || 
				Timestamp.Minute != other.Timestamp.Minute ||
				Timestamp.Second != other.Timestamp.Second) 
			{
				return false;
			}

			return true;
		}

		public override bool Equals(object obj) 
        {
			if (obj == null) 
            {
				return false;
			}

			if (obj.GetType() != GetType()) 
            {
				return false;
			}

			if (this != obj as LinkBase) 
            {
				return false;
			}

			return Equals((LinkBase)obj);
		}

		public override int GetHashCode() 
        {
			return (Timestamp.GetHashCode() * 397) ^ ((Source != null) ? Source.GetHashCode() : 0);
		}

		public static bool operator ==(LinkBase lhs, LinkBase rhs) 
        {
			return lhs?.Equals(rhs) ?? ((object)rhs == null);
		}

		public static bool operator !=(LinkBase lhs, LinkBase rhs) 
        {
            return !(lhs == rhs);
		}
    }

    public class DamageLink: LinkBase
    {
        //
        // Summary:
        //     The amount of damage points taken by the player who sent the DamageLink
        public int DamageAmount { get; internal set; }

        public DamageLink(int damageAmount, string sourcePlayer, string cause = null) 
            : base(sourcePlayer, cause)
        {
            DamageAmount = damageAmount;
		}

        public override bool Equals(LinkBase other) 
        {
            if (other is not DamageLink otherDamageLink)
                return false;

			if (!base.Equals(other))
                return false;

			if (this.DamageAmount != otherDamageLink.DamageAmount) 
			{
				return false;
			}

			return true;
		}

        internal static bool TryParse(Dictionary<string, JToken> data, out DamageLink damageLink) 
        {
            try 
            {
                if (!data.TryGetValue("damageAmount", out var damageVal) ||
                    !data.TryGetValue("time", out var timeVal) ||
                    !data.TryGetValue("source", out var sourceVal))
                {
                    damageLink = null;
                    return false;
                }

                string cause = null;
                if (data.TryGetValue("cause", out var causeVal)) 
                {
                    cause = causeVal.ToString();
                }

                damageLink = new DamageLink(damageVal.ToObject<int>(), sourceVal.ToString(), cause) 
                {
                    Timestamp = UnixTimeConverter.UnixTimeStampToDateTime(timeVal.ToObject<double>())
                };
                return true;
            }
            catch 
            {
                damageLink = null;
                return false;
            }
        }
    }

    public class RingLink: LinkBase
    {
        //
        // Summary:
        //     The net change in currency from the source of the RingLink
        public int DeltaCurrency { get; internal set; }

        public RingLink(int deltaCurrency, string sourcePlayer, string cause = null) 
            : base(sourcePlayer, cause)
        {
            DeltaCurrency = deltaCurrency;
		}

        public override bool Equals(LinkBase other) 
        {
            if (other is not RingLink otherRingLink)
                return false;

			if (!base.Equals(other))
                return false;

			if (this.DeltaCurrency != otherRingLink.DeltaCurrency) 
			{
				return false;
			}

			return true;
		}

        internal static bool TryParse(Dictionary<string, JToken> data, out RingLink ringLink) 
        {
            try 
            {
                if (!data.TryGetValue("deltaCurrency", out var currVal) ||
                    !data.TryGetValue("time", out var timeVal) ||
                    !data.TryGetValue("source", out var sourceVal))
                {
                    ringLink = null;
                    return false;
                }

                string cause = null;
                if (data.TryGetValue("cause", out var causeVal)) 
                {
                    cause = causeVal.ToString();
                }

                ringLink = new RingLink(currVal.ToObject<int>(), sourceVal.ToString(), cause) 
                {
                    Timestamp = UnixTimeConverter.UnixTimeStampToDateTime(timeVal.ToObject<double>())
                };
                return true;
            }
            catch 
            {
                ringLink = null;
                return false;
            }
        }
    }

    /*
    public class EnergyLink: LinkBase
    {
        //
        // Summary:
        //     The net change in energy from the source of the EnergyLink
        public int DeltaEnergy { get; internal set; }

        public EnergyLink(int deltaEnergy, string sourcePlayer, string cause = null) 
            : base(sourcePlayer, cause)
        {
            DeltaEnergy = deltaEnergy;
		}

        public override bool Equals(LinkBase other) 
        {
            if (other is not EnergyLink otherEnergyLink)
                return false;

			if (!base.Equals(other))
                return false;

			if (this.DeltaEnergy != otherEnergyLink.DeltaEnergy) 
			{
				return false;
			}

			return true;
		}

        internal static bool TryParse(Dictionary<string, JToken> data, out EnergyLink energyLink) 
        {
            try 
            {
                if (!data.TryGetValue("deltaEnergy", out var deltaEnergy) ||
                    !data.TryGetValue("time", out var timeVal) ||
                    !data.TryGetValue("source", out var sourceVal))
                {
                    energyLink = null;
                    throw new InvalidOperationException("Received invalid EnergyLinkPacket");
                }

                string cause = null;
                if (data.TryGetValue("cause", out var causeVal)) 
                {
                    cause = causeVal.ToString();
                }

                energyLink = new EnergyLink(deltaEnergy.ToObject<int>(), sourceVal.ToString(), cause) 
                {
                    Timestamp = UnixTimeConverter.UnixTimeStampToDateTime(timeVal.ToObject<double>())
                };
                return true;
            }
            catch 
            {
                Debug.Log("Error decoding EnergyLink Packet");
                Debug.Log("Received Packet is: " + JsonConvert.SerializeObject(data, Formatting.Indented));
                energyLink = null;
                return false;
            }
        }
    }
    */
}