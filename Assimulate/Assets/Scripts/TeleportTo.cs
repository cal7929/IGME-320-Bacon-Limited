using UnityEngine;
using UnityEngine.SceneManagement;

public class TeleportTo : MonoBehaviour
{
   private void OnCollisionEnter(Collision collision)
    {

        int sceneNumber = SceneManager.GetActiveScene().buildIndex;
        if (collision.gameObject.CompareTag("Player"))
        {
            switch(sceneNumber)
            {
                case 1:
                    SceneManager.LoadScene(2);
                    break;

                case 2:
                    SceneManager.LoadScene(3);
                    break;

                case 3:
                    SceneManager.LoadScene(4);
                    break;

                case 4:
                    SceneManager.LoadScene(5);
                    break;

                case 5:
                    SceneManager.LoadScene(0);
                    break;
            }
        }
    }
}
