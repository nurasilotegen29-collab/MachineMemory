using UnityEngine;
using UnityEngine.SceneManagement;

public class DoorPortal : MonoBehaviour
{
    [SerializeField] private string sceneToLoad = "YUrta";

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("PLAYER ENTERED — LOADING SCENE");
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
