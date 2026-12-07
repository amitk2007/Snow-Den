using UnityEngine;
using UnityEngine.UI;

/// <summary>The button widget: a 9-slice background, a label and an optional icon.</summary>
public class UiButton : MonoBehaviour
{
    [SerializeField] private Button button;
    [SerializeField] private Text label;
    [SerializeField] private Image icon;

    public Button Button => button;
    public Text Label => label;
    public Image Icon => icon;

    public bool Interactable
    {
        get => button.interactable;
        set => button.interactable = value;
    }
}
