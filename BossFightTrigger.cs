using UnityEngine;

public class BossFightTrigger : MonoBehaviour
{
    [Header("Stone Settings")]
    public Rigidbody2D stoneRb;    
    public float fallGravity = 5f; 

    [Header("Boss Settings")]
    public BossAI bossScript;      

    private bool hasTriggered = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.CompareTag("Player") && !hasTriggered)
        {
            StartBossEncounter();
        }
    }

    void StartBossEncounter()
    {
        hasTriggered = true;


        if (stoneRb != null)
        {
            stoneRb.gravityScale = fallGravity;
        }

        if (bossScript != null)
        {
            bossScript.canAct = true;
        }


        this.enabled = false;
    }
}