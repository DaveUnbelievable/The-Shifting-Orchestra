using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public class GigOffer
{
    public GigOfferTier Tier {get; private set; }
    public List<GigRequirement> Requirements { get; private set; }
    public int MoneyReward { get; private set; }
    public int ReputationReward { get; private set; }

    public GigOffer()
    {
        int currentReputation = RunManager.Instance.CurrentRunData.CurrentReputation;
        // get tier
        List<GigOfferTier> possibleTiers = new List<GigOfferTier>();
        foreach (GigOfferTier tier in RunManager.Instance.GigOfferTiers)
        {
            if (tier.MinReputation <= currentReputation && currentReputation <= tier.MaxReputation)
            {
                possibleTiers.Add(tier);
            }
        }
        Tier = possibleTiers[Random.Range(0, possibleTiers.Count)];
        // create list of requirements for the gig offer
        Requirements = new List<GigRequirement>
        {
            // add orchestra size requirement
            new GigRequirement(Enums.GigRequirementType.ORCHESTRA_SIZE, Enums.GigRequirementImportance.VERY_IMPORTANT)
        };
        // 50% chance of even having a tempo/volume requirement -> only one of them can be requirement at a time, not both
        if (Random.value < 0.5f)
        {
            Enums.GigRequirementImportance importance = GetRandomImportance();
            // add tempo requirement
            if (Random.value < 0.5f)
            {
                Requirements.Add(new GigRequirement(Enums.GigRequirementType.TEMPO, importance));
            }
            // add volume requirement
            else
            {
                Requirements.Add(new GigRequirement(Enums.GigRequirementType.VOLUME, importance));
            }
        }
        // amount of instrument requirements
        int instrumentRequirementAmount = Random.Range(GameDatabase.Instance.GigMinInstrumentRequirementAmount, GameDatabase.Instance.GigMaxInstrumentRequirementAmount + 1);
        // list of unused instrument types
        List<Enums.InstrumentType> unusedInstrumentTypes = new List<Enums.InstrumentType>();
        foreach (Enums.InstrumentType instrumentType in Enum.GetValues(typeof(Enums.InstrumentType)))
        {
            unusedInstrumentTypes.Add(instrumentType);
        }
        instrumentRequirementAmount = Mathf.Min(instrumentRequirementAmount, unusedInstrumentTypes.Count);
        // create requirements
        for (int i = 0; i < instrumentRequirementAmount; i++)
        {
            Enums.GigRequirementImportance importance = GetRandomImportance();
            // create a new gig requirement and add it to the list of requirements
            GigRequirement requirement = new GigRequirement(unusedInstrumentTypes, importance);
            Enums.InstrumentType instrumentType = (Enums.InstrumentType)requirement.PreferredInstrumentProminence?.Key;
            // add the unique requirement to the list of requirements
            Requirements.Add(requirement);
            // remove instrument type from unused types
            unusedInstrumentTypes.Remove(instrumentType);
        }
        // sort requirements by importane
        Requirements.Sort((left, right) => EnumValues.GigRequirementImportanceValues[right.Importance].CompareTo(EnumValues.GigRequirementImportanceValues[left.Importance]));
        // create money reward, reputation reward, and minimum orchestra size for the gig offer according to current reputation of the player
        // money: min 30, max 200, -> 170 x current reputation in percent
        MoneyReward = 30 + 170 * currentReputation / GameDatabase.Instance.ReputationMax;
        // randomize a little
        int randomMoneyChange = 10;
        MoneyReward += Random.Range(-randomMoneyChange, randomMoneyChange + 1);
        // reputation: min 8, max 20, -> 12 x current reputation in percent
        ReputationReward = 8 + 12 * currentReputation / GameDatabase.Instance.ReputationMax;
        // randomize a little
        int randomReputationChange = 2;
        ReputationReward += Random.Range(-randomReputationChange, randomReputationChange + 1);
    }

    private Enums.GigRequirementImportance GetRandomImportance()
    {
        float randomValue = Mathf.Round(Random.Range(0f, 1f) * 10) / 10; // -> should be only values with one digit after the comma
        Enums.GigRequirementImportance importance = Enums.GigRequirementImportance.NICE_TO_HAVE;
        foreach (KeyValuePair<Enums.GigRequirementImportance, float> gigRequirementImportanceValue in EnumValues.GigRequirementImportanceValues)
        {
            if (randomValue >= gigRequirementImportanceValue.Value)
            {
                importance = gigRequirementImportanceValue.Key;
            }
        }
        return importance;
    }
}
