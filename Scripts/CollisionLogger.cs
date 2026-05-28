using UnityEngine;

public class CollisionLogger : MonoBehaviour
{
    public string id = "OBJ";

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"{id} OnTriggerEnter with {other.gameObject.name} (tag={other.tag})");
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log($"{id} OnTriggerExit with {other.gameObject.name} (tag={other.tag})");
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"{id} OnCollisionEnter with {collision.gameObject.name} (tag={collision.gameObject.tag})");
    }
}
