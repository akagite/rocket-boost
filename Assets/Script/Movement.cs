using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;
    [SerializeField] float thrustStrength = 0f;
    [SerializeField] float rotationStrength = 0f;
    [SerializeField] AudioClip mainEngine;

    Rigidbody rb;
    AudioSource audioSource;

    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
        
    }

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }
    private void FixedUpdate()
    {
        voar();
        rotacao();
    }

    void voar()
    {
        if (thrust.IsPressed())
        {
            rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(mainEngine);    
            }
        }
        else
        {
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
            }
        }
    }
    void rotacao()
    {
        float rotationInput = rotation.ReadValue<float>();
        if (rotationInput < 0)
        {
            metodoRotacao(rotationStrength);
        }
        else if (rotationInput > 0)
        {
            metodoRotacao(-rotationStrength);
        }
       
    void metodoRotacao(float rotationThisFrame)
        {
                rb.freezeRotation = true;
                transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
                rb.freezeRotation = false;
        }

    }
}
