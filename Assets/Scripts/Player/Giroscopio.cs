using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Giroscopio : MonoBehaviour
{
    private bool gyroEnabled;
    private Gyroscope gyro;
    private Quaternion rot;

    void Start()
    {
        rot = new Quaternion(0, 0, 1, 0);
        gyroEnabled = EnableGyro();
    }

    private bool EnableGyro()
    {
        if (SystemInfo.supportsGyroscope)
        {
            gyro = Input.gyro;
            gyro.enabled = true;
            return true;
        }
        return false;
    }

    private void Update()
    {
        if (gyroEnabled)
            transform.localRotation = gyro.attitude * rot;
        else
            transform.localEulerAngles = new Vector3(0, -90f, 0);
    }
}
