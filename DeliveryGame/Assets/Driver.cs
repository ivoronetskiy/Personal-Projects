using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

[RequireComponent(typeof(Rigidbody2D))]
public class Driver : MonoBehaviour
{
    [FormerlySerializedAs("moveSpeed")]
    [SerializeField] float regularSpeed = 5f;
    [SerializeField] float boostSpeed = 10f;
    [SerializeField] float steerSpeed = 200f;
    [SerializeField] TMP_Text boostText = null;

    Rigidbody2D body;
    float currentSpeed;
    float moveInput;
    float steerInput;

    void Awake()
    {
        body = GetComponent<Rigidbody2D>();
        SetBoost(false);
    }

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        moveInput = keyboard == null ? 0f : ReadAxis(keyboard.wKey.isPressed, keyboard.sKey.isPressed);
        steerInput = keyboard == null ? 0f : ReadAxis(keyboard.aKey.isPressed, keyboard.dKey.isPressed);
    }

    void FixedUpdate()
    {
        float angle = body.rotation * Mathf.Deg2Rad;
        Vector2 forward = new Vector2(-Mathf.Sin(angle), Mathf.Cos(angle));
        body.linearVelocity = forward * (moveInput * currentSpeed);
        body.MoveRotation(body.rotation + steerInput * steerSpeed * Time.fixedDeltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Boost"))
        {
            other.enabled = false;
            SetBoost(true);
            Destroy(other.gameObject);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("WorldCollision"))
        {
            SetBoost(false);
        }
    }

    void SetBoost(bool active)
    {
        currentSpeed = active ? boostSpeed : regularSpeed;
        if (boostText != null)
        {
            boostText.gameObject.SetActive(active);
        }
    }

    static float ReadAxis(bool positive, bool negative)
    {
        if (positive)
        {
            return 1f;
        }

        return negative ? -1f : 0f;
    }
}
