using UnityEngine;

public class Persistance : MonoBehaviour
{
    public static Persistance instance; // création d'un singleton pour éviter la superposition de plusieurs musique
    void Start()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        { 
            Destroy(gameObject);
        }

       
    }

 
}
