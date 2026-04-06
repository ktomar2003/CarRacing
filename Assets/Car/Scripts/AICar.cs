using System.Collections.Generic;
using UnityEngine;

public class AICar : Car
{
    public List<Transform> waypoints;
    [SerializeField] private GameObject Container;
    [SerializeField] private GameObject Trailer;
    [SerializeField] private float waypointThreshold = 3f;
    private float maxMotorTorque = 150f;
    private float maxSteerAngle = 35f;
    private float brakeTorque = 700f;
    private float maxSafeSpeed = 15f;
    private int currentWaypoint = 0;
    public bool findNearestWaypointAtStart = true;
    public bool IsStuck { get { return carRb.linearVelocity.magnitude <= 0.5f; } }
    public bool IsMaxSpeed { get { return carRb.linearVelocity.magnitude >= maxSafeSpeed; } }
    private Rigidbody carRb;
    private float stuckCounter;
    private bool isReversing;
    private Rigidbody trailerRb;

    [SerializeField] private float raycastDistance = 12f;
    [SerializeField] private float sideRaycastDistance = 6f;
    [SerializeField] private LayerMask obstacleLayer;
    private float steerAvoidMultiplier = 2.5f;
    private float currentSteerAngle = 0f;
    private float steerSpeed = 4f;

    void Start()
    {
        if (!TryGetComponent<Rigidbody>(out carRb))
            carRb = GetComponentInChildren<Rigidbody>();
        carRb.centerOfMass = new Vector3(0, -0.5f, 0);
    }

    public Transform GetCurrentWaypoint()
    {
        return waypoints[currentWaypoint];
    }

    public List<Transform> GetWaypoints()
    {
        return waypoints;
    }

    void FixedUpdate()
    {
        if (waypoints.Count == 0)
        {
            return;
        }

        bool obstacleDetected = CheckForObstacles();

        if (!obstacleDetected)
        {
            Transform targetWaypoint = MoveToNextPos();
            FindNextWaypoint(targetWaypoint);
        }

        StuckChecker();
        AnimateWheels();
    }

    private bool CheckForObstacles()
    {
        RaycastHit hit;
        
        Vector3 forwardOrigin = transform.position + Vector3.up * 0.5f;
        Vector3 leftOrigin = transform.position + transform.right * -1.5f + Vector3.up * 0.5f;
        Vector3 rightOrigin = transform.position + transform.right * 1.5f + Vector3.up * 0.5f;
        
        if (Physics.Raycast(rightOrigin, transform.forward, out hit, sideRaycastDistance, obstacleLayer))
        {

            SmoothSteering(-maxSteerAngle * steerAvoidMultiplier);
            Accelarate();
            return true;
            
        }
        else if (Physics.Raycast(leftOrigin, transform.forward, out hit, sideRaycastDistance, obstacleLayer))
        {
            
            SmoothSteering(maxSteerAngle * steerAvoidMultiplier);
            Accelarate();
            return true;
        }

        else if (Physics.Raycast(forwardOrigin, transform.forward, out hit, raycastDistance, obstacleLayer))
        {
            AvoidObstacle(hit);
            return true;
        }
        return false;
    }

    private void AvoidObstacle(RaycastHit hit)
    {
        Vector3 obstacleDirection = hit.point - transform.position;
        if (Vector3.Dot(obstacleDirection, transform.right) > 0)
        {
            SmoothSteering(-maxSteerAngle * steerAvoidMultiplier);
        }
        else
        {

            SmoothSteering(maxSteerAngle * steerAvoidMultiplier);
        }
    }

    private void SmoothSteering(float targetSteerAngle)
    {
        currentSteerAngle = Mathf.Lerp(currentSteerAngle, targetSteerAngle, Time.deltaTime * steerSpeed);
        foreach (var wheel in wheels)
        {
            if (wheel.axel == Axel.Front)
            {
                wheel.wheelCollider.steerAngle = currentSteerAngle;
            }
        }
    }

    private Transform MoveToNextPos()
    {
        Transform targetWaypoint = waypoints[currentWaypoint].transform;
        Vector3 localTarget = transform.InverseTransformPoint(targetWaypoint.position);
       
        float targetSteerAngle = Mathf.Atan2(localTarget.x, localTarget.z) * Mathf.Rad2Deg;
        
        SmoothSteering(Mathf.Clamp(targetSteerAngle, -maxSteerAngle, maxSteerAngle));

        if (carRb.linearVelocity.magnitude < maxSafeSpeed) //(!IsMaxSpeed)
        {
            Accelarate();
        }
        else
        {
            ApplyBrake();
        }
        return targetWaypoint;
    }

    private float FindNextWaypoint(Transform targetWaypoint)
    {
        // float distanceToWaypoint = Vector3.Distance(transform.position, targetWaypoint.position);
        // if (distanceToWaypoint < waypointThreshold)
        // {
        //     currentWaypoint = (currentWaypoint + 1) % waypoints.Count;
        // }
        // if (distanceToWaypoint < waypointThreshold / 2)
        // {
        //     if (carRb.linearVelocity.magnitude > 10f)
        //     {
        //         ApplyBrake(2);
        //     }
        // }
        // return distanceToWaypoint;

        float distanceToWaypoint = Vector3.Distance(transform.position, targetWaypoint.position);
        if (distanceToWaypoint < waypointThreshold)
        {
            currentWaypoint = (currentWaypoint + 1) % waypoints.Count;
        }
        return distanceToWaypoint;
    }

    private void ApplyBrake(float brakeMultiply = 1)
    {
        foreach (var wheel in wheels)
        {
            wheel.wheelCollider.motorTorque = 0;
            wheel.wheelCollider.brakeTorque = brakeTorque * brakeMultiply;
        }
    }

    private void Accelarate()
    {
        if (!isReversing)
            foreach (var wheel in wheels)
            {
                if (Axel.Rear == wheel.axel)
                    wheel.wheelCollider.motorTorque = maxMotorTorque;
                wheel.wheelCollider.brakeTorque = 0;
            }
    }

    private void StuckChecker()
    {
        if (IsStuck)
        {
            stuckCounter += Time.deltaTime;
            if (stuckCounter > 3f)
            {
                RespawnCar();
                stuckCounter = 0f;
            }
        }
        else
        {
            stuckCounter = 0f;
        }
    }


    internal void RespawnCar()
    {
        // Vector3 targetPosition = waypoints[(waypoints.Count + currentWaypoint - 1) % waypoints.Count].transform.position;
        // Vector3 safePosition = FindSafePosition(targetPosition);

        // if (Trailer != null)
        // {
        //     trailerRb = Trailer.GetComponent<Rigidbody>();
        //     trailerRb.linearVelocity = Vector3.zero;
        //     trailerRb.angularVelocity = Vector3.zero;

        //     carRb.linearVelocity = Vector3.zero;
        //     carRb.angularVelocity = Vector3.zero;

        //     transform.position = safePosition;
        //     transform.LookAt(waypoints[currentWaypoint].transform.position);
        // }
        // else
        // {
        //     carRb.linearVelocity = Vector3.zero;
        //     carRb.angularVelocity = Vector3.zero;

        //     transform.position = safePosition;
        //     transform.LookAt(waypoints[currentWaypoint].transform.position);
        // }

        // Find the last waypoint (wrap around if needed)
        int lastWaypointIndex = (currentWaypoint - 1 + waypoints.Count) % waypoints.Count;
        Transform lastWaypoint = waypoints[lastWaypointIndex];

        // Reset the car's position, rotation, and velocity
        if (Trailer != null)
        {
            trailerRb = Trailer.GetComponent<Rigidbody>();
            trailerRb.linearVelocity = Vector3.zero;
            trailerRb.angularVelocity = Vector3.zero;
        }

        carRb.linearVelocity = Vector3.zero;
        carRb.angularVelocity = Vector3.zero;

        transform.position = lastWaypoint.position;
        transform.rotation = Quaternion.LookRotation(lastWaypoint.forward);
    }

    private Vector3 FindSafePosition(Vector3 targetPosition)
    {
        float checkRadius = 5f;
        int maxAttempts = 10;
        int attempt = 0;

        while (attempt < maxAttempts)
        {
            Collider[] colliders = Physics.OverlapSphere(targetPosition, checkRadius);
            bool positionOccupied = false;

            if (!positionOccupied)
            {
                return targetPosition;
            }

            targetPosition += new Vector3(0f, 0f, -5f);
            attempt++;
        }
        return targetPosition;
    }
}
