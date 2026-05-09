using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] GameObject destroyerVFX;
    [SerializeField] float hits = 3f;

    [SerializeField] int scoreValue = 10;

    Scorebox scorebox;
    void Start()
    {
        scorebox = FindAnyObjectByType<Scorebox>();
    }
    private void OnParticleCollision(GameObject other)
    {
        hits = hits - 1;
        if (hits <= 0)
        {
            Debug.Log("haha " + other.gameObject.name);// This will be laser left and laser right based on whatever has hit
            Instantiate(destroyerVFX, transform.position, destroyerVFX.transform.rotation);
            scorebox.IncreaseScore(scoreValue);
            Destroy(gameObject);
        }
    }
}
