using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "GigOfferTier", menuName = "ScriptableObjects/GigOfferTier")]
public class GigOfferTier : ScriptableObject
{
    public string TierName;
    public int MinReputation;
    public int MaxReputation;
    public Color TierColor;
    public List<InstrumentProminenceText> InstrumentProminenceTexts;
    public List<SpeedText> SpeedTexts;
    public List<VolumeText> VolumeTexts;
    public string OrchestraSizeText;
}

[Serializable]
public struct InstrumentProminenceText
{
    public int MinProminence;
    public int MaxProminence;
    public string Text;
}

[Serializable]
public struct SpeedText
{
    public Enums.AudioClipSpeed Speed;
    public string Text;
}

[Serializable]
public struct VolumeText
{
    public int MinVolume;
    public int MaxVolume;
    public string Text;
}