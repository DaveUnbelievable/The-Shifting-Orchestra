using UnityEngine.UIElements;

public class GigOfferCard : VisualElement
{
    private VisualElement vel_gig_offer;
    private Label lbl_gig_offer;
    private Label lbl_requirements;
    private VisualElement vel_gig_requirements;
    private Label lbl_money_reward;
    private Label lbl_reputation_reward;
    private Button btn_accept;
    private GigOffer gigOffer;

    public GigOfferCard(VisualTreeAsset template)
    {
        template.CloneTree(this);

        // root element
        vel_gig_offer = this.Q<VisualElement>("vel_gig_offer");
        // gig offer
        lbl_gig_offer = this.Q<Label>("lbl_gig_offer");
        // requirements
        lbl_requirements = this.Q<Label>("lbl_requirements");
        vel_gig_requirements = this.Q<VisualElement>("vel_gig_requirements");
        // money
        lbl_money_reward = this.Q<Label>("lbl_money_reward");
        // reputation
        lbl_reputation_reward = this.Q<Label>("lbl_reputation_reward");
        // accept button
        btn_accept = this.Q<Button>("btn_accept");
        btn_accept.RegisterCallback<ClickEvent>(AcceptGig);
    }

    public void ShowGigOffer(GigOffer gigOffer, VisualTreeAsset performanceRequirementAsset)
    {
        this.gigOffer = gigOffer;
        // show title
        lbl_gig_offer.text = gigOffer.Tier.TierName;
        // background color
        vel_gig_offer.style.backgroundColor = gigOffer.Tier.TierColor;
        // show requirements
        vel_gig_requirements.Clear();
        foreach (GigRequirement requirement in gigOffer.Requirements)
        {
            PerformanceRequirement performanceRequirement = new PerformanceRequirement(performanceRequirementAsset);
            performanceRequirement.ShowRequirement(requirement, gigOffer.Tier);
            vel_gig_requirements.Add(performanceRequirement);
        }
        // show money
        lbl_money_reward.text = $"{gigOffer.MoneyReward} €";
        // show reputation
        lbl_reputation_reward.text = $"{gigOffer.ReputationReward}";
    }

    private void AcceptGig(ClickEvent evt)
    {
        RunManager.Instance.ChooseGigOffer(gigOffer);
    }
}
