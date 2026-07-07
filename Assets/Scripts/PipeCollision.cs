using UnityEngine;

public class PipeCollision : MonoBehaviour
{
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            // TODO Implement game over here
        }
    }
}
