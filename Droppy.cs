using UnityEngine;

public class Droppy : MonoBehaviour
{

    Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = false;

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void Activate()
    {
        rb.useGravity = true;
    }


}
