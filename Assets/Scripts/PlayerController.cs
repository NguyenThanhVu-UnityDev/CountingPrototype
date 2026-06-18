using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] InputAction moveAction;
    [SerializeField] float moveSpeed = 10f;

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        Vector2 moveInput = moveAction.ReadValue<Vector2>();
        Debug.Log(moveInput);
        float horizontalInput = Mathf.Clamp(moveInput.x, -1f, 1f);

        transform.Translate(Vector3.right * horizontalInput * moveSpeed * Time.deltaTime);
    }
}
