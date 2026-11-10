using UnityEngine;

public class Ground : MonoBehaviour
{

    //bool isgrounded;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {



    }

    private void OnTriggerEnter(Collider other)
    {

        // Other es el otro elemento con el que vamos a chocar, compare tag mira su etiqueta

        if (other.gameObject.CompareTag("Player"))
        {
            //isgrounded = true;
            //Debug.Log("Floor");

            LevelController levelcontroller = FindAnyObjectByType<LevelController>();

            if (levelcontroller)
            {
                levelcontroller.ReloadLevel();
            }
        }

    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            //isgrounded = false;

        }
    }
}


