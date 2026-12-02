using UnityEngine;

public class MovementGlass : MonoBehaviour
{
    [SerializeField] private GameObject button;

    [SerializeField] private MeshRenderer buttonMesh;

    [SerializeField] public Material buttonOn;
    [SerializeField] public Material buttonOff;

    [SerializeField] private GameObject movementIntoBlockerGlass;



    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("InteractableObj"))
        {
            //Change the button to green 
            buttonMesh.material = buttonOn;

            //Move button down
            button.transform.position = new Vector3(
                button.transform.position.x,
                button.transform.position.y - .05f,
                button.transform.position.z);

            //Make glass invisible
            movementIntoBlockerGlass.SetActive(false);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("InteractableObj"))
        {
            //Change the button to red 
            buttonMesh.material = buttonOff;

            //Move the button back up
            button.transform.position = new Vector3(
                button.transform.position.x,
                button.transform.position.y + .05f,
                button.transform.position.z);

            movementIntoBlockerGlass.SetActive(true);
        }
    }
}
