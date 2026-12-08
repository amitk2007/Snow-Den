using System.Collections.Generic;
using Core;
using UnityEngine;

/// <summary>
/// Spawns and removes the views of everything that moves: players, devices, plow bots, snow drones and
/// signal boosters. Each is a
/// prefab; this only places them from the game state.
/// </summary>
public class WorldViews : MonoBehaviour
{
    [SerializeField] private PlayerView playerPrefab;
    [SerializeField] private DeviceView devicePrefab;
    [SerializeField] private Transform botPrefab;
    [SerializeField] private Transform boosterPrefab;
    [SerializeField] private Transform dronePrefab;
    [SerializeField] private CharacterSkin[] skins = new CharacterSkin[4];
    [SerializeField] private CameraFollow cameraFollow;
    [SerializeField] private UiRoot ui;

    readonly PlayerView[] players = new PlayerView[GameState.MaxPlayers];
    readonly Dictionary<int, DeviceView> devices = new Dictionary<int, DeviceView>();
    readonly List<Transform> bots = new List<Transform>();
    readonly List<Transform> boosters = new List<Transform>();
    readonly List<Transform> drones = new List<Transform>();
    readonly List<int> gone = new List<int>();

    public PlayerController LocalController { get; private set; }
    public PlayerView LocalView => players[Session.Current.LocalId];

    void Update()
    {
        var session = Session.Current;
        var s = session?.State;
        if (s?.Grid == null) return;

        for (int i = 0; i < GameState.MaxPlayers; i++)
        {
            bool active = s.Players[i].Active;
            if (active && players[i] == null)
            {
                bool local = i == session.LocalId;
                var v = Instantiate(playerPrefab, transform);
                v.name = "Player " + (i + 1);
                v.Setup(i, skins[i % skins.Length], local);
                players[i] = v;
                var controller = v.GetComponent<PlayerController>();
                controller.enabled = local;
                if (local)
                {
                    controller.Bind(cameraFollow.Camera, ui);
                    LocalController = controller;
                    cameraFollow.SetTarget(v.transform);
                }
            }
            else if (!active && players[i] != null)
            {
                Destroy(players[i].gameObject);
                players[i] = null;
            }
        }

        gone.Clear();
        foreach (var id in devices.Keys) gone.Add(id);
        foreach (var d in s.Devices)
        {
            bool visible = d.Status == DeviceStatus.Loose || (d.Status == DeviceStatus.Buried && DetectorNear(d));
            if (!visible) continue;
            gone.Remove(d.Id);
            if (!devices.TryGetValue(d.Id, out var view))
            {
                view = Instantiate(devicePrefab, transform);
                devices[d.Id] = view;
            }
            view.Show(d, session.Library.devices[d.Spec], d.Status == DeviceStatus.Buried);
        }
        foreach (var id in gone)
        {
            Destroy(devices[id].gameObject);
            devices.Remove(id);
        }

        Sync(bots, botPrefab, s.Bots.Count, i => new Vector3(s.Bots[i].X, s.Bots[i].Y));
        Sync(drones, dronePrefab, s.Drones.Count, i => new Vector3(s.Drones[i].X, s.Drones[i].Y));
        Sync(boosters, boosterPrefab, s.Boosters.Count, i => new Vector3(s.Boosters[i].X, s.Boosters[i].Y));
    }

    // The metal detector shows a buried device's outline when the holder stands right next to it.
    bool DetectorNear(DeviceState d)
    {
        var session = Session.Current;
        var me = session.State.Players[session.LocalId];
        if (session.Library.tools[me.Tool].behaviour != ToolBehaviour.Detector) return false;
        float dx = d.X - me.X, dy = d.Y - me.Y;
        return dx * dx + dy * dy <= 1.6f * 1.6f;
    }

    void Sync(List<Transform> list, Transform prefab, int count, System.Func<int, Vector3> pos)
    {
        while (list.Count < count) list.Add(Instantiate(prefab, transform));
        while (list.Count > count)
        {
            Destroy(list[list.Count - 1].gameObject);
            list.RemoveAt(list.Count - 1);
        }
        for (int i = 0; i < count; i++)
            list[i].position = Vector3.Lerp(list[i].position, pos(i), list[i].position == Vector3.zero ? 1f : 0.2f);
    }

    public PlayerView ViewOf(int player) => player >= 0 && player < players.Length ? players[player] : null;
}
