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
    [SerializeField] ParticleSystem mainEngineParticle;
    [SerializeField] ParticleSystem rightEngineParticle;
    [SerializeField] ParticleSystem leftEngineParticle;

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
        mainEngineParticle.Stop();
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
            StartThrusting();
        }
        else
        {
            if (audioSource.isPlaying)
            {
                audioSource.Stop();
                mainEngineParticle.Stop();
            }
        }
    }

    void StartThrusting()
    {
        rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);
        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(mainEngine);
        }

        if (!mainEngineParticle.isPlaying)
        {
            mainEngineParticle.Play();
        }
    }
        void rotacao()
    {
        float rotationInput = rotation.ReadValue<float>();
        if (rotationInput < 0)
        {
            rotationRight();
            metodoRotacao(rotationStrength);
        }
        else if (rotationInput > 0)
        {
            rotationLeft();
            metodoRotacao(-rotationStrength);
        }

        else
        {
            rightEngineParticle.Stop(true);
            leftEngineParticle.Stop(true);
        }

        void metodoRotacao(float rotationThisFrame)
        {
                rb.freezeRotation = true;
                transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
                rb.freezeRotation = false;
        }

        void rotationRight()
        {
            if (!leftEngineParticle.isPlaying)
            {
                rightEngineParticle.Stop(true);
                leftEngineParticle.Play();
            }
        }

        void rotationLeft()
        {
            if (!leftEngineParticle.isPlaying)
            {
                 
                rightEngineParticle.Play();
            }
        }

    }
}
