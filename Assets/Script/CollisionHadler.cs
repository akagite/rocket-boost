using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Splines;
using static UnityEditor.FilePathAttribute;

public class CollisionHadler : MonoBehaviour
{
    AudioSource audioSource;
    InputAction rotation;
    bool isControllable = true;
    bool isCollision = true;

    [SerializeField] float waitSecond = 0f;
    [SerializeField] AudioClip success;
    [SerializeField] AudioClip crash;
    [SerializeField] ParticleSystem successParticle;
    [SerializeField] ParticleSystem crashParticle;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        successParticle.Stop();
        crashParticle.Stop();
    }

    private void Update()
    {
        RespondToDebugKeys();
    }

    void RespondToDebugKeys()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            espera();
        }

        else if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            isCollision = !isCollision;
            Debug.Log(" C is press");
        }
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!isControllable || !isCollision) { return; }

        switch (other.gameObject.tag)
        {
            case "Amigo":
                Debug.Log("voce começou a jogar");
                break;
            case "Fuel":
                Debug.Log("voce vai explidir");
                break;
            case "Finish":
                espera();
                break;
            default:
                StartCrashSequence();
                break;  

        }
    }


    void espera()
    {
        isControllable = false;
        successParticle.Play();
        audioSource.Stop();
        GetComponent<Movement>().enabled = false;
        Invoke("NextLevel", waitSecond);
        audioSource.PlayOneShot(success);
    }
    void StartCrashSequence()
    {
        isControllable = false;
        crashParticle.Play();
        audioSource.Stop();
        GetComponent<Movement>().enabled = false;
        Invoke("RealoadLevel", waitSecond);
        audioSource.PlayOneShot(crash);
    }
    void NextLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        int NextScene = currentScene + 1;
        if (NextScene ==  SceneManager.sceneCountInBuildSettings)
        {
            NextScene = 0;
        }
        SceneManager.LoadScene(NextScene);
    }

    void RealoadLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
}
