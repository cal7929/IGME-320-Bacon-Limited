using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathBarrier : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("InteractableObj"))
        {
            Debug.Log("Interactable object entered the death barrier.");
            Interactable interactableScript = other.GetComponent<Interactable>();
            if (interactableScript != null)
            {
                interactableScript.OnDestroy();
                return;
            }
        }

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
