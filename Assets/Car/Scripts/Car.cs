using System.Collections.Generic;
using UnityEngine;

public class Car: MonoBehaviour
{
    public enum Axel
    {
        Front,
        Rear,
        Free
        
    }
    [System.Serializable]
    public struct Wheel
    {
        public GameObject wheelModel;
        public WheelCollider wheelCollider;
        public GameObject wheelEffects;
        public Axel axel;
    }
    public List<Wheel> wheels = new List<Wheel>();
    
     protected void AnimateWheels()
    {
        foreach (var wheel in wheels)
        {
            Quaternion rot;
            Vector3 pos;
            wheel.wheelCollider.GetWorldPose(out pos, out rot);
            wheel.wheelModel.transform.position = pos;
            wheel.wheelModel.transform.rotation = rot;
        }
    }
}
