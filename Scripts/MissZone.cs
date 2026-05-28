using UnityEngine;
using UnityEngine.SceneManagement; 
public class MissZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Fruit"))
        {
            Destroy(other.gameObject);
            GameManager.Instance.MissFruit();
        }
    }

}
