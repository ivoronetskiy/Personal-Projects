using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(ParticleSystem))]
public sealed class VehicleExhaust : MonoBehaviour
{
    [SerializeField, Min(0f)] float minimumSpeed = 0.2f;

    ParticleSystem exhaust;
    Rigidbody2D vehicle;
    Vector2 previousPosition;

    void Awake()
    {
        exhaust = GetComponent<ParticleSystem>();
        vehicle = GetComponentInParent<Rigidbody2D>();
    }

    void OnEnable()
    {
        if (vehicle == null)
        {
            return;
        }

        previousPosition = vehicle.transform.position;
        SetEmission(false);
        exhaust.Play(false);
    }

    void LateUpdate()
    {
        if (vehicle == null)
        {
            return;
        }

        // Measure the car body, since the tailpipe itself moves during a turn on the spot.
        Vector2 position = vehicle.transform.position;
        float minimumDistance = minimumSpeed * Time.deltaTime;
        bool moving = (position - previousPosition).sqrMagnitude > minimumDistance * minimumDistance;

        previousPosition = position;
        SetEmission(moving);
    }

    void OnDisable()
    {
        exhaust.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    void SetEmission(bool enabled)
    {
        ParticleSystem.EmissionModule emission = exhaust.emission;
        emission.enabled = enabled;
    }
}
