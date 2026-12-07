using UnityEngine;

/// <summary>The barrier to the next district: closed until the district's password is complete.</summary>
public class GateView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer body;
    [SerializeField] private Sprite closed;
    [SerializeField] private Sprite open;
    [SerializeField] private Collider2D blocker;

    void Update()
    {
        var s = Session.Current?.State;
        if (s == null) return;
        bool isOpen = s.GateOpen;
        body.sprite = isOpen ? open : closed;
        if (blocker != null) blocker.enabled = !isOpen;
    }
}
