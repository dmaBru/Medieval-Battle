using UnityEngine;

public class Unit : MonoBehaviour
{
    public enum UnitState
    {
        Idle,
        Moving
    };

    bool isSelected = false;
    SpriteRenderer spriteRenderer;
    Color normalColor;
    public Color selectedColor;

    public Regiment myRegiment = null;

    public float currentSpeed;
    public float acceleration = 3f;
    public float deceleration = 3f;
    public float slowingRadius = 1f;
    public float targetSpeed;
    public float maxSpeed = 6f;
    public float maxAngleToMove = 90f;

    public UnitState currentState = UnitState.Idle;
    Rigidbody2D rb;
    Vector2 targetPos;
    Vector2 direction;
    public float rotationSpeed = 60f;


    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        normalColor = spriteRenderer.color;
        rb = GetComponent<Rigidbody2D>();
    }

    public void Select()
    {
        isSelected = true;
        spriteRenderer.color = selectedColor;
    }

    public void Diselect()
    {
        isSelected = false;
        spriteRenderer.color = normalColor;
    }

    public void MoveTo(Vector2 target)
    {
        targetPos = target;
        currentState = UnitState.Moving;
    }

    public void FixedUpdate()
    {
        if(currentState == UnitState.Idle)
        {
            rb.linearVelocity = Vector2.zero;
        }
        if(currentState == UnitState.Moving)
        {
            Vector2 tempDir = targetPos - rb.position;
            float distance = tempDir.magnitude;

            if (myRegiment != null)
            {
                targetSpeed = myRegiment.regimentCurrentSpeed;
            }
            else
            {
                if (distance > slowingRadius)
                {
                    targetSpeed = maxSpeed;
                }
                else
                {
                    targetSpeed = maxSpeed * (distance / slowingRadius);
                }
            }

            if (currentSpeed < targetSpeed)
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.fixedDeltaTime);
            }
            else
            {
                currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, deceleration * Time.fixedDeltaTime);
            }

            direction = tempDir.normalized;

            if(distance < 0.05f)
            {
                rb.linearVelocity = Vector2.zero;
                currentState = UnitState.Idle;
            }
            else
            {
                float rotationAngle = (Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg) - 90f;
                float rotation = Mathf.MoveTowardsAngle(rb.rotation, rotationAngle, rotationSpeed * Time.fixedDeltaTime);

                float angleDif = Mathf.Abs(Mathf.DeltaAngle(rb.rotation, rotationAngle));

                float angleCoef = 1 - angleDif / maxAngleToMove;
                angleCoef = Mathf.Clamp(angleCoef, 0, 1);

                if(myRegiment != null)
                {
                    angleCoef = 1f;
                }
                rb.MoveRotation(rotation);

                rb.linearVelocity = transform.up * currentSpeed * angleCoef;

            }
        }
    }
}
