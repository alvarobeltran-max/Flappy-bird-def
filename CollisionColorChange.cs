using UnityEngine;

public class CollisionColorChange : MonoBehaviour
{

    [SerializeField]
    public Color hitcolor, naturalColor;

    [SerializeField]
    MeshRenderer cilindro1;
    [SerializeField]
    MeshRenderer cilindro2;
    [SerializeField]
    MeshRenderer cilindro3;

    PlayerCollisionManager playerCollision;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        naturalColor = GetComponent<MeshRenderer>().material.color;
        playerCollision = FindAnyObjectByType<PlayerCollisionManager>();

    }

    // Update is called once per frame
    void Update()
    {

    }


    private void OnCollisionEnter(Collision other)
    {

        if (other.gameObject.CompareTag("Player"))
        {
            cilindro1.material.color = hitcolor;
            cilindro2.material.color = hitcolor;
            cilindro3.material.color = hitcolor;

            playerCollision.ProcessHit();

            //Debug.Log("Cambiando color");
        }


    }

    private void OnCollisionExit(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            cilindro1.material.color = naturalColor;
            cilindro2.material.color = naturalColor;
            cilindro3.material.color = naturalColor;
        }

    }


}
