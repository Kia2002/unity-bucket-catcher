using System.Collections;
using UnityEngine;

public class Bomb : MonoBehaviour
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

    
}
