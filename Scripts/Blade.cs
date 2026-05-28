using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(SphereCollider))]
[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(TrailRenderer))]
public class Blade : MonoBehaviour
{
    public float fruitPlaneZ = 0f;     // <-- SET THIS to your fruit Z
    public float colliderRadius = 0.2f;

    Camera cam;
    SphereCollider sCol;
    TrailRenderer trail;

    void Awake()
    {
        cam = Camera.main;

        sCol = GetComponent<SphereCollider>();
        sCol.isTrigger = true;
        sCol.radius = colliderRadius;
        sCol.enabled = false;

        var rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;

        trail = GetComponent<TrailRenderer>();
        trail.enabled = false;
    }

    void Update()
    {
        bool pressed = false;
        Vector2 screenPos = Vector2.zero;

        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.isPressed)
        {
            pressed = true;
            screenPos = Touchscreen.current.primaryTouch.position.ReadValue();
        }
        else if (Mouse.current != null && Mouse.current.leftButton.isPressed)
        {
            pressed = true;
            screenPos = Mouse.current.position.ReadValue();
        }

        if (!pressed)
        {
            sCol.enabled = false;
            trail.enabled = false;
            return;
        }

        // Convert to world position exactly on the fruit plane.
        Vector3 worldPos = cam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, cam.nearClipPlane));

        // Force Z to the fruit plane Z so it never collides through depth incorrectly
        worldPos.z = fruitPlaneZ;

        transform.position = worldPos;

        if (!sCol.enabled) sCol.enabled = true;
        if (!trail.enabled) trail.enabled = true;
    }

    void OnTriggerEnter(Collider other)
    {
        Fruit f = other.GetComponent<Fruit>();
        if (f != null) {
            MusicManager.instance.PlayFruitSound(f.fruitName);
            f.Slice();
        }
    }

    void OnTriggerStay(Collider other)
    {
        Fruit f = other.GetComponent<Fruit>();
        if (f != null) f.Slice();
    }
}
