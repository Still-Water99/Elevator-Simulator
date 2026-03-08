using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ElevatorScript : MonoBehaviour
{
    public int numberOfElevators;
    ElevatorControl targetElevator;
    private List<ElevatorControl> elevators = new List<ElevatorControl>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject[] Elevators = GameObject.FindGameObjectsWithTag("elevators");
        elevators.Clear();
        for (int i = 0; i < Elevators.Length; i++)
        {
            elevators.Add(Elevators[i].GetComponent<ElevatorControl>()); // caching all the elevators present
        }
        numberOfElevators = elevators.Count;
    }
    public void BringToFloor(int floor)
    {
        ElevatorControl closestElevator = null;
        List<ElevatorControl> availableElevators = new List<ElevatorControl>(); // all the elevators that could possibly travel to that floor
        for (int i = 0; i < numberOfElevators; i++)
        {
            if (floor > elevators[i].maxFloors) //elevator can't travel to floor
            {
                continue;
            }
            if(elevators[i].nextFloor.Contains(floor)) // If an elevator is already in a travel queue to that floor, then the elevator call is irrelevant
            {
                return;
            }
            availableElevators.Add(elevators[i]);
        }
        availableElevators.Sort((a, b) => Mathf.Abs(floor - a.currentFloor).CompareTo(Mathf.Abs(floor - b.currentFloor)));
        availableElevators.Sort((a, b) => a.queueSize.CompareTo(b.queueSize));
        closestElevator=availableElevators[0]; // closestElevator that is closest and has the lowest traffic (lowest traffic/ Availability takes higher precedence)
        GameObject door = closestElevator.FindDoorWithTag("Floor" + floor.ToString()); // find the door connected to the closestElevator
        closestElevator.CallElevator(door); // put the door in the travel queue for that elevator 
    }
    // Update is called once per frame
}
