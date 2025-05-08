using UnityEngine;

public class AnimalBehavior : MonoBehaviour
{
    public AnimalType type;
    public AnimalStats stats;
    public AnimalState currentState = AnimalState.Idle;

    private int restHoursLeft = 0;

    void OnEnable()
    {
        TimeController.OnHourPassed += Tick;
    }

    void OnDisable()
    {
        TimeController.OnHourPassed -= Tick;
    }

    void Tick()
    {
        if (currentState == AnimalState.Dead) return;

        stats.age += 1f;
        stats.hunger += stats.hungerRate;
        stats.thirst += stats.thirstRate;

        if (stats.hunger >= 100f || stats.thirst >= 100f)
        {
            currentState = AnimalState.Dead;
            Debug.Log($"{name} meghalt éhségtől vagy szomjúságtól.");
            return;
        }

        switch (currentState)
        {
            case AnimalState.Idle:
                if (stats.IsHungry)
                {
                    currentState = AnimalState.SeekingFood;
                }
                else if (stats.IsThirsty)
                {
                    currentState = AnimalState.SeekingWater;
                }
                else
                {
                    Debug.Log($"{name} nyugodtan sétálgat.");
                }
                break;

            case AnimalState.SeekingFood:
                Eat();
                break;

            case AnimalState.SeekingWater:
                Drink();
                break;

            case AnimalState.Resting:
                restHoursLeft--;
                Debug.Log($"{name} pihen ({restHoursLeft} óra maradt).");
                if (restHoursLeft <= 0)
                {
                    currentState = AnimalState.Idle;
                }
                break;
        }
    }

    void Eat()
    {
        stats.hunger = 0f;
        currentState = AnimalState.Resting;
        restHoursLeft = 3;
        Debug.Log($"{name} evett, most pihen.");
    }

    void Drink()
    {
        stats.thirst = 0f;
        currentState = AnimalState.Idle;
        Debug.Log($"{name} ivott, most nyugodtan visszatér.");
    }
    void Awake()
    {
        stats = new AnimalStats(); // minden állat külön példányt kap
    }
}
