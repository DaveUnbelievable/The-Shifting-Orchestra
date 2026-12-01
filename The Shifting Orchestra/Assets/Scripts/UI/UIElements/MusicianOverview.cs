using UnityEngine;
using UnityEngine.UIElements;

public class MusicianOverview : VisualElement
{
    private Label lbl_name;
    private Label lbl_instrument;
    private Button btn_fire;
    private Musician musician;

    public MusicianOverview(VisualTreeAsset template)
    {
        template.CloneTree(this);
        // name
        lbl_name = this.Q<Label>("lbl_name");
        // instrument
        lbl_instrument = this.Q<Label>("lbl_instrument");
        // fire button
        btn_fire = this.Q<Button>("btn_fire");
        btn_fire.RegisterCallback<ClickEvent>(FireMusician);
    }

    public void SetMusician(Musician musician)
    {
        // save musician
        this.musician = musician;
        // set name
        lbl_name.text = musician.Name;
        // set instrument
        lbl_instrument.text = EnumDisplayNames.InstrumentTypeDisplayNames[musician.InstrumentType];
    }

    public void FireMusician(ClickEvent evt)
    {
        RunManager.Instance.FireMusician(musician);
    }
}
