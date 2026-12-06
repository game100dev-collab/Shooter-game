using Unity.VisualScripting;
using UnityEngine;

[CreateAssetMenu(fileName = "New Car Mission", menuName = "Mission/Car delivery Mission")]
public class Mission_CarDelivery : Mission
{
    private bool carWasDelivered;

    public override void StartMission()
    {
        carWasDelivered = false;
        MissionObject_CarDeliver.OnCarDelivery += CarDeliveryCompleted;

        Car[] cars = FindObjectsByType<Car>(FindObjectsSortMode.None);

        foreach (Car car in cars)
        {
            car.AddComponent<MissionObject_CarDeliver>();
        }
    }

    public override bool MissionCompleted()
    {
        return carWasDelivered;
    }

    private void CarDeliveryCompleted()
    {
        carWasDelivered = true;
        MissionObject_CarDeliver.OnCarDelivery -= CarDeliveryCompleted;
    }

}
