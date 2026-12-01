using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;


public class EvaluationUI : MonoBehaviour
{
    [SerializeField]
    private VisualTreeAsset performanceRequirementEvaluationAsset;
    [SerializeField]
    private VisualTreeAsset currenciesAsset;
    [SerializeField]
    private VisualTreeAsset performanceRequirementAsset;
    private Label lbl_performance;
    private VisualElement vel_requirement_performance;
    private Label lbl_gained_money;
    private Label lbl_gained_reputation;
    private Button btn_next_gig;
    private Button btn_finish;


    private void Start()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        // performance
        lbl_performance = root.Q<Label>("lbl_performance");
        // list requirement performance
        vel_requirement_performance = root.Q<VisualElement>("vel_requirement_performance");
        // gained money
        lbl_gained_money = root.Q<Label>("lbl_gained_money");
        // gained reputation
        lbl_gained_reputation = root.Q<Label>("lbl_gained_reputation");
        // next gig -> hide if run lost
        btn_next_gig = root.Q<Button>("btn_next_gig");
        btn_next_gig.RegisterCallback<ClickEvent>(NextGig);
        // finish -> only show when run lost
        btn_finish = root.Q<Button>("btn_finish");
        btn_finish.RegisterCallback<ClickEvent>(Finish);

        RunManager.Instance.StateChanged += (state) =>
        {
            // show evaluation if run state is EVALUATION
            if (state == Enums.RunState.EVALUATION)
            {
                ShowEvaluation();
            }
        };
    }

    private void ShowEvaluation()
    {
        btn_next_gig.style.display = DisplayStyle.Flex;
        // get performance
        Performance performance = RunManager.Instance.GigPerformance;
        // show requirement scores
        vel_requirement_performance.Clear();
        foreach (GigRequirementResult requirementResult in performance.RequirementScores)
        {
            PerformanceRequirementEvaluation evaluation = new PerformanceRequirementEvaluation(performanceRequirementEvaluationAsset);
            vel_requirement_performance.Add(evaluation);
            evaluation.ShowEvaluation(requirementResult, performance.PerformedGigOffer.Tier);
        }
        // show performance
        lbl_performance.text = $"{performance.OverallPerformance.PercentageValue}/100%";
        lbl_gained_money.text = $"{performance.MoneyReward}/{performance.PerformedGigOffer.MoneyReward}€";
        lbl_gained_reputation.text = $"{performance.RepuationReward}/{performance.PerformedGigOffer.ReputationReward}";
        // hide next gig button if run is finished
        if (RunManager.Instance.RunFinished)
        {
            btn_next_gig.style.display = DisplayStyle.None;
        }
    }

    private void NextGig(ClickEvent evt)
    {
        // continue to next gig
        RunManager.Instance.CurrentRunState = Enums.RunState.GIG_OFFERS;
    }

    private void Finish(ClickEvent evt)
    {
        // back to main menu
        RunManager.Instance.CurrentRunState = Enums.RunState.END;
    }
}
