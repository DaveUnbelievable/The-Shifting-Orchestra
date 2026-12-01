using System.Collections.Generic;

public static class EnumDisplayNames
{
    public static Dictionary<Enums.AudioClipKey, string> AudioClipKeyDisplayNames = new Dictionary<Enums.AudioClipKey, string> {
        {Enums.AudioClipKey.LOW, "low"},
        {Enums.AudioClipKey.NORMAL, "normal"},
        {Enums.AudioClipKey.HIGH, "high"},
    };

    public static Dictionary<Enums.AudioClipSpeed, string> AudioClipSpeedDisplayNames = new Dictionary<Enums.AudioClipSpeed, string> {
        {Enums.AudioClipSpeed.SLOW, "slow"},
        {Enums.AudioClipSpeed.NORMAL, "normal"},
        {Enums.AudioClipSpeed.FAST, "fast"},
    };

    public static Dictionary<Enums.InstrumentType, string> InstrumentTypeDisplayNames = new Dictionary<Enums.InstrumentType, string> {
        {Enums.InstrumentType.BRASS, "brass"},
        {Enums.InstrumentType.CHOIR, "choir"},
        {Enums.InstrumentType.MALLET_PERCUSSION, "mallet percussion"},
        {Enums.InstrumentType.PERCUSSION, "percussion"},
        {Enums.InstrumentType.PIANO, "piano"},
        {Enums.InstrumentType.STRINGS, "strings"},
        {Enums.InstrumentType.WOODWINDS, "woodwinds"},
    };

    public static Dictionary<Enums.MusicalRole, string> MusicalRoleDisplayNames = new Dictionary<Enums.MusicalRole, string> {
        {Enums.MusicalRole.ACCENTS_FILLS, "accents and fills"},
        {Enums.MusicalRole.BASS, "bass"},
        {Enums.MusicalRole.COUNTER_MELODY, "counter melody"},
        {Enums.MusicalRole.HARMONY, "harmony"},
        {Enums.MusicalRole.MELODY, "melody"},
        {Enums.MusicalRole.RHYTHM, "rhythm"},
    };

     public static Dictionary<int, string> InstrumentProminenceDisplayNames = new Dictionary<int, string> {
        {0, "low prominence"},
        {52, "medium prominence"},
        {50, "high prominence"},
        {75, "very high prominence"},
    };
}
