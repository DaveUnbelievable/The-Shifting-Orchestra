using System.Collections.Generic;
using UnityEngine;

public class ConductorVisual : MonoBehaviour
{
    public List<MusicianVisualPart> Parts;

    void Start()
    {
        OrchestraManager.Instance.TempoChanged += SetAnimationSpeed;
        // show each part in correct color
        foreach (MusicianVisualPart part in Parts)
        {
            // only active parts
            if (part.Renderer.gameObject.activeSelf)
            {
                switch (part.Part)
                {
                    case Enums.MusicianPart.SKIN:
                        part.Renderer.color = GameDatabase.Instance.ConductorSkinColor;
                        break;
                    case Enums.MusicianPart.HAIR:
                        part.Renderer.color = GameDatabase.Instance.ConductorHairColor;
                        break;
                    case Enums.MusicianPart.CLOTHING:
                        part.Renderer.color = GameDatabase.Instance.ConductorClothingColor;
                        break;
                    case Enums.MusicianPart.CLOTHING_SECONDARY:
                        part.Renderer.color = GameDatabase.Instance.ConductorClothingColorSecondary;
                        break;
                    case Enums.MusicianPart.SHOE:
                        part.Renderer.color = GameDatabase.Instance.ConductorShoeColor;
                        break;
                }
            }
        }
    }

    void OnDestroy()
    {
        OrchestraManager.Instance.TempoChanged -= SetAnimationSpeed;
    }

    public void SetAnimationSpeed()
    {
        float speedAnimationValue = 1;
        if (OrchestraManager.Instance.Tempo == Enums.AudioClipSpeed.SLOW)
        {
            speedAnimationValue = 0.5f;
        }
        else if (OrchestraManager.Instance.Tempo == Enums.AudioClipSpeed.FAST)
        {
            speedAnimationValue = 1.5f;
        }
        Animator animator = GetComponent<Animator>();
        animator.SetFloat("animation_speed", speedAnimationValue);
    }
}
