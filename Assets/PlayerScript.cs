using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    public float velocity;
    public Rigidbody2D rigid;
    public GameObject[] elevators;
    GameObject closestElevator;
    public int timeout;
    public bool inElevator;
    void Start()
    {
        velocity = 5f;
        rigid = GetComponent<Rigidbody2D>();
        elevators = GameObject.FindGameObjectsWithTag("elevators");
        timeout = 0;
        closestElevator = null;
        inElevator = false;
    }

    // Update is called once per frame

    private GameObject getElevator()
    {
        for (int i = 0; i < elevators.Length; i++)
        {
            if (Vector3.Distance(elevators[i].transform.position, transform.position)<0.5f){
                return elevators[i];
            }
        }
        return null;
    }
    void Update()
    {
        if (!inElevator && Keyboard.current.dKey.isPressed == true)
        {
            rigid.linearVelocityX = velocity;
        }
        if (!inElevator && Keyboard.current.aKey.isPressed == true)
        {
            rigid.linearVelocityX = -velocity;
        }
        if (Keyboard.current.spaceKey.isPressed == true && timeout==0)
        {
            if (!inElevator)
            {
                closestElevator = getElevator();
                if (closestElevator != null)
                {
                    inElevator = true;
                    transform.position = closestElevator.transform.position;
                    timeout = 120;
                }
            }
            else
            {
                inElevator = false;
                transform.position = closestElevator.transform.position;
                timeout = 120;
                closestElevator = null;
            }
        }
        if (timeout > 0)
        {
            timeout--;
        }
        if (inElevator)
        {
            rigid.linearVelocityX = 0;
        }
    }
}
