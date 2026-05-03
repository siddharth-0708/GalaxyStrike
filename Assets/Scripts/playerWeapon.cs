using UnityEngine;
using UnityEngine.InputSystem;

public class playerWeapon : MonoBehaviour
{
    bool isFiring = false;
    [SerializeField] GameObject[] lasers;
    [SerializeField] RectTransform crossHair;
    [SerializeField] GameObject targetPoint;
    [SerializeField] float targetDistance = 100f;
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
        MoveTargetPoint(); 
        AimLasers();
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
    void MoveTargetPoint()
    {
        Vector3 targetPointPosition = new Vector3(Input.mousePosition.x, Input.mousePosition.y, targetDistance);
        targetPoint.transform.position = Camera.main.ScreenToWorldPoint(targetPointPosition);
        // targetPoint.transform.position = targetPointPosition;
    }
    //Pointing the gun in that direction
    void AimLasers()
    {
        foreach (GameObject laser in lasers)
        {
            Vector3 fireDirection = targetPoint.transform.position - transform.position;
            Quaternion rotationTarget = Quaternion.LookRotation(fireDirection);
            laser.transform.rotation = rotationTarget;   
        }
    }
}
