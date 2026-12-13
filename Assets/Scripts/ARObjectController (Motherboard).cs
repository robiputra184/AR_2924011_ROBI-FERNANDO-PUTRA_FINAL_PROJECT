using UnityEngine;

public class ARObjectController : MonoBehaviour
{
    public AudioSource clickSound;
    Transform target;
    Vector3 baseScale;
    float size = 1f;

    public void SetTarget(Transform t)
    {
        target = t;
        baseScale = t.localScale;
        size = 1f;
    }

    public void RotateLeft() => Turn(15f);
    public void RotateRight() => Turn(-15f);
    public void ScaleUp() => Resize(1.1f);
    public void ScaleDown() => Resize(1f / 1.1f);

    bool Ready() => target != null && target.gameObject.activeInHierarchy;

    void Turn(float angle)
    {
        if (!Ready()) return;
        target.Rotate(0f, angle, 0f);
        if (clickSound) clickSound.Play();
    }

    void Resize(float factor)
    {
        if (!Ready()) return;
        size = Mathf.Clamp(size * factor, 0.5f, 2f);
        target.localScale = baseScale * size;
        if (clickSound) clickSound.Play();
    }
}
