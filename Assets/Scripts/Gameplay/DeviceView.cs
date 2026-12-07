using Core;
using UnityEngine;

/// <summary>A device lying in the snow, or the outline of one still buried (drone or detector).</summary>
public class DeviceView : MonoBehaviour
{
    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private GameObject keyGlow;
    [SerializeField] private GameObject buriedMark;

    float bob;

    public void Show(DeviceState d, DeviceDef def, bool buried)
    {
        sprite.sprite = def.sprite;
        sprite.enabled = !buried;
        buriedMark.SetActive(buried);
        keyGlow.SetActive(d.IsKey && !buried);
        bob += Time.deltaTime * 3f;
        transform.position = new Vector3(d.X, d.Y + (buried ? 0.2f : Mathf.Sin(bob) * 0.04f), 0);
    }
}
