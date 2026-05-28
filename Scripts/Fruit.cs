using UnityEngine;

public class Fruit : MonoBehaviour
{
    [Tooltip("Prefab that contains two halves (children with Rigidbodies)")]
    public GameObject slicedPrefab;
    public float explosionForce = 10f;
    public float explosionRadius = 1.2f;
    public float slicedLifetime = 3f;
    public string fruitName; 
    bool sliced = false;

    // Called by blade when collision is detected
    public void Slice()
    {
        if (sliced) return; // prevent double-slicing
        sliced = true;

        if (slicedPrefab == null)
        {
            Debug.LogError("Fruit.Slice(): slicedPrefab NOT assigned on " + gameObject.name);
            Destroy(gameObject);
            return;
        }

        // instantiate sliced prefab at this position
        GameObject s = Instantiate(slicedPrefab, transform.position, transform.rotation);

        // get all child rigidbodies and apply outward force + torque
        Rigidbody[] rbs = s.GetComponentsInChildren<Rigidbody>();
        if (rbs.Length == 0)
        {
            Debug.LogWarning("Sliced prefab has no Rigidbodies: " + slicedPrefab.name);
        }

        foreach (Rigidbody rb in rbs)
        {
            // compute outward direction relative to fruit center
            Vector3 dir = (rb.transform.position - transform.position).normalized;
            dir += Vector3.up * 0.5f; // slight upward bias
            rb.AddForce(dir * explosionForce, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * (explosionForce * 2f));
        }
        GameManager.Instance?.AddScore(1); // +1 per fruit

        // destroy the whole fruit and the sliced pieces after a timeout
        Destroy(gameObject);
        Destroy(s, slicedLifetime);
    }

    // defensive: if trigger collision is on the fruit itself, forward to Slice()
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("PlayerBlade"))
        {
            Slice();
        }
    }

    void Update()
    {
        if (transform.position.y < -6f)  // bottom of screen
        {
            GameManager.Instance.MissFruit();
            Destroy(gameObject);
        }
    }

}
