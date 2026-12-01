using UnityEngine.UIElements;

public class PerformanceRequirementEvaluation : VisualElement
{
    private Label lbl_requirement;
    private Label lbl_deduction;
    private Image img_checkmark;

    private Image img_requirement_icon_orchestra_size;
    private Image img_requirement_icon_instrument_prominence;
    private Image img_requirement_icon_volume;
    private Image img_requirement_icon_tempo;
    private Image img_exclamation_mark_1;
    private Image img_exclamation_mark_2;
    private Image img_exclamation_mark_3;

    public PerformanceRequirementEvaluation(VisualTreeAsset template)
    {
        template.CloneTree(this);

        // requirement
        lbl_requirement = this.Q<Label>("lbl_requirement");
        // deduction
        lbl_deduction = this.Q<Label>("lbl_deduction");
        // image checkmark
        img_checkmark = this.Q<Image>("img_checkmark");
        // icons
        img_requirement_icon_orchestra_size = this.Q<Image>("img_requirement_icon_orchestra_size");
        img_requirement_icon_instrument_prominence = this.Q<Image>("img_requirement_icon_instrument_prominence");
        img_requirement_icon_volume = this.Q<Image>("img_requirement_icon_volume");
        img_requirement_icon_tempo = this.Q<Image>("img_requirement_icon_tempo");
        // exclamation marks
        img_exclamation_mark_1 = this.Q<Image>("img_exclamation_mark_1");
        img_exclamation_mark_2 = this.Q<Image>("img_exclamation_mark_2");
        img_exclamation_mark_3 = this.Q<Image>("img_exclamation_mark_3");
    }

    public void ShowEvaluation(GigRequirementResult gigRequirementResult, GigOfferTier tier)
    {
        GigRequirement requirement = gigRequirementResult.Requirement;
        // show requirement text
        lbl_requirement.text = requirement.GetEvaluationText();
        // show icons
        img_requirement_icon_orchestra_size.style.display = requirement.RequirementType == Enums.GigRequirementType.ORCHESTRA_SIZE ? DisplayStyle.Flex : DisplayStyle.None;
        img_requirement_icon_instrument_prominence.style.display = requirement.RequirementType == Enums.GigRequirementType.INSTRUMENTS ? DisplayStyle.Flex : DisplayStyle.None;
        img_requirement_icon_volume.style.display = requirement.RequirementType == Enums.GigRequirementType.VOLUME ? DisplayStyle.Flex : DisplayStyle.None;
        img_requirement_icon_tempo.style.display = requirement.RequirementType == Enums.GigRequirementType.TEMPO ? DisplayStyle.Flex : DisplayStyle.None;
        // show exclamation marks
        int exclamationMarkCount = 0;
        switch (requirement.Importance) {
            case Enums.GigRequirementImportance.NORMAL:
                exclamationMarkCount = 1;
                break;
            case Enums.GigRequirementImportance.IMPORTANT:
                exclamationMarkCount = 2;
                break;
            case Enums.GigRequirementImportance.VERY_IMPORTANT:
                exclamationMarkCount = 3;
                break;
        }
        img_exclamation_mark_1.style.display = exclamationMarkCount >= 1 ? DisplayStyle.Flex : DisplayStyle.None;
        img_exclamation_mark_2.style.display = exclamationMarkCount >= 2 ? DisplayStyle.Flex : DisplayStyle.None;
        img_exclamation_mark_3.style.display = exclamationMarkCount >= 3 ? DisplayStyle.Flex : DisplayStyle.None;

        lbl_deduction.style.display = DisplayStyle.None;
        img_checkmark.style.display = DisplayStyle.None;
        if (gigRequirementResult.WeighedDeduction == 0)
        {
            img_checkmark.style.display = DisplayStyle.Flex;
        }
        else
        {
            lbl_deduction.style.display = DisplayStyle.Flex;
            lbl_deduction.text = $"-{gigRequirementResult.WeighedDeduction}%";
        }
    }
}
