using Unity.VisualScripting.Antlr3.Runtime;
using UnityEngine;

/// <summary>
/// Handles possessing and un-possessing hosts, and keeps track of which creature the player currently controls.
/// </summary>
public class PossessionHandler : MonoBehaviour
{
    [SerializeField]
    OrbitalCamera orbitalCamera;

    [SerializeField]
    Rigidbody parasite;

    [SerializeField]
    float possessionRange = 1.5f;

    [SerializeField]
    float parasiteCameraHeight = 0.2f;

    [SerializeField]
    float parasiteCameraDistance = 2f;

    [SerializeField]
    float assimilateTime = 0.75f;

    [SerializeField]
    float unAssimilateTime = 0.75f;

    float holdProgress;
    bool interactHeld;

    /// <summary>
    /// The host currently being possessed. Null while the player is controlling the parasite.
    /// </summary>
    public Host CurrentHost { get; private set; }

    /// <summary>
    /// The Movement of whatever creature the player is controlling right now 
    /// </summary>
    public Movement CurrentMovement { get; private set; }

    Movement parasiteMovement;
    Host nearbyHost;

    bool isPaused;

    //Events for primarily sound effect purposes,
    //these can be used by other scripts to trigger stuff when the specific event happens.
    public event System.Action<Host> Possessed;
    public event System.Action<Host> Released;

    void Awake()
    {
        //The player always starts as the parasite
        parasiteMovement = parasite.GetComponent<Movement>();
        CurrentMovement = parasiteMovement;
    }

    void Start()
    {
        //Sets parasite's friction to no friction. Moved here from Awake so it
        //no longer depends on which Awake runs first
        parasiteMovement.SetFriction(true);

        //The camera always starts on the parasite
        FollowParasite();
    }

    void Update()
    {
        if (CurrentHost == null)
        {
            UpdateNearbyHost();
            UpdateAssimulation();
        }
        else
        {
            UpdateRelease();
        }
    }

    /// <summary>
    /// Call when the interact button is pressed down.
    /// Releases immediately if inside a host, otherwise starts assimilating.
    /// </summary>
    public void InteractPressed()
    {
        interactHeld = true;
    }

    /// <summary>
    /// Call when the interact button is let go. Cancels assimilation.
    /// </summary>
    public void InteractReleased()
    {
        interactHeld = false;
    }

    void UpdateRelease()
    {
        if (!interactHeld)
        {
            if (holdProgress > 0f)
            {
                holdProgress = 0f;
                CurrentHost.SetMeterProgress(0f);
                CurrentHost.UnAssimulatingPrompt(false);
            }
            return;
        }

        CurrentHost.UnAssimulatingPrompt(true);
        holdProgress += Time.deltaTime / unAssimilateTime;
        CurrentHost.SetMeterProgress(holdProgress);

        if (holdProgress >= 1f)
        {
            Release();
        }
    }

    void UpdateAssimulation()
    {
        if (nearbyHost == null || !interactHeld)
        {
            ResetProgress();
            return;
        }

        holdProgress += Time.deltaTime / assimilateTime;
        nearbyHost.SetMeterProgress(holdProgress);

        if (holdProgress >= 1f)
        {
            Possess(nearbyHost);
        }
    }

    void ResetProgress()
    {
        if (holdProgress == 0f) return;
        holdProgress = 0f;
        if (nearbyHost != null) nearbyHost.SetMeterProgress(0f);
    }

    /// <summary>
    /// Finds the closest host within range of the parasite and stores it in nearbyHost.
    /// Also shows the interact prompt on that host and hides it on the previous one.
    /// </summary>
    void UpdateNearbyHost()
    {
        //Track the closest host found, starting with the maximum distance
        Host best = null;
        float bestDist = possessionRange;

        //Check every active host and keep the closest one that is in range
        foreach (Host h in Host.All)
        {
            float d = h.DistanceTo(parasite.position);
            if (d < bestDist)
            {
                bestDist = d;
                best = h;
            }
        }

        //If the closest host is the current one, change nothing
        if (best == nearbyHost) return;

        //Hide the old host's prompt so multiple aren't on screen at the same time
        if (nearbyHost != null)
        {
            nearbyHost.AssimulatingPrompt(false);
            nearbyHost.SetMeterProgress(0f);
        }

        holdProgress = 0f;

        nearbyHost = best;

        if (nearbyHost != null) nearbyHost.SetMeterProgress(0f);

        //Show the prompt on the new closest host
        if (nearbyHost != null)
        {
            nearbyHost.AssimulatingPrompt(true);
        }
    }

    /// <summary>
    /// Moves the player's control from the parasite into the host.
    /// The parasite is hidden, and the camera switches to follow the host.
    /// </summary>
    void Possess(Host target)
    {
        //Every host needs a Movement script so the player can control it
        Movement targetMovement = target.GetComponent<Movement>();
        if (targetMovement == null)
        {
            Debug.LogWarning(target.name + " has no Movement script, so it can't be possessed.");
            return;
        }

        holdProgress = 0f;      
        interactHeld = false;   
        target.SetMeterProgress(0f);

        //Remove the prompt after possessing the host
        target.AssimulatingPrompt(false);
        target.UnAssimulatingPrompt(false);
        nearbyHost = null;

        //Make the target host the current host
        CurrentHost = target;
        CurrentHost.IsPossessed = true;
        CurrentMovement = targetMovement;

        //Make the new targets friction 0
        targetMovement.SetFriction(true);

        //Hide the parasite while it is inside the host, and then set camera to follow the host
        parasite.gameObject.SetActive(false);
        orbitalCamera.Follow(target.transform, target.cameraHeight, target.cameraDistance);

        //Send a signal that the target host been possessed
        Possessed?.Invoke(target);
    }

    /// <summary>
    /// Moves the player's control from the current host back to the parasite.
    /// </summary>
    void Release()
    {
        CurrentHost.SetMeterProgress(0f);
        CurrentHost.AssimulatingPrompt(false);
        CurrentHost.UnAssimulatingPrompt(false);
        holdProgress = 0f;
        interactHeld = false;

        //Return all friction to the creature
        CurrentHost.GetComponent<Movement>().SetFriction(false);

        //Activate the parasite to be controlled by the player again
        parasite.transform.position = CurrentHost.transform.TransformPoint(CurrentHost.ejectOffset);
        parasite.gameObject.SetActive(true);
        parasite.linearVelocity = Vector3.zero;
        parasiteMovement.SetFriction(true);

        //Mark the creature that was just left, mostly for sound purposes
        Host previousHost = CurrentHost;
        Released?.Invoke(previousHost);
    
        CurrentHost.IsPossessed = false;
        CurrentHost = null;
        CurrentMovement = parasiteMovement;
        FollowParasite();

    }

    void FollowParasite()
    {
        orbitalCamera.Follow(parasite.transform, parasiteCameraHeight, parasiteCameraDistance);
    }

    /// <summary>
    /// Called by PlayerController when the pause state changes.
    /// While paused every prompt and meter is hidden and nothing updates.
    /// </summary>
    public void SetPaused(bool value)
    {
        if (isPaused == value) return;
        isPaused = value;

        holdProgress = 0f;
        interactHeld = false;

        if (isPaused)
        {
            if (CurrentHost != null) CurrentHost.HideAllPrompts();
            if (nearbyHost != null) nearbyHost.HideAllPrompts();
        }
        else if (CurrentHost == null && nearbyHost != null)
        {
            nearbyHost.AssimulatingPrompt(true);
        }
    }
}