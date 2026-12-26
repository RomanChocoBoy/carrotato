using UnityEngine;
using UnityEngine.InputSystem;

public class Carrot : MonoBehaviour
{
    public SpriteRenderer body;
    public SpriteRenderer gun;
    public GardenStick moveStick;
    public GardenStick aimStick;
    public float speed;

    float invulnerableTime;

    public void ResetPosition()
    {
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
        body.color = Color.white;
        invulnerableTime = 0;
        Aim(Vector2.right);
    }

    Vector2 ReadDirection()
    {
        if (moveStick.Direction != Vector2.zero)
            return moveStick.Direction;

        var keyboard = Keyboard.current;
        if (keyboard == null)
            return Vector2.zero;

        Vector2 input = Vector2.zero;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) input.x--;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) input.x++;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) input.y--;
        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) input.y++;
        return input.normalized;
    }

    public void Move(float dt)
    {
        Vector2 direction = ReadDirection();
        transform.position = Battle.Field.ClosestPoint(transform.position + (Vector3)direction * speed * dt);
        transform.rotation = Quaternion.Euler(0, 0, -direction.x * 8);

        invulnerableTime -= dt;
        body.color = invulnerableTime > 0 && Mathf.Repeat(invulnerableTime, 0.2f) < 0.1f
            ? new Color(1, 0.4f, 0.4f) : Color.white;
    }

    public bool TakeHit()
    {
        if (invulnerableTime > 0)
            return false;

        invulnerableTime = 0.9f;
        return true;
    }

    public Vector2 ShotDirection(Camera fieldCamera)
    {
        var mouse = Mouse.current;
        if (mouse != null && mouse.rightButton.isPressed)
        {
            Vector2 target = fieldCamera.ScreenToWorldPoint(mouse.position.ReadValue());
            return (target - (Vector2)transform.position).normalized;
        }
        return aimStick.Direction.normalized;
    }

    public void Aim(Vector2 direction)
    {
        body.flipX = direction.x < 0;
        gun.flipY = body.flipX;
        gun.transform.position = transform.position + (Vector3)direction * 0.52f;
        gun.transform.right = direction;
    }
}
