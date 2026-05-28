using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    public GameObject[] fruits;
    public float spawnInterval = 1.5f;
    public float ySpawn = -2f;
    public float zPos = 0f; // Z where fruits actually appear
    public float forceMin = 7f;
    public float forceMax = 10f;

    private float screenLeft;
    private float screenRight;
    private Camera mainCam;

    private void Start()
    {
        mainCam = Camera.main;

        // Calculate X bounds at fruit Z position
        float distance = Mathf.Abs(mainCam.transform.position.z - zPos); // distance from camera to fruit Z
        Vector3 leftEdge = mainCam.ViewportToWorldPoint(new Vector3(0, 0, distance));
        Vector3 rightEdge = mainCam.ViewportToWorldPoint(new Vector3(1, 0, distance));

        screenLeft = leftEdge.x + 0.5f;   // margin
        screenRight = rightEdge.x - 0.5f;

        InvokeRepeating(nameof(SpawnFruit), 1f, spawnInterval);
    }

    void SpawnFruit()
    {
        if (fruits == null || fruits.Length == 0) return;

        int index = Random.Range(0, fruits.Length);
        if (fruits[index] == null) return;

        Vector3 spawnPos = new Vector3(Random.Range(screenLeft, screenRight), ySpawn, zPos);

        GameObject fruit = Instantiate(fruits[index], spawnPos, Quaternion.identity);

        Rigidbody rb = fruit.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(Vector3.up * Random.Range(forceMin, forceMax), ForceMode.Impulse);
        }
    }
}
