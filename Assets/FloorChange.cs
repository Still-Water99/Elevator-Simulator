using UnityEngine;

public class FloorChange : MonoBehaviour
{
    public int floorNumber;
    public ElevatorScript manage;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        floorNumber = gameObject.name[^1]; // the floor number that the button corresponds to
        floorNumber = floorNumber - 48;
    }
    public void PressButton()
    {
        manage.BringToFloor(floorNumber); // call any elevator to that floor when the button is clicked 
    }
    
}
