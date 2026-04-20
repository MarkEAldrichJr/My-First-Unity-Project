using UnityEngine;
public class DeactivateBehindPlayer : MonoBehaviour
{
    private void OnTriggerExit(Collider other)
    {
        other.gameObject.SetActive(false);
    }
}