using System.Collections;
using System.Collections.Generic;
using UnityEngine;

        public class Fruit : MonoBehaviour
        {
   
            void Start()
            {
        
            }

   
            void Update()
            {
        
            }

            private void OnCollisionEnter(Collision collision)
            {
                StartCoroutine(DeleteSelf());
            }


            private IEnumerator DeleteSelf() {

                yield return new WaitForSeconds(2f);
                Destroy(gameObject);
            }

            private void OnTriggerEnter(Collider other)
            {
                if (other.CompareTag("Bucket"))
                {
                    Destroy(gameObject);
                }
            }
        }
