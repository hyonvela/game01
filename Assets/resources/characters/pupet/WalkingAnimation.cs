using UnityEngine;
using System.Collections;

public class WalkingAnimation : MonoBehaviour
{
    [Header("Targets")]
    public Transform leftTarget;
    public Transform rightTarget;

    [Header("Step Parameters")]
    public float stepThreshold = 1f;          // Расстояние от тела до стопы для начала шага
    public float stepLength = 1f;             // Длина шага в мировых единицах
    public float stepDuration = 0.5f;          // Время шага
    public float stepHeight = 0.3f;            // Высота подъёма ноги
    public float sideOffset = 0.2f;            // Смещение стоп в стороны

    [Header("Ground Detection")]
    public float raycastDistance = 2f;
    public LayerMask groundLayer = ~0;

    private Rigidbody rb;
    private Vector3 leftFootWorldPos;
    private Vector3 rightFootWorldPos;
    private bool leftIsMoving = false;
    private bool rightIsMoving = false;
    private Vector3 lastPosition;
    private Vector3 velocity;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        lastPosition = transform.position;

        // Инициализируем мировые позиции стоп (опускаем на пол)
        leftFootWorldPos = GetGroundPosition(leftTarget.position);
        rightFootWorldPos = GetGroundPosition(rightTarget.position);
    }

    void Update()
    {
        // Вычисляем скорость
        if (rb != null && !rb.isKinematic)
            velocity = rb.linearVelocity;
        else
        {
            velocity = (transform.position - lastPosition) / Time.deltaTime;
            lastPosition = transform.position;
        }

        float speed = velocity.magnitude;

        // Если движемся – управляем шагами
        if (speed > 0.1f)
        {
            Vector3 bodyFlat = new Vector3(transform.position.x, 0, transform.position.z);
            Vector3 leftFlat = new Vector3(leftFootWorldPos.x, 0, leftFootWorldPos.z);
            Vector3 rightFlat = new Vector3(rightFootWorldPos.x, 0, rightFootWorldPos.z);

            float leftDist = Vector3.Distance(bodyFlat, leftFlat);
            float rightDist = Vector3.Distance(bodyFlat, rightFlat);

            bool leftShouldStep = !leftIsMoving && !rightIsMoving && leftDist >= stepThreshold;
            bool rightShouldStep = !rightIsMoving && !leftIsMoving && rightDist >= stepThreshold;

            if (leftShouldStep && rightShouldStep)
            {
                // Шагает та, которая дальше
                if (leftDist >= rightDist)
                    StartStep(true);
                else
                    StartStep(false);
            }
            else if (leftShouldStep)
                StartStep(true);
            else if (rightShouldStep)
                StartStep(false);
        }
        else // Стоим – возвращаем в нейтраль
        {
            Vector3 neutralLeft = GetNeutralFootPosition(true);
            Vector3 neutralRight = GetNeutralFootPosition(false);

            if (!leftIsMoving && Vector3.Distance(leftFootWorldPos, neutralLeft) > 0.1f)
                StartCoroutine(MoveFoot(true, leftFootWorldPos, neutralLeft, stepDuration, true));
            if (!rightIsMoving && Vector3.Distance(rightFootWorldPos, neutralRight) > 0.1f)
                StartCoroutine(MoveFoot(false, rightFootWorldPos, neutralRight, stepDuration, true));
        }
    }

    void LateUpdate()
    {
        // Принудительно устанавливаем мировые позиции
        leftTarget.position = leftFootWorldPos;
        rightTarget.position = rightFootWorldPos;
    }

    Vector3 GetGroundPosition(Vector3 origin)
    {
        RaycastHit hit;
        if (Physics.Raycast(origin + Vector3.up * raycastDistance, Vector3.down, out hit, raycastDistance * 2, groundLayer))
            return hit.point;
        return origin; // fallback
    }

    Vector3 GetNeutralFootPosition(bool isLeft)
    {
        Vector3 offset = transform.right * (isLeft ? -sideOffset : sideOffset);
        Vector3 origin = transform.position + offset;
        return GetGroundPosition(origin);
    }

    void StartStep(bool isLeft)
    {
        Vector3 moveDir = velocity.normalized;
        if (moveDir.magnitude < 0.1f)
            moveDir = transform.forward;

        Vector3 side = transform.right * (isLeft ? -sideOffset : sideOffset);
        Vector3 targetOffset = moveDir * stepLength + side;
        Vector3 targetPos = GetGroundPosition(transform.position + targetOffset);

        StartCoroutine(MoveFoot(isLeft, isLeft ? leftFootWorldPos : rightFootWorldPos, targetPos, stepDuration, false));
    }

    IEnumerator MoveFoot(bool isLeft, Vector3 startPos, Vector3 endPos, float duration, bool isReturn)
    {
        if (isLeft) leftIsMoving = true;
        else rightIsMoving = true;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            
            // Горизонтальная интерполяция
            Vector3 horizontal = Vector3.Lerp(startPos, endPos, t);
            // Вертикальная дуга (при возврате можно без подъёма или с маленьким)
            float vertical = Mathf.Sin(t * Mathf.PI) * (isReturn ? 0.1f : stepHeight);
            Vector3 newPos = horizontal + Vector3.up * vertical;

            if (isLeft)
                leftFootWorldPos = newPos;
            else
                rightFootWorldPos = newPos;

            yield return null;
        }

        if (isLeft)
            leftFootWorldPos = endPos;
        else
            rightFootWorldPos = endPos;

        if (isLeft) leftIsMoving = false;
        else rightIsMoving = false;
    }
}