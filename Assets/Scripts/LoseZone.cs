using UnityEngine;
using UnityEngine.SceneManagement;

public class LoseZone : MonoBehaviour
{
    public GameObject loseUI; 

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Показываем UI поражения
            if (loseUI != null)
            {
                loseUI.SetActive(true);
            }

            Time.timeScale = 0;
        }
    }
}