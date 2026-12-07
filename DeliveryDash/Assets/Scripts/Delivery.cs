using UnityEngine;

public class Delivery : MonoBehaviour
{
    bool hasPackage = false;

    [SerializeField] float destroyDelay = 0.2f;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Package") && !hasPackage)
        {
            Debug.Log("Pickup Package");
            hasPackage = true;
            GetComponent<ParticleSystem>().Play();
            Destroy(other.gameObject, destroyDelay);
        }

        if (other.CompareTag("Customer") && hasPackage)
        {
            Debug.Log("Deliver Package");
            GetComponent<ParticleSystem>().Stop();
            hasPackage = false;
        }
    }
}
