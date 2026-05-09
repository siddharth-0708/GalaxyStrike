using UnityEngine;

public class CollisionHandler : MonoBehaviour
{ 
    [SerializeField] GameObject destroyerVFX;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("game " + other.gameObject.name);
        Instantiate(destroyerVFX, transform.position, destroyerVFX.transform.rotation);
        // Destroy(gameObject);
    }
}
