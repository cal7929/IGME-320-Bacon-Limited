using UnityEngine;

public class SpawnBoxMovement : MonoBehaviour
{
    [SerializeField] public GameObject box;

    [SerializeField] private GameObject button;
    [SerializeField] private MeshRenderer buttonMesh;

    [SerializeField] public Material buttonOn;

    private bool boxSpawned = false;

    private void OnTriggerEnter(Collider other)
    {
        if (!boxSpawned)
        {
            Debug.Log("Button pressed");

            //Change the button to green 
            buttonMesh.material = buttonOn;

            //Move button down
            button.transform.position = new Vector3(
                button.transform.position.x,
                button.transform.position.y - .05f,
                button.transform.position.z);

            Instantiate(box, new Vector3(-34.78f, 4f, -45f), Quaternion.identity);
        }
    }
}
