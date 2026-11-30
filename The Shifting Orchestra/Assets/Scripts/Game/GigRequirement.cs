using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class GigRequirement
{
    public Enums.GigRequirementType RequirementType;
    public KeyValuePair<Enums.InstrumentType, int>? PreferredInstrumentProminence { get; private set; }
    public Enums.AudioClipSpeed? PreferredTempo { get; private set; }
    public float? PreferredVolume { get; private set; }
    public int? MinOrchestraSize {get; private set;}
    public Enums.GigRequirementImportance Importance;

    public GigRequirement(Enums.GigRequirementType requirementType, Enums.GigRequirementImportance importance)
    {
        RequirementType = requirementType;
        Importance = importance;
        switch (requirementType) {
            case Enums.GigRequirementType.TEMPO:
                // Random between 70 and 130
                PreferredTempo = (Enums.AudioClipSpeed)Random.Range(0, Enum.GetValues(typeof(Enums.AudioClipSpeed)).Length);
                break;
            case Enums.GigRequirementType.VOLUME:
                // Random between 50 and 100
                PreferredVolume = Random.Range(GameDatabase.Instance.GigPreferredVolumeMin, GameDatabase.Instance.GigPreferredVolumeMax);
                break;
            case Enums.GigRequirementType.ORCHESTRA_SIZE:
                int currentReputation = RunManager.Instance.CurrentRunData.CurrentReputation;
                // min orchestra size is 1/3 of reputation
                MinOrchestraSize = Mathf.RoundToInt((float)currentReputation / 3f);
                // random difference between minus 1/5 reputationa nd plus 1/5 reputation
                MinOrchestraSize += Mathf.RoundToInt(Random.Range(-(float)currentReputation / 5f, (float)currentReputation / 5f));
                break;
        }
    }

    public GigRequirement(List<Enums.InstrumentType> unusedInstrumentTypes, Enums.GigRequirementImportance importance)
    {
        RequirementType = Enums.GigRequirementType.INSTRUMENTS;
        Importance = importance;
        // get random instrument type and musical role
        Enums.InstrumentType instrumentType = unusedInstrumentTypes[Random.Range(0, unusedInstrumentTypes.Count)];
        int preferredProminence = Random.Range(0, 101);
        // create a tuple of the instrument type and musical role as requirement
        PreferredInstrumentProminence = new KeyValuePair<Enums.InstrumentType, int>(instrumentType, preferredProminence);
    }

    public string GetRequirementText(GigOfferTier tier)
    {
        string requirementText = "not found";
        switch (RequirementType) {
            case Enums.GigRequirementType.INSTRUMENTS:
                string instrumentText = tier.InstrumentProminenceTexts.First(x => x.MinProminence <= PreferredInstrumentProminence?.Value && PreferredInstrumentProminence?.Value <= x.MaxProminence).Text;
                string replaceThis = GameDatabase.Instance.ProminenceTextsInstrumentReplacePhrase;
                string withThat = EnumDisplayNames.InstrumentTypeDisplayNames[(Enums.InstrumentType)PreferredInstrumentProminence?.Key];
                requirementText = instrumentText.Replace(replaceThis, withThat);
                break;
            case Enums.GigRequirementType.TEMPO:
                requirementText = tier.SpeedTexts.First(x => x.Speed == PreferredTempo).Text;
                break;
            case Enums.GigRequirementType.VOLUME:
                requirementText = tier.VolumeTexts.First(x => x.MinVolume <= PreferredVolume && PreferredVolume <= x.MaxVolume).Text;
                break;
            case Enums.GigRequirementType.ORCHESTRA_SIZE:
                requirementText = tier.OrchestraSizeText.Replace(GameDatabase.Instance.RequirementReplacePhrase, MinOrchestraSize.ToString());
                break;
        }
        requirementText += $"({Importance})";
        return requirementText;
    }
}