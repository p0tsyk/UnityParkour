using UnityEngine;
using TMPro;

public class PlayerCollector : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public GameObject winText; 

    public int totalItems = 5; 
    private int collectedCount = 0;

    public GameObject finalSphere;
    public GameObject finishPlatform; 
    public Material goldMaterial; 

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Collectible"))
        {
            collectedCount++;
            Destroy(other.gameObject); 

            scoreText.text = "Собрано: " + collectedCount + "/" + totalItems;

            if (collectedCount >= totalItems)
            {
                finalSphere.SetActive(true);

                scoreText.text = "Молодец! " + "Забирай скорее суперсферу!";
            }
        }

        if (other.CompareTag("FinalCollectible"))
        {
            Destroy(other.gameObject);
            winText.SetActive(true); 
            Time.timeScale = 1;     
        }
    }
}