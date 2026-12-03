using UnityEngine;

public class MusicManager : MonoBehaviour
{
    //singleton
    private static MusicManager instance;

    void Awake()
    {
        //Destroy duplicates when reloading the starting scene
        if(instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
