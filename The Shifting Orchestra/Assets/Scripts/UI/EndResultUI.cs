using UnityEngine;
using UnityEngine.UIElements;

public class EndResultUI : MonoBehaviour
{
    private Label lbl_run_ended;
    private Button btn_end_run;

    private void Start()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        // text run ended
        lbl_run_ended = root.Q<Label>("lbl_run_ended");
        // finish button
        btn_end_run = root.Q<Button>("btn_end_run");
        btn_end_run.RegisterCallback<ClickEvent>(EndRun);

        RunManager.Instance.StateChanged += (state) =>
        {
            // show end result if run state is END
            if (state == Enums.RunState.END)
            {
                ShowEndResult();
            }
        };
    }

    private void ShowEndResult()
    {
        if (RunManager.Instance.RunWon)
        {
            lbl_run_ended.text = "You successfully performed all 7 gigs!";
        }
        else
        {
            lbl_run_ended.text = "You lost.";
        }
        
    }

    private void EndRun(ClickEvent evt)
    {
        RunManager.Instance.EndRun();
    }
}
