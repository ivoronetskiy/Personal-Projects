using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class Delivery : MonoBehaviour
{
    [SerializeField, Min(0f)] float packageDestroyDelay = 1f;

    ParticleSystem packageParticles;
    bool hasPackage;

    void Awake()
    {
        packageParticles = GetComponent<ParticleSystem>();
        packageParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!hasPackage && other.CompareTag("Package"))
        {
            hasPackage = true;
            packageParticles.Play();
            Debug.Log("Picked up package", this);
            Consume(other, packageDestroyDelay);
        }
        else if (hasPackage && other.CompareTag("Customer"))
        {
            hasPackage = false;
            packageParticles.Stop();
            Debug.Log("Delivered Package", this);
            Consume(other, 0f);
        }
    }

    static void Consume(Collider2D other, float delay)
    {
        other.enabled = false;
        Destroy(other.gameObject, delay);
    }
}
