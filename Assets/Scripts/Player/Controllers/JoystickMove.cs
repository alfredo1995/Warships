using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JoystickMove : MonoBehaviour
{
    Touch touchJoystic;
    Vector2 startPositionTouch;
    RectTransform centerJoystick;
    CanvasGroup alphaController;

    [Header("Configurations Joystic")]
    public float reguleDistance = 150;

    [Space(10)]

    [Header("Keyboard Controls")]
    public bool enableKeyboard = true;

    [Space(10)]

    [Header("Components Player")]
    Rigidbody2D rbPlayer;
    AttributesBase attributes;

    void Start()
    {
        Initialize();
    }

    public void Initialize()
    {
        touchJoystic = new Touch { fingerId = -1 };

        centerJoystick = gameObject.transform.GetChild(0).GetComponent<RectTransform>();

        startPositionTouch = centerJoystick.position;

        alphaController = gameObject.GetComponent<CanvasGroup>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        rbPlayer = player.GetComponent<Rigidbody2D>();
        attributes = player.GetComponent<AttributesBase>();
    }

    void Update()
    {
        if (rbPlayer == null)
            return;

        bool keyboardActive = false;

        if (enableKeyboard)
        {
            keyboardActive = HandleKeyboardInput();
        }

        if (Input.touchCount > 0)
        {
            HandleTouchInput();
        }

        if (alphaController.alpha > 0 && touchJoystic.fingerId == -1 && !keyboardActive)
        {
            centerJoystick.position = Vector2.MoveTowards(centerJoystick.position, startPositionTouch, 10);
            alphaController.alpha -= Time.deltaTime;
        }
    }

    bool HandleKeyboardInput()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.W))
            vertical += 1f;
        if (Input.GetKey(KeyCode.S))
            vertical -= 1f;
        if (Input.GetKey(KeyCode.A))
            horizontal -= 1f;
        if (Input.GetKey(KeyCode.D))
            horizontal += 1f;

        if (horizontal != 0 || vertical != 0)
        {
            if (alphaController.alpha < 1)
            {
                alphaController.alpha = 1;
            }

            Vector2 direction = new Vector2(horizontal, vertical).normalized;

            Vector2 joystickPosition = startPositionTouch + direction * reguleDistance;
            centerJoystick.position = joystickPosition;

            float sensitivy = direction.magnitude;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            rbPlayer.transform.rotation = Quaternion.Slerp(rbPlayer.transform.rotation, Quaternion.Euler(0, 0, angle), attributes.speedRotation * sensitivy * Time.deltaTime);

            rbPlayer.AddForce(rbPlayer.transform.right * attributes.speed * Time.deltaTime * 100, ForceMode2D.Force);

            return true;
        }

        return false;
    }

    void HandleTouchInput()
    {
        for (int numberTouch = 0; numberTouch < Input.touchCount; numberTouch++)
        {
            if (touchJoystic.fingerId == -1)
            {
                if (Input.GetTouch(numberTouch).position.x < Screen.width / 2 && Input.GetTouch(numberTouch).position.y < Screen.height / 2)
                {
                    touchJoystic = Input.GetTouch(numberTouch);

                    alphaController.alpha = 1;
                    startPositionTouch = touchJoystic.position;
                    transform.position = touchJoystic.position;
                }
            }
            else
            {
                if (Input.GetTouch(numberTouch).fingerId == touchJoystic.fingerId)
                {
                    touchJoystic = Input.GetTouch(numberTouch);
                }
            }
        }

        if (touchJoystic.fingerId != -1)
        {
            if (touchJoystic.phase == TouchPhase.Canceled || touchJoystic.phase == TouchPhase.Ended)
            {
                touchJoystic = new Touch { fingerId = -1 };
            }
            else
            {
                Vector2 direction = touchJoystic.position - startPositionTouch;
                centerJoystick.position = startPositionTouch + Vector2.ClampMagnitude(direction, reguleDistance);

                Vector2 distanceMoveJoystick = (Vector2)centerJoystick.position - (Vector2)gameObject.transform.position;

                Vector2 directionJoystick = new Vector2(distanceMoveJoystick.x / reguleDistance, distanceMoveJoystick.y / reguleDistance);

                float sensitivyJoystick = distanceMoveJoystick.magnitude / reguleDistance;

                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                rbPlayer.transform.rotation = Quaternion.Slerp(rbPlayer.transform.rotation, Quaternion.Euler(0, 0, angle), attributes.speedRotation * sensitivyJoystick * Time.deltaTime);

                rbPlayer.AddForce(rbPlayer.transform.right * attributes.speed * Time.deltaTime * 100, ForceMode2D.Force);
            }
        }
    }

}