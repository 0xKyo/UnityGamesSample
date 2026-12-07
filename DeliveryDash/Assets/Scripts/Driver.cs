using UnityEngine;
using UnityEngine.InputSystem;

public class Driver : MonoBehaviour
{
    [SerializeField] float moveSpeed = 10f;
    [SerializeField] float steerSpeed = 200f;
    
    // Update is called once per frame
    void Update()
    {
        float steer = 0f;
        float move = 0f;

        // Up
        if (Keyboard.current.wKey.isPressed)
        {
            Debug.Log("W key is pressed");
            move = -1f;
        }

        // Down
        if (Keyboard.current.sKey.isPressed)
        {
            Debug.Log("S key is pressed");
            move = 1f;
        }

        // Left
        if (Keyboard.current.aKey.isPressed)
        {
            Debug.Log("A key is pressed");
            steer = 1f;
        }

        // Right
        if (Keyboard.current.dKey.isPressed)
        {
            Debug.Log("D key is pressed");
            steer = -1f;
        }

        transform.Rotate(0, 0, steerSpeed * steer * Time.deltaTime);
        transform.Translate(0, moveSpeed * move * Time.deltaTime, 0);
    }
}
