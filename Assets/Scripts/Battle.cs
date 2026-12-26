using System.Collections.Generic;
using UnityEngine;

public class Battle : MonoBehaviour
{
    public static readonly Bounds Field = new Bounds(Vector3.zero, new Vector3(30, 13, 0));

    public Carrot player;
    public Farmer farmerPrefab;
    public Transform seedPrefab;
    public int damage;
    public float shotInterval;
    public int seedCount;
    public int piercing;

    readonly List<Farmer> farmers = new List<Farmer>();
    readonly List<Seed> seeds = new List<Seed>();
    float spawnTime;
    float shotTime;

    public void Clear()
    {
        foreach (var farmer in farmers)
            Destroy(farmer.gameObject);
        foreach (var seed in seeds)
            Destroy(seed.gameObject);

        farmers.Clear();
        seeds.Clear();
        spawnTime = 0;
        shotTime = 0;
    }

    void Spawn(int wave)
    {
        // Появление вокруг героя, даже когда он далеко от забора.
        Vector3 offset = Quaternion.Euler(0, 0, Random.Range(0f, 360f)) * Vector3.right * Random.Range(7f, 10f);
        Vector3 point = player.transform.position + offset;
        if (Mathf.Abs(point.x) > Field.extents.x)
            point.x -= 2 * offset.x;
        if (Mathf.Abs(point.y) > Field.extents.y)
            point.y -= 2 * offset.y;
        point = Field.ClosestPoint(point);

        Farmer farmer = Instantiate(farmerPrefab, point, Quaternion.identity);
        farmer.Setup(wave);
        farmers.Add(farmer);
    }

    public bool MoveFarmers(int wave, float dt)
    {
        spawnTime -= dt;
        if (spawnTime <= 0 && farmers.Count < 65)
        {
            Spawn(wave);
            spawnTime = 0.57f - wave * 0.07f;
        }

        bool hurt = false;
        Vector2 target = player.transform.position;
        for (int i = 0; i < farmers.Count; i++)
        {
            Farmer farmer = farmers[i];
            farmer.Chase(target, dt);

            // Раздвигаем соседей, чтобы они не сливались в одну картинку.
            for (int j = 0; j < i; j++)
            {
                Transform other = farmers[j].transform;
                Vector3 gap = farmer.transform.position - other.position;
                if (gap.sqrMagnitude < 0.64f)
                {
                    Vector3 push = gap.normalized * ((0.8f - gap.magnitude) * 0.5f);
                    farmer.transform.position += push;
                    other.position -= push;
                }
            }

            farmer.transform.position = Field.ClosestPoint(farmer.transform.position);
            if (Vector2.Distance(farmer.transform.position, target) < 0.68f && player.TakeHit())
                hurt = true;
        }
        return hurt;
    }

    public void Shoot(Vector2 direction, float dt)
    {
        shotTime -= dt;
        if (direction == Vector2.zero)
            return;

        player.Aim(direction);
        if (shotTime > 0)
            return;

        for (int i = 0; i < seedCount; i++)
        {
            float angle = (i - (seedCount - 1) * 0.5f) * 9f;
            Transform shot = Instantiate(seedPrefab, player.transform.position, Quaternion.identity);
            shot.right = Quaternion.Euler(0, 0, angle) * direction;
            seeds.Add(shot.GetComponent<Seed>());
        }
        shotTime = shotInterval;
    }

    public int MoveSeeds(float dt)
    {
        int kills = 0;
        for (int i = seeds.Count - 1; i >= 0; i--)
        {
            Seed seed = seeds[i];
            Transform shot = seed.transform;
            shot.position += shot.right * (14f * dt);
            if (Mathf.Abs(shot.position.x) > 16f || Mathf.Abs(shot.position.y) > 7.5f)
            {
                RemoveSeed(i);
                continue;
            }

            for (int j = farmers.Count - 1; j >= 0; j--)
            {
                Farmer farmer = farmers[j];
                if ((farmer.transform.position - shot.position).sqrMagnitude > 0.3f || seed.hits.Contains(farmer))
                    continue;

                seed.hits.Add(farmer);
                farmer.Hit(damage, shot.right);
                if (farmer.Health <= 0)
                {
                    Destroy(farmer.gameObject);
                    farmers.RemoveAt(j);
                    kills++;
                }
                if (seed.hits.Count > piercing)
                {
                    RemoveSeed(i);
                    break;
                }
            }
        }
        return kills;
    }

    void RemoveSeed(int index)
    {
        Destroy(seeds[index].gameObject);
        seeds.RemoveAt(index);
    }
}
