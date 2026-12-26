using UnityEngine;
using UnityEngine.UI;

public class GardenGame : MonoBehaviour
{
    public Battle battle;
    public Camera fieldCamera;
    public GameObject hud;
    public Text healthLabel;
    public Text waveLabel;
    public Text scoreLabel;

    public GameObject menu;
    public Text title;
    public Text message;
    public Button playButton;
    public Text playLabel;
    public GameObject upgrades;
    public GameObject illustration;
    public Button healButton;

    const int WaveCount = 5;
    const int MaxHealth = 5;
    int health;
    int wave;
    int score;
    float timeLeft;
    bool playing;
    bool paused;

    void Start()
    {
        Application.targetFrameRate = 60;

        ShowMenu("Боевая морковь", "Продержись 5 волн на грядке!\nЛевый джойстик — движение.\nОтклони правый, чтобы стрелять.", "Играть");
    }

    void ShowMenu(string heading, string info, string action)
    {
        playing = false;
        hud.SetActive(false);
        menu.SetActive(true);
        title.text = heading;
        message.text = info;
        playLabel.text = action;
        playButton.gameObject.SetActive(action != "");
        upgrades.SetActive(action == "");
        illustration.SetActive(action != "");
        message.rectTransform.anchoredPosition = new Vector2(0, action == "" ? 63 : -44);
    }

    public void Play()
    {
        if (paused)
        {
            paused = false;
            BeginPlay();
            return;
        }

        battle.Clear();
        health = MaxHealth;
        wave = 0;
        score = 0;
        battle.damage = 1;
        battle.shotInterval = 0.2f;
        battle.player.speed = 4.2f;
        battle.seedCount = 1;
        battle.piercing = 0;
        NextWave();
    }

    public void IncreaseDamage()
    {
        battle.damage++;
        NextWave();
    }

    public void ShootFaster()
    {
        battle.shotInterval *= 0.75f;
        NextWave();
    }

    public void Heal()
    {
        health = MaxHealth;
        NextWave();
    }

    public void AddSeed()
    {
        battle.seedCount++;
        NextWave();
    }

    public void Pierce()
    {
        battle.piercing++;
        NextWave();
    }

    public void RunFaster()
    {
        battle.player.speed *= 1.2f;
        NextWave();
    }

    void NextWave()
    {
        wave++;
        timeLeft = 20 + wave * 2;
        battle.player.ResetPosition();
        BeginPlay();
    }

    void BeginPlay()
    {
        playing = true;
        menu.SetActive(false);
        hud.SetActive(true);
        UpdateHud();
    }

    void UpdateHud()
    {
        healthLabel.text = health + " / " + MaxHealth;
        waveLabel.text = $"Волна {wave}/{WaveCount}    {Mathf.CeilToInt(timeLeft)} с";
        scoreLabel.text = "Счёт  " + score;
    }

    public void Pause()
    {
        if (!playing)
            return;

        paused = true;
        ShowMenu("Пауза", $"Волна {wave} из {WaveCount}\nОсталось {Mathf.CeilToInt(timeLeft)} с\nСчёт  {score}", "Продолжить");
    }

    void OnApplicationPause(bool suspended)
    {
        if (suspended)
            Pause();
    }

    void LateUpdate()
    {
        float height = Mathf.Max(4.5f, 8f / fieldCamera.aspect);
        fieldCamera.orthographicSize = height;
        float limitX = Mathf.Max(0, 18.5f - height * fieldCamera.aspect);
        float limitY = Mathf.Max(0, 10f - height);
        Vector3 position = battle.player.transform.position;
        position.x = Mathf.Clamp(position.x, -limitX, limitX);
        position.y = Mathf.Clamp(position.y, -limitY, limitY);
        position.z = fieldCamera.transform.position.z;
        fieldCamera.transform.position = position;
    }

    void Update()
    {
        if (!playing)
            return;

        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        battle.player.Move(dt);
        bool hurt = battle.MoveFarmers(wave, dt);
        if (hurt)
            health--;

        if (health <= 0)
        {
            ShowMenu("Поймали!", $"Фермеры собрали урожай.\nВолна {wave} из {WaveCount}\nСчёт  {score}", "Ещё раз");
            return;
        }

        battle.Shoot(battle.player.ShotDirection(fieldCamera), dt);
        int kills = battle.MoveSeeds(dt);
        score += kills;
        int previousSecond = Mathf.CeilToInt(timeLeft);
        timeLeft -= dt;
        if (hurt || kills > 0 || previousSecond != Mathf.CeilToInt(timeLeft))
            UpdateHud();

        if (timeLeft > 0)
            return;

        battle.Clear();
        if (wave == WaveCount)
        {
            ShowMenu("Победа!", $"Морковка спаслась!\nПройдено волн  {wave}\nСчёт  {score}", "Ещё раз");
            return;
        }

        healButton.interactable = health < MaxHealth;
        ShowMenu($"Волна {wave} пройдена", $"Здоровье {health}/{MaxHealth}    Урон {battle.damage}    Семян в залпе {battle.seedCount}\nВыбери улучшение", "");
    }
}
