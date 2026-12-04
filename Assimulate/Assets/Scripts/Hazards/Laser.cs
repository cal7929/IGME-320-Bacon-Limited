using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

public class Laser : MonoBehaviour
{
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private float laserDistance = 8f;
    [SerializeField] private LayerMask ignoreMask;
    [SerializeField] private GameObject ImmunePlayer;
    [SerializeField] private UnityEvent OnHitTarget;

    //true when being blocked this tick
    private bool isBeingBlockedByImmune = false;

    private RaycastHit rayHit;
    private Ray ray;

    private void Awake()
    {
        lineRenderer.positionCount = 2;
    }

    private void Update()
    {
        ray = new Ray(transform.position, transform.forward);

        // Shoot raycast with specified distance and layer mask
        if (Physics.Raycast(ray, out rayHit, laserDistance, ~ignoreMask))
        {
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, rayHit.point);

            // Check if the laser hit the immune player
            if (rayHit.collider.gameObject == ImmunePlayer)
            {
                //if last frame was not being blocked but is not (just blocked this frame)
                if(isBeingBlockedByImmune == false)
                {
                    //Increase amount of lasers being blocked
                    ImmunePlayer.GetComponent<SoundBody>().OnLaserTouchSound();
                }
                isBeingBlockedByImmune = true;
                return;
            }

            //if it gets here, it is not being blocked by immune
            isBeingBlockedByImmune = false;

            // Check if the laser hit a Player or box
            if (rayHit.collider.CompareTag("Player"))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
                return;
            }
            if (rayHit.collider.CompareTag("InteractableObj"))
            {
                //call OnDestroy on the Interactable script
                Interactable interactableScript = rayHit.collider.GetComponent<Interactable>();
                if (interactableScript != null)
                {
                    interactableScript.OnDestroy();
                }
            }

        }
        else
        {
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, transform.position + transform.forward * laserDistance);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, transform.forward * laserDistance);

        if (rayHit.collider != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(rayHit.point, 0.5f);
        }
    }
}

