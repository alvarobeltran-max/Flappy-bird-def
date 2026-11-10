using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;


public class PlayerImputController1 : MonoBehaviour
{

    Vector2 move = new Vector2(0, 0);  //Vector que guarda la dirección en la que movemos 
    Vector3 direction = new Vector3(0, 0, 0); //Recibe la dirección de move, convierte estos valores en una dirección 3D

    [SerializeField]
    float speed = 5f; //Velocidad de movimiento

    bool jump;

    Rigidbody rb; //Se añade para que tenga físicas nuestro pesonaje

    [SerializeField]
    float ThrustForce = 500f; //Esto es la fuerza del salto





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        rb = GetComponent<Rigidbody>(); //Guarda la referencia a rigidbody de unity en rb

    }


    // Update is called once per frame
    void Update()
    {

        if (jump)
        {
            Jump();
        }

        rb.linearVelocity = new Vector3(speed, rb.linearVelocity.y, 0f);

    }






    //Creamos dos funciones para mover
    //  OnMove: Detecta cuando se están pulsando las teclas y las almacena en move
    //  Move: Ejecuta el movimiento con los datos que le llegan de OnMove

    public void OnMove(InputValue value)
    {
        move = value.Get<Vector2>();
    }


    public void Move()
    {

        direction.x = move.x;
        direction.z = move.y;

        transform.Translate(direction.x * Time.deltaTime * speed,
        direction.y * Time.deltaTime * speed,
        direction.z * Time.deltaTime * speed);
    }









    //Creamos dos funciones para mover
    //  OnJump: Detecta cuando se están pulsando las teclas
    //  Jump: Ejecuta el movimiento con los datos que le llegan de OnJump


    public void OnJump(InputValue value)
    {
        jump = value.isPressed;
    }



    private void Jump()
    {
        //Debug.Log("Jumping!"); //Para que se vea en la ventana de comandos 

        rb.AddRelativeForce(Vector3.up * ThrustForce * Time.fixedDeltaTime);
        // Vector3.up = (0,1,0) al multiplicar por la fuerza nos queda el vector de movimiento del salto
        //es decir, por ejemplo, (0,100,0)

        jump = false;
    }



}
