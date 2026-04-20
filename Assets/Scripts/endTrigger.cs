using UnityEngine;
public class endTrigger : MonoBehaviour
{
    [SerializeField] private GameManager gameManager = null;
    private void OnTriggerEnter()
    {
        gameManager.CompleteLevel();
    }
}