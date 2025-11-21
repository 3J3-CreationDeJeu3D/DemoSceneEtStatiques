using UnityEngine;
using TMPro;

public class Pointage : MonoBehaviour
{
   public static int pointageAlea;
    void Start()
    {
         pointageAlea = Random.Range(0, 100);
         GetComponent<TextMeshProUGUI>().text = pointageAlea.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
