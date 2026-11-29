using UnityEngine;

public class TutorialButtons : MonoBehaviour
{
    [SerializeField] public HelpWithButtons helpWithButtons;

    [SerializeField] private GameObject button;

    [SerializeField] private MeshRenderer buttonMesh;

    [SerializeField] public Material buttonOn;
    [SerializeField] public Material buttonOff;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("InteractableObj"))
        {
            Debug.Log("Button pressed");
            //Make the buttons pressed +1
            helpWithButtons.buttonsPressed++;

            //Change the button to green 
            buttonMesh.material = buttonOn;

            //Move button down
            button.transform.position = new Vector3(
                button.transform.position.x,
                button.transform.position.y - .05f,
                button.transform.position.z);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("InteractableObj"))
        {
            //Make the buttons pressed -1
            helpWithButtons.buttonsPressed--;

            //Change the button to red 
            buttonMesh.material = buttonOff;

            //Move the button back up
            button.transform.position = new Vector3(
                button.transform.position.x,
                button.transform.position.y + .05f,
                button.transform.position.z);
        }
    }
}
