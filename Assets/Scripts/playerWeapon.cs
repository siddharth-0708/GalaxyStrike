using UnityEngine;
using UnityEngine.InputSystem;

public class playerWeapon : MonoBehaviour
{
    bool isFiring = false;
    [SerializeField] GameObject[] lasers;
    [SerializeField] RectTransform crossHair;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        ProcessFiring();
        ProcessCrossHair();
    }
    public void OnFire(InputValue value)
    {
        isFiring = value.isPressed;
    }
    void ProcessFiring()
    {
        foreach (GameObject laser in lasers)
        {
            var emission = laser.GetComponent<ParticleSystem>().emission;
            emission.enabled = isFiring;   
        }
    }
    void ProcessCrossHair()
    {
        crossHair.position = Input.mousePosition;
    }
}
