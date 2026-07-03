using UnityEngine;

public class Gear : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Íæ¼ÒµÄ±êÇ©Player
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.GetComponent<PlayerController>().OnHit();
        }
    }
}
