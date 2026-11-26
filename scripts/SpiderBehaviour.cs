using UnityEngine;

public class SpiderBehaviour : MonoBehaviour
{
    private bool hit = false;

    private void OnTriggerEnter(Collider other)
    {
        if (hit || !other.CompareTag("Car")) return;
        hit = true;

        ScoreManager.Instance.AddPoints(-1);
        Destroy(gameObject);
    }
}