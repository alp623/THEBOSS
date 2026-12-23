using UnityEngine;
using UnityEngine.SceneManagement;

public class UIMANAGER : MonoBehaviour
{
    public GameObject inGame, endGameWIN, endGameLOSE;
    private void Start()
    {
        inGame.SetActive(true);
        endGameWIN.SetActive(false);
        endGameLOSE.SetActive(false);
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
