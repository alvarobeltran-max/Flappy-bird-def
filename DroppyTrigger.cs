using UnityEngine;

public class DroppyTrigger : MonoBehaviour
{

    [SerializeField]
    Droppy target;

    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }



    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            if (target)
            {
                Debug.Log("Droppy cayendo");
                target.Activate();
            }
        }
    }


}
