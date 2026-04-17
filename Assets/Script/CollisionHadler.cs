using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static UnityEditor.FilePathAttribute;

public class CollisionHadler : MonoBehaviour
{
    InputAction rotation;
    [SerializeField] float waitSecond = 0f;

    private void OnCollisionEnter(Collision other)
    {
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
        GetComponent<Movement>().enabled = false;
        Invoke("NextLevel", waitSecond);
        

    }
    void StartCrashSequence()
    {
        GetComponent<Movement>().enabled = false;
        Invoke("RealoadLevel", waitSecond);
        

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
