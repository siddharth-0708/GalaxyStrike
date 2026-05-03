using UnityEngine;
using UnityEngine.InputSystem;

public class playerMove : MonoBehaviour
{
    [SerializeField] float controlSpeed = 40f;
    [SerializeField] float xClampRange = 10f;
    [SerializeField] float yClampRange = 10f;
    [SerializeField] float controlRollFactor = 20f;
    [SerializeField] float controlPitchFactor = 15f;
    [SerializeField] float rotationFactor = 20f;
    Vector2 movement;

    void Update()
    {
        ProcessTranslation();
        ProcessRotation();
    }
    void ProcessTranslation()
    {
        float xOffset = movement.x * controlSpeed * Time.deltaTime;
        float xRawPos = transform.localPosition.x + xOffset;
        float clampedXpos = Mathf.Clamp(xRawPos, -xClampRange, xClampRange);

        float yOffset = movement.y * controlSpeed * Time.deltaTime;
        float yRawPos = transform.localPosition.y + yOffset;
        float clampedYpos = Mathf.Clamp(yRawPos, -yClampRange, yClampRange);

        transform.localPosition = new Vector3(clampedXpos, clampedYpos, 0f);
    }
    void ProcessRotation(){
        float roll = -controlRollFactor* movement.x;
        float pitch = -controlPitchFactor* movement.y;

        Quaternion targetRotation =  Quaternion.Euler(pitch, 0f ,roll);
        transform.localRotation = Quaternion.Lerp(transform.localRotation, targetRotation, rotationFactor * Time.deltaTime);
    }
    public void OnMove(InputValue value)
    {
        movement = value.Get<Vector2>();
    }
}
