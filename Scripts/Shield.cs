using System.Collections;
using UnityEngine;

public class Shield : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        StartCoroutine(DeleteSelf());
    }

    private IEnumerator DeleteSelf()
    {
        yield return new WaitForSeconds(2f);
        Destroy(gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Bucket"))
        {
            Bucket bucket = other.GetComponent<Bucket>();
            if (bucket != null)
            {
                bucket.ActivateShield(); 
            }
            Destroy(gameObject);
        }
    }
}
