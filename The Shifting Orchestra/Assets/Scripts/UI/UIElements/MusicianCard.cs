using UnityEngine;
using UnityEngine.UIElements;

public class MusicianCard : VisualElement
{
    private Label lbl_name;
    private Label lbl_instrument;
    private Button btn_hire;
    private Musician musician;
    private PreparationUI parentUI;
    private bool isListeningForMoneyChanges;

    public MusicianCard(VisualTreeAsset template, PreparationUI parentUI)
    {
        this.parentUI = parentUI;

        template.CloneTree(this);

        // name
        lbl_name = this.Q<Label>("lbl_name");
        // instrument
        lbl_instrument = this.Q<Label>("lbl_instrument");
        // hire button
        btn_hire = this.Q<Button>("btn_hire");
        btn_hire.text = $"HIRE {GameDatabase.Instance.HireMusicianBaseCost}€";
        btn_hire.RegisterCallback<ClickEvent>(HireMusician);

        RegisterCallback<AttachToPanelEvent>(OnAttachToPanel);
        RegisterCallback<DetachFromPanelEvent>(OnDetachFromPanel);
        ToggleHireButton();
    }

    private void OnAttachToPanel(AttachToPanelEvent evt)
    {
        if (isListeningForMoneyChanges)
        {
            return;
        }
        RunManager.Instance.MoneyChanged += ToggleHireButton;
        isListeningForMoneyChanges = true;
    }

    private void OnDetachFromPanel(DetachFromPanelEvent evt)
    {
        if (!isListeningForMoneyChanges)
        {
            return;
        }
        RunManager.Instance.MoneyChanged -= ToggleHireButton;
        isListeningForMoneyChanges = false;
    }

    public void ShowMusician(Musician musician)
    {
        this.musician = musician;
        // set name
        lbl_name.text = musician.Name;
        // set instrument
        lbl_instrument.text = EnumDisplayNames.InstrumentTypeDisplayNames[musician.InstrumentType];
    }

    private void HireMusician(ClickEvent evt)
    {
        if (RunManager.Instance.HireMusician(musician))
        {
            parentUI.ShowMusiciansForHire();
        }
    }

    private void ToggleHireButton()
    {
        btn_hire.SetEnabled(true);
        // check if player has enough money to hire, if not disable button
        if (!RunManager.Instance.PlayerHasEnoughMoney(GameDatabase.Instance.HireMusicianBaseCost))
        {
            btn_hire.SetEnabled(false);
        }
    }
}
