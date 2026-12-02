using UnityEngine;

public class CharPush : MonoBehaviour
{
    Rigidbody rb;
    private bool isPossessed;
    private Host host;

    [SerializeField] private float pushableMass = 100f;
    [SerializeField] private float nonPushableMass = 9999999f;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        host = GetComponent<Host>();
        isPossessed = host.IsPossessed;
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        isPossessed = host.IsPossessed;
        if (isPossessed)
        {
            rb.mass = pushableMass;
        }
        else
        {
            rb.mass = nonPushableMass;
        }
    }
}
