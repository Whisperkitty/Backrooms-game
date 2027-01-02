using UnityEngine;

public class coinPickup : MonoBehaviour
{
    [SerializeField] AudioClip pickupSound;
    private bool collected;


    private void OnTriggerEnter(Collider other)
    {
        if (collected || !other.CompareTag("Player"))
            return;

        collected = true;

        if (other.TryGetComponent(out playerCoinPickup counter))
            counter.coinCounter += 1;


        if (pickupSound != null)
            AudioSource.PlayClipAtPoint(pickupSound, transform.position);

        Destroy(gameObject);


    }
}
