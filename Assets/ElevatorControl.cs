using UnityEngine;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Threading;
using System.Linq;
public class ElevatorControl : MonoBehaviour
{
    public TMPro.TextMeshProUGUI floorText;
    public float speed;
    private Queue<GameObject> calls; // The elevator queue
    private List<GameObject> doors; // All the elvator doors connected to a particular elevator
    public int queueSize;
    private bool moving;
    public int currentFloor = 2;
    public List<int> nextFloor; // stores all the floors that the elevator will travel to
    public int maxFloors; // Maximum number of floors that an elevator can go up
    public int timeout=0; // Time that an elevator waits on a floor (minimum)
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moving = false;
        speed = 2f;
        calls = new Queue<GameObject>();
        floorText = GetComponentInChildren<TMPro.TextMeshProUGUI>();
        queueSize = 0;
        nextFloor = new List<int>();
        nextFloor.Add(currentFloor);
        doors = new List<GameObject>();
        GameObject allDoors=null; // get the parent object of the doors
        foreach (Transform child in transform)
        {
            if (child.CompareTag("door"))
            {
                allDoors=child.gameObject;
                break;
            }
        }
        allDoors.transform.SetParent(null);// set parent to null so that doors don't move when the elevator moves
        foreach(Transform child in allDoors.transform)
        {   
            doors.Add(child.gameObject); //caching all doors connected to an elevator for easy and fast access
        }
        maxFloors=doors.Count;
    }
    public void CallElevator(GameObject door)
    {
        if ((calls.Count>0 && calls.Peek()==door) || door==null ) // if door exists, if an elevator is called to a floor checks if it is the floor it is going to
        {
            return;
        }
        nextFloor.Add(door.tag[^1] - 48); // door.tag[^1] returns the ascii character of the last character in the string and 48 represents 0
        calls.Enqueue(door);
        queueSize++;
    }
    // Update is called once per frame
    void Update()
    {
        if(timeout==0 && !moving && calls.Count > 0)
        {
            StartCoroutine(MoveElevator(calls.Dequeue()));
        }
        if (timeout > 0)
        {
            timeout--;
        }
        floorText.text = currentFloor.ToString();

    }
    public GameObject FindDoorWithTag(string tag) // finds the door that corresponds to a particular floor
    {
        foreach (GameObject door in doors)
        {
            if (door.CompareTag(tag)) 
            {
                return door;
            }
        }
        return null;
    }
    System.Collections.IEnumerator MoveElevator(GameObject door)
    {
        moving = true;
        nextFloor.Remove(currentFloor);// elevator will no longer travel to the current floor
        while (Vector3.Distance(door.transform.position, transform.position) > 0.01f)
        {
            transform.position = Vector3.MoveTowards(transform.position,door.transform.position, speed*Time.deltaTime); // smooth movement of elevator
            yield return null;
        }
        currentFloor = door.tag[^1]-48;
        timeout = 600;
        moving = false;
        queueSize--;
    }
}
