using UnityEngine;
using TMPro;

public class AfficheMessageFinal : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GetComponent<TextMeshProUGUI>().text = $"Bravo! Vous avez obtenu {Pointage.pointageAlea} points!";
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
