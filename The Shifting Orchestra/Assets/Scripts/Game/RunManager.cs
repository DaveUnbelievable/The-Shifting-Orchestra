using System;
using System.Collections.Generic;
using UnityEngine;

public class RunManager : MonoBehaviour
{
    #region Singleton
    public static RunManager Instance { get; private set; }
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

    private GigManager _gigManager;
    private PerformanceManager _performanceManager;

    private Enums.RunState _currentRunState;
    public Enums.RunState CurrentRunState {
        get { return _currentRunState; }
        set {
            FinishRunState(_currentRunState);
            _currentRunState = value;
            BeginRunState(_currentRunState);
            // call event that the state has changed
            StateChanged?.Invoke(_currentRunState);
        }
    }
    
    public RunData CurrentRunData;
    public GameObject MainCamera;

    [HideInInspector]
    public List<GigOffer> GigOffers {get; private set;}
    [HideInInspector]
    public GigOffer ChosenGigOffer {get; private set;}
    [HideInInspector]
    public Performance GigPerformance {get; private set;}
    [HideInInspector]
    public List<Musician> MusiciansForHire {get; private set;}
    [HideInInspector]
    public bool RunFinished;
    [HideInInspector]
    public bool RunWon;
    private int _currentGigIndex;

    public List<OrchestraUpgrade> Upgrades = new List<OrchestraUpgrade>();
    public List<GigOfferTier> GigOfferTiers = new List<GigOfferTier>();


    public Action<Enums.RunState> StateChanged;
    public Action RunStarted;
    public Action RunEnded;
    public Action MoneyChanged;

    public void StartRun() {
        // initialize
        _gigManager = new GigManager();
        _performanceManager = new PerformanceManager();
        // set base values
        _currentGigIndex = 0;
        RunFinished = false;
        OrchestraLayout.Instance.PositionsSeats = 5;
        CurrentRunData.CurrentMoney = GameDatabase.Instance.MoneyBase;
        CurrentRunData.CurrentReputation = GameDatabase.Instance.ReputationBase;
        // reset upgrades
        foreach (OrchestraUpgrade upgrade in Upgrades)
        {
            upgrade.Reset();
        }
        // generate starting orchestra
        OrchestraLayout.Instance.GenerateLayout();
        OrchestraManager.Instance.CreateStartingOrchestra();
        // run started
        RunStarted?.Invoke();
        // set initial run state
        CurrentRunState = Enums.RunState.GIG_OFFERS;
    }

    /// <summary>
    /// begins the given run state
    /// </summary>
    /// <param name="newRunState">run state to begin</param>
    /// <summary>
    private void BeginRunState(Enums.RunState newRunState) {
        // actions to perform when beginning a run state
        switch (newRunState) {
            case Enums.RunState.GIG_OFFERS:

                GetNewGigOffers();

                break;
            case Enums.RunState.PREPARATION:

                // generate random musician per instrument
                GenerateMusiciansForHire();
                // set camera position
                MainCamera.transform.position = new Vector3(5.5f, 2f, -10);

                break;
            case Enums.RunState.GIG:

                _gigManager.StartGig(ChosenGigOffer);

                break;
            case Enums.RunState.EVALUATION:

                // set camera position
                MainCamera.transform.position = new Vector3(5.5f, 2f, -10);

                // evaluate performance
                GigPerformance = _performanceManager.EvaluatePerformance(OrchestraManager.Instance, ChosenGigOffer);

                // add rewards to players money and reputation
                AddMoney(GigPerformance.MoneyReward);
                AddReputation(GigPerformance.RepuationReward);

                // check if player lost
                if (CurrentRunData.CurrentReputation <= 0)
                {
                    FinishRun(false);
                }
                // check if the run is finished (if the player has played all gigs)
                if (_currentGigIndex >= GameDatabase.Instance.GigsPerRun)
                {
                    FinishRun(true);
                }

                break;
            case Enums.RunState.END:

                break;
        }
    }

    /// <summary>
    /// finishes the given run state
    /// </summary>
    /// <param name="finishedRunState">run state to finish</param>
    /// <summary>
    private void FinishRunState(Enums.RunState finishedRunState) {
        // actions to perform when finishing a run state
        switch (finishedRunState) {
            case Enums.RunState.GIG_OFFERS:

                break;
            case Enums.RunState.PREPARATION:
            
                // reset camera position
                MainCamera.transform.position = new Vector3(0, 0, -10);

                break;
            case Enums.RunState.GIG:

                _currentGigIndex++;

                break;
            case Enums.RunState.EVALUATION:

                MusicManager.Instance.StopMusic();

                // reset camera position
                MainCamera.transform.position = new Vector3(0, 0, -10);

                break;
            case Enums.RunState.END:

                break;
        }
    }

    private void FinishRun(bool won)
    {
        RunFinished = true;
        RunWon = won;
    }

    public void ChooseGigOffer(GigOffer gigOffer)
    {
        // save chosen gig offer
        ChosenGigOffer = gigOffer;
        // move to preparation
        CurrentRunState = Enums.RunState.PREPARATION;
    }

    public bool GetNewGigOffers(bool reroll = false)
    {
        if (reroll)
        {
            if (PlayerHasEnoughMoney(GameDatabase.Instance.GigOfferRerollBaseCost))
            {
                AddMoney(-GameDatabase.Instance.GigOfferRerollBaseCost);
            } else
            {
                return false;
            }
        }
        GigOffers = _gigManager.GetGigOffers();
        return true;
    }

    public void GenerateMusiciansForHire(Enums.InstrumentType? onlyThisInstrumentType = null)
    {
        // only generate a musician for this instrument type
        if (onlyThisInstrumentType != null)
        {
            MusiciansForHire.Add(MusicianGenerator.Instance.GenerateRandomMusician((Enums.InstrumentType)onlyThisInstrumentType));
        }
        else // generate for each instrument type
        {
            MusiciansForHire = new List<Musician>();
            foreach (Enums.InstrumentType instrumentType in Enum.GetValues(typeof(Enums.InstrumentType)))
            {
                MusiciansForHire.Add(MusicianGenerator.Instance.GenerateRandomMusician(instrumentType));
            }
        }
    }

    public bool PlayerHasEnoughMoney(int minValue)
    {
        return CurrentRunData.CurrentMoney >= minValue;
    }

    private void AddMoney(int addValue)
    {
        CurrentRunData.CurrentMoney = Math.Clamp(CurrentRunData.CurrentMoney + addValue, 0, int.MaxValue);
        MoneyChanged?.Invoke();
    }

    private void AddReputation(int addValue)
    {
        CurrentRunData.CurrentReputation = Math.Clamp(CurrentRunData.CurrentReputation + addValue, 0, GameDatabase.Instance.ReputationMax);
    }

    public bool HireMusician(Musician musician)
    {
        // check if player has enough money
        if (PlayerHasEnoughMoney(GameDatabase.Instance.HireMusicianBaseCost))
        {
            // check if there is an instrument group of this type
            if (OrchestraManager.Instance.InstrumentGroups.ContainsKey(musician.InstrumentType)) {
                // check if instrument group is full
                if (OrchestraManager.Instance.InstrumentGroups[musician.InstrumentType].Musicians.Count >= OrchestraLayout.Instance.PositionsSeats)
                {
                    // group is full
                    return false;
                }
            } else
            {
                // create instrument group if it hasnt been created yet
                InstrumentGroup instrumentGroup = OrchestraManager.Instance.CreateInstrumentGroup(musician.InstrumentType, Enums.MusicalRole.MELODY, GameDatabase.Instance.VolumeBase);
                OrchestraManager.Instance.InstrumentGroups.Add(musician.InstrumentType, instrumentGroup);
            }
            // deduct money
            AddMoney(-GameDatabase.Instance.HireMusicianBaseCost);
            // add to orchestra
            OrchestraManager.Instance.HireMusician(musician);
            // remove from hire list
            MusiciansForHire.Remove(musician);
            // add new musician with the same instrument type
            GenerateMusiciansForHire(musician.InstrumentType);
            // successfully hired
            return true;
        }
        return false;
    }

    public void FireMusician(Musician musician)
    {
        // remove from orchestra
        OrchestraManager.Instance.FireMusician(musician);
    }

    public void BuyUpgrade(OrchestraUpgrade upgrade)
    {
        if (upgrade.AmountUpgradesLeft > 0)
        {
            // check if player has enough money
            if(PlayerHasEnoughMoney(upgrade.DynamicUpgradeCost))
            {
                // deduct cost from players money
                AddMoney(-upgrade.DynamicUpgradeCost);
                // increase multiplier
                upgrade.upgradeMultiplier += 0.1f;
                // add upgrade
                switch (upgrade.Upgrade)
                {
                    case Enums.OrchestraUpgrade.SIZE:
                        // add seats to orchestra layout
                        OrchestraLayout.Instance.PositionsSeats += (int)upgrade.UpgradeValue;
                        // show orchestra with regenerated layout
                        OrchestraLayout.Instance.ShowOrchestra(true);
                        break;
                    default:
                        break;
                }
                // one less upgrade
                upgrade.AmountUpgradesLeft--;
            }
        }
    }

    public void EndRun()
    {
        // set standard
        int moneyHighscore = 0;
        int reputationHighscore = 0;
        // search for highscore
        if (PlayerPrefs.HasKey(GameDatabase.Instance.prefsMoneyHighscore) && PlayerPrefs.HasKey(GameDatabase.Instance.prefsReputationHighscore))
        {
            moneyHighscore = PlayerPrefs.GetInt(GameDatabase.Instance.prefsMoneyHighscore);
            reputationHighscore = PlayerPrefs.GetInt(GameDatabase.Instance.prefsReputationHighscore);
        }
        // compare
        if (CurrentRunData.CurrentMoney + CurrentRunData.CurrentReputation > moneyHighscore + reputationHighscore)
        {
            // save new highscore
            PlayerPrefs.SetInt(GameDatabase.Instance.prefsMoneyHighscore, CurrentRunData.CurrentMoney);
            PlayerPrefs.SetInt(GameDatabase.Instance.prefsReputationHighscore, CurrentRunData.CurrentReputation);
        }
        // really end the run and go back to the main menu
        RunEnded?.Invoke();
    }

}
