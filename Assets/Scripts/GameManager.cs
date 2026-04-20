using UnityEngine;
using UnityEngine.SceneManagement;
public class GameManager : MonoBehaviour
{
    [SerializeField] private float restartDelay = 1f;
    [SerializeField] private GameObject completeLevelUI = null;
    private bool gameHasEnded = false;
    private void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void CompleteLevel()
    {
        completeLevelUI.SetActive(true);
    }
    public void Endgame ()
    {
        if (gameHasEnded == false)
        {
            gameHasEnded = true;
            Invoke("Restart", restartDelay);
        }
    }
}