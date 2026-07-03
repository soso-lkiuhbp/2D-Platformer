using UnityEngine;

public class Fruit : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 玩家的标签Player
        if (collision.gameObject.CompareTag("Player"))
        {
            // 被玩家触碰之后隐藏
            gameObject.SetActive(false);
        }
    }
}
