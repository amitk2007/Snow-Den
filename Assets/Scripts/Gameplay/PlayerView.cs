using Core;
using UnityEngine;

/// <summary>
/// Draws one player (local or remote): walk frames by facing, carried device, tool in hand with a swing, the plow
/// truck while driving, and status marks (buried, ringtone, scrambled).
/// </summary>
public class PlayerView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer bodySprite;
    [SerializeField] private SpriteRenderer toolSprite;
    [SerializeField] private SpriteRenderer carrySprite;
    [SerializeField] private SpriteRenderer sledSprite;
    [SerializeField] private SpriteRenderer truckSprite;
    [SerializeField] private GameObject buriedMark;
    [SerializeField] private GameObject ringMark;
    [SerializeField] private GameObject scrambleMark;
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private float frameSeconds = 0.14f;

    public int PlayerId { get; private set; }
    public bool IsLocal { get; private set; }
    [Tooltip("Where a passenger sits on the plow truck, from the truck's centre (x flips with the truck).")]
    [SerializeField] private Vector2 seatOffset = new Vector2(-0.3f, 0.3f);

    CharacterSkin skin;
    UnityEngine.Rendering.SortingGroup group;
    float animTime;
    float swing;

    public void Setup(int id, CharacterSkin characterSkin, bool local)
    {
        PlayerId = id;
        skin = characterSkin;
        IsLocal = local;
        body.bodyType = local ? RigidbodyType2D.Dynamic : RigidbodyType2D.Kinematic;
        var p = Session.Current.State.Players[id];
        transform.position = new Vector3(p.X, p.Y, 0);
        body.position = transform.position;
    }

    void Update()
    {
        var session = Session.Current;
        var s = session?.State;
        if (s == null) return;
        var p = s.Players[PlayerId];
        var pose = session.Poses[PlayerId];

        if (!IsLocal)
        {
            var goal = new Vector2(p.X, p.Y);
            var cur = body.position;
            body.MovePosition((goal - cur).sqrMagnitude > 9f ? goal : Vector2.Lerp(cur, goal, 1f - Mathf.Exp(-14f * Time.deltaTime)));
        }

        // Facing row: 0 down, 1 left, 2 right, 3 up.
        int row = 0;
        if (Mathf.Abs(pose.FacingX) > Mathf.Abs(pose.FacingY)) row = pose.FacingX < 0 ? 1 : 2;
        else if (pose.FacingY > 0) row = 3;
        bool carrying = p.Carry.Count > 0;
        if (carrying && !s.Has(ToolBehaviour.Sled)) row += 4;

        if (pose.Moving) animTime += Time.deltaTime;
        int col = pose.Moving ? (int)(animTime / frameSeconds) % 4 : 0;
        bodySprite.sprite = skin != null ? skin.Frame(row, col) : bodySprite.sprite;

        // Tool in hand, with a small swing while used.
        var tool = session.Library.tools[Mathf.Clamp(p.Tool, 0, session.Library.tools.Count - 1)];
        bool showTool = !p.Driving && tool.inHand != null && row < 4;
        toolSprite.enabled = showTool;
        if (showTool)
        {
            toolSprite.sprite = tool.inHand;
            swing = pose.Using ? swing + Time.deltaTime * 14f : 0f;
            float angle = pose.Using ? Mathf.Sin(swing) * 35f : 0f;
            var offset = new Vector2(pose.FacingX, pose.FacingY) * 0.45f + new Vector2(0, 0.35f);
            toolSprite.transform.localPosition = offset;
            // The tool art points its head up with the handle at the bottom: turn it so the head always points the
            // way the player faces and the handle comes back towards them.
            float turn = row == 1 ? 90f : row == 2 ? -90f : row == 0 ? 180f : 0f;
            toolSprite.flipX = false;
            toolSprite.transform.localRotation = Quaternion.Euler(0, 0, turn + (row == 1 ? -angle : angle));
            toolSprite.sortingOrder = row == 3 ? -1 : 1;
        }

        // Carried device over the head; extra devices ride the sled.
        if (carrying)
        {
            var d = s.Device(p.Carry[0]);
            carrySprite.enabled = d != null;
            if (d != null) carrySprite.sprite = session.Library.devices[d.Spec].sprite;
        }
        else carrySprite.enabled = false;
        sledSprite.enabled = s.Has(ToolBehaviour.Sled) && !p.Driving;

        truckSprite.enabled = p.Driving;
        bodySprite.enabled = !p.Driving;
        if (p.Driving) truckSprite.flipX = pose.FacingX < 0;

        // A passenger sits on the truck bed, drawn over the truck.
        bool riding = p.RidingWith >= 0 && s.Players[p.RidingWith].Active;
        float flip = riding && session.Poses[p.RidingWith].FacingX < 0 ? -1f : 1f;
        bodySprite.transform.localPosition = riding ? new Vector3(seatOffset.x * flip, seatOffset.y, 0) : Vector3.zero;
        if (group == null) group = GetComponent<UnityEngine.Rendering.SortingGroup>();
        if (group != null) group.sortingOrder = riding ? 1 : 0;

        buriedMark.SetActive(p.StuckLeft > 0);
        ringMark.SetActive(p.FrozenLeft > 0);
        scrambleMark.SetActive(p.ScrambleLeft > 0);
    }
}
