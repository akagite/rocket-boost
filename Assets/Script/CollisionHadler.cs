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

    [SerializeField] float waitSecond = 0f;
    [SerializeField] AudioClip success;
    [SerializeField] AudioClip crash;


    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!isControllable) { return; }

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
        audioSource.Stop();
        GetComponent<Movement>().enabled = false;
        Invoke("NextLevel", waitSecond);
        audioSource.PlayOneShot(success);

    }
    void StartCrashSequence()
    {
        isControllable = false;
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
