using UnityEngine;

/// <summary>Follows the local player, stays inside the district, and shakes on impacts.</summary>
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Camera cam;
    [SerializeField] private float smoothing = 12f;

    Transform target;
    Rect bounds = new Rect(0, 0, 32, 32);
    float shake;
    float shakeStrength;

    public Camera Camera => cam;

    public void SetTarget(Transform t)
    {
        target = t;
        SnapToTarget();
    }

    public void SetBounds(Rect r) => bounds = r;

    public void Shake(float strength, float seconds)
    {
        if (PlayerPrefs.GetInt(PrefsKeys.ScreenShake, 1) == 0) return;
        shakeStrength = Mathf.Max(shakeStrength, strength);
        shake = Mathf.Max(shake, seconds);
    }

    public void SnapToTarget()
    {
        if (target == null) return;
        transform.position = Clamp(target.position);
    }

    void LateUpdate()
    {
        if (target == null) return;
        var goal = Clamp(target.position);
        var pos = Vector3.Lerp(transform.position, goal, 1f - Mathf.Exp(-smoothing * Time.deltaTime));
        pos.z = -10;
        if (shake > 0)
        {
            shake -= Time.deltaTime;
            pos += (Vector3)(Random.insideUnitCircle * shakeStrength);
            if (shake <= 0) shakeStrength = 0;
        }
        transform.position = pos;
    }

    Vector3 Clamp(Vector3 p)
    {
        float h = cam.orthographicSize, w = h * cam.aspect;
        float x = bounds.width > 2 * w ? Mathf.Clamp(p.x, bounds.xMin + w, bounds.xMax - w) : bounds.center.x;
        float y = bounds.height > 2 * h ? Mathf.Clamp(p.y, bounds.yMin + h, bounds.yMax - h) : bounds.center.y;
        return new Vector3(x, y, -10);
    }
}
