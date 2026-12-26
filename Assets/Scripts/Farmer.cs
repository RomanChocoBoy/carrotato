using UnityEngine;

public class Farmer : MonoBehaviour
{
    public SpriteRenderer body;
    public Sprite farmWoman;
    public Sprite farmKid;
    public int Health { get; private set; }

    float speed;
    float flashTime;
    float step;

    public void Setup(int wave)
    {
        Health = 2 + wave / 3;
        speed = Random.Range(1.05f, 1.45f) + 0.18f * wave;
        step = Random.Range(0f, 6f);

        // На префабе по умолчанию стоит спрайт фермера.
        int variant = Random.Range(0, 3);
        if (variant == 1)
        {
            body.sprite = farmWoman;
        }
        else if (variant == 2)
        {
            body.sprite = farmKid;
            speed *= 1.5f;
            Health--;
        }
    }

    public void Chase(Vector2 target, float dt)
    {
        Vector2 direction = target - (Vector2)transform.position;
        body.flipX = direction.x < 0;
        transform.position += (Vector3)direction.normalized * speed * dt;
        step += dt * speed * 5;
        transform.rotation = Quaternion.Euler(0, 0, Mathf.Sin(step) * 6f);
        flashTime -= dt;
        body.color = flashTime > 0 ? new Color(1, 0.4f, 0.4f) : Color.white;
    }

    public void Hit(int damage, Vector2 direction)
    {
        Health -= damage;
        flashTime = 0.12f;
        transform.position += (Vector3)direction * 0.2f;
    }
}
