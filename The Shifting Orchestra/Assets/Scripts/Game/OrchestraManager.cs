using System;
using System.Collections.Generic;
using UnityEngine;

public class OrchestraManager : MonoBehaviour
{
    #region Singleton
    public static OrchestraManager Instance { get; private set; }
    void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    #endregion

    public Enums.AudioClipKey Key;
    private Enums.AudioClipSpeed _tempo;
    public Enums.AudioClipSpeed Tempo
    {
        get { return _tempo; }
        set
        {
            _tempo = value;
            TempoChanged?.Invoke();
        }
    }

    public Dictionary<Enums.InstrumentType, InstrumentGroup> InstrumentGroups;

    public Action TempoChanged;
    public Action<Enums.InstrumentType> InstrumentGroupChanged;

    public void CreateStartingOrchestra()
    {
        InstrumentGroups = new Dictionary<Enums.InstrumentType, InstrumentGroup>();
        foreach (StartingInstrumentGroup startingGroup in GameDatabase.Instance.StartingInstrumentGroups)
        {
            InstrumentGroup instrumentGroup = CreateInstrumentGroup(startingGroup.InstrumentType, startingGroup.MusicalRole, startingGroup.Volume);
            // add instrument group to list
            InstrumentGroups.Add(startingGroup.InstrumentType, instrumentGroup);
            // create musicians for the instrument group
            for (int i = 0; i < startingGroup.Amount; i++)
            {
                instrumentGroup.Musicians.Add(MusicianGenerator.Instance.GenerateRandomMusician(startingGroup.InstrumentType));
            }
        }
        // show orchestra in layout
        OrchestraLayout.Instance.ShowOrchestra();
    }

    public InstrumentGroup CreateInstrumentGroup(Enums.InstrumentType instrumentType, Enums.MusicalRole role, float volume)
    {
        // create gameobject for instrument group
        GameObject instrumentGroupObject = new GameObject
        {
            name = instrumentType.ToString()
        };
        instrumentGroupObject.transform.parent = transform;
        // create instrument group
        InstrumentGroup instrumentGroup = instrumentGroupObject.AddComponent<InstrumentGroup>();
        instrumentGroup.InstrumentType = instrumentType;
        instrumentGroup.MusicalRole = role;
        instrumentGroup.Volume = volume;
        // return group
        return instrumentGroup;
    }

    public bool ChangeMusicalRoleAssignment(InstrumentGroup instrumentGroup, Enums.MusicalRole role)
    {
        if (!OrchestraLayout.Instance.CanSeatInstrumentGroupInRole(instrumentGroup, role))
        {
            Debug.LogWarning($"Cannot assign {instrumentGroup.InstrumentType} to {role}: there are not enough seats for all instrument groups assigned to this role.");
            return false;
        }

        instrumentGroup.MusicalRole = role;
        OrchestraLayout.Instance.ShowOrchestra();
        return true;
    }

    public void SetVolume(InstrumentGroup instrumentGroup, float newVolume)
    {
        instrumentGroup.Volume = newVolume;
    }

    public void HireMusician(Musician musician)
    {
        // create instrument group if there is none for this instrument type
        if (!InstrumentGroups.ContainsKey(musician.InstrumentType))
        {
            InstrumentGroups.Add(musician.InstrumentType, CreateInstrumentGroup(musician.InstrumentType, Enums.MusicalRole.MELODY, GameDatabase.Instance.VolumeBase));
        }
        // add musician to instrument group
        InstrumentGroups[musician.InstrumentType].Musicians.Add(musician);
        // show orchestra in layout
        OrchestraLayout.Instance.ShowOrchestra();
        // event instrument group changed
        InstrumentGroupChanged?.Invoke(musician.InstrumentType);
    }

    public void FireMusician(Musician musician)
    {
        if (InstrumentGroups.ContainsKey(musician.InstrumentType))
        {
            if (InstrumentGroups[musician.InstrumentType].Musicians.Contains(musician))
            {
                // remove musician
                InstrumentGroups[musician.InstrumentType].Musicians.Remove(musician);
                // show orchestra in layout
                OrchestraLayout.Instance.ShowOrchestra();
                // check validity of instrument group (delete if no musicians are left)
                CheckInstrumentGroupValidity(InstrumentGroups[musician.InstrumentType]);
                // event instrument group changed
                InstrumentGroupChanged?.Invoke(musician.InstrumentType);
            }
        }
    }

    private void CheckInstrumentGroupValidity(InstrumentGroup instrumentGroup)
    {
        // delete instrument group if no musicians are left
        if (instrumentGroup.Musicians.Count == 0)
        {
            InstrumentGroups.Remove(instrumentGroup.InstrumentType);
            Destroy(instrumentGroup.gameObject);
        }
    }

    public InstrumentGroup GetInstrumentGroup(Enums.InstrumentType instrumentType)
    {
        foreach (KeyValuePair<Enums.InstrumentType, InstrumentGroup> instrumentGroup in InstrumentGroups)
        {
            if (instrumentGroup.Key == instrumentType)
            {
                return instrumentGroup.Value;
            }
        }
        return null;
    }
    
}