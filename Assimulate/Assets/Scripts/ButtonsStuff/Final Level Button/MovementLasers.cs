
using UnityEngine;

public class MovementLasers : MonoBehaviour
{
    [SerializeField] private GameObject button;

    [SerializeField] private MeshRenderer buttonMesh;

    [SerializeField] public Material buttonOn;
    [SerializeField] public Material buttonOff;

    [SerializeField] private GameObject laser;
    [SerializeField] private GameObject laser2;
    [SerializeField] private GameObject laser3;
    [SerializeField] private GameObject laser4;
    [SerializeField] private GameObject laser5;
    [SerializeField] private GameObject laser6;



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
            //If buttons pressed equal 4 set the laser to invisible 

            laser.SetActive(false);
            laser2.SetActive(false);
            laser3.SetActive(false);
            laser4.SetActive(false);
            laser5.SetActive(false);
            laser6.SetActive(false);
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
            //if laser is invisible, make it visible again

            laser.SetActive(true);
            laser2.SetActive(true);
            laser3.SetActive(true);
            laser4.SetActive(true);
            laser5.SetActive(true);
            laser6.SetActive(true);
        }
    }
}
