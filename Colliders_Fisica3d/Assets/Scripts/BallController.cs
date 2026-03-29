using UnityEngine;
using UnityEngine.InputSystem; 

public class BallController : MonoBehaviour
{
    public float Force = 800f;
    public float rotationSpeed = 60f;
    public float FueraEnY = -5f;
    float horizontalInput = 0f;

    bool EnMovimiento = false;


    Rigidbody rb;
    Vector3 initialPosition;
    Quaternion initialRotation;
   



    void Start()
    {
        rb = GetComponent<Rigidbody>();
        initialPosition = transform.position;
        initialRotation = transform.rotation;
    }

    void Update()
    {
        if (!EnMovimiento)
        {
            if (Mathf.Abs(horizontalInput) > 0.01f)
            {
                transform.Rotate(Vector3.up, horizontalInput * rotationSpeed * Time.deltaTime);
            }
        }

       
        if (transform.position.y < FueraEnY)
        {
            ResetBall();
        }
    }

 
    public void OnMove(InputAction.CallbackContext context)
    {
        horizontalInput = context.ReadValue<float>();
        
    }

    public void OnJump(InputAction.CallbackContext context)
    {
        if (context.performed && !EnMovimiento)
        {
           LanzamientoBall();
        }
    }

    void LanzamientoBall()
    {

        EnMovimiento = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.AddForce(transform.forward * Force);
    }

    public void ResetBall()
    {


        EnMovimiento = false;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        transform.position = initialPosition;
        transform.rotation = initialRotation;

    }
}
