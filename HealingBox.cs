using UnityEngine;

public class HealingBox : MonoBehaviour
{
    public int potionsInside = 2;
    private bool isPlayerNearby = false;

    void Update()
    {

        if (isPlayerNearby && Input.GetKeyDown(KeyCode.E))
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                PlayerItemManager itemManager = player.GetComponent<PlayerItemManager>();
                if (itemManager != null)
                {
                    itemManager.AddPotions(potionsInside);
                    Destroy(gameObject);
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            isPlayerNearby = false;
        }
    }
}