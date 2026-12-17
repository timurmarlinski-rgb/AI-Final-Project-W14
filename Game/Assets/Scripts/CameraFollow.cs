using UnityEngine;

// Smooth follow inside the level bounds, with a small shake on strikes.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public float minX, maxX, minY, maxY;
    Vector3 basePos, velocity;
    float shake;

    public void Shake(float amount) => shake = Mathf.Max(shake, amount);

    public void SnapToTarget()
    {
        if (target == null) return;
        basePos = Clamp(target.position + Vector3.up * Tuning.CameraOffsetY);
        velocity = Vector3.zero;
        transform.position = basePos;
    }

    void LateUpdate()
    {
        if (target == null) return;
        Vector3 goal = Clamp(target.position + Vector3.up * Tuning.CameraOffsetY);
        basePos = Vector3.SmoothDamp(basePos, goal, ref velocity, Tuning.CameraSmoothTime);
        shake = Mathf.Max(0f, shake - Tuning.ShakeDecay * shake * Time.deltaTime);
        if (shake < 0.01f) shake = 0f;
        transform.position = basePos + (Vector3)(Random.insideUnitCircle * shake);
    }

    Vector3 Clamp(Vector3 p)
    {
        var cam = GetComponent<Camera>();
        float halfH = cam.orthographicSize, halfW = halfH * cam.aspect;
        float x = maxX - minX > 2 * halfW ? Mathf.Clamp(p.x, minX + halfW, maxX - halfW) : (minX + maxX) / 2f;
        float y = maxY - minY > 2 * halfH ? Mathf.Clamp(p.y, minY + halfH, maxY - halfH) : (minY + maxY) / 2f;
        return new Vector3(x, y, -10f);
    }
}
