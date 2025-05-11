using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AnimalBehavior : MonoBehaviour
{
    public AnimalType type;
    public AnimalStats stats;
    public AnimalState currentState = AnimalState.Idle;

    private int restHoursLeft = 0;

    private Vector3 moveTo = Vector3.zero;
    private float speed = 2f;
    public float baseSpeed = 2f;
    public float huntSpeed = 4f;

    private readonly HashSet<Vector3> foodDiscovered = new();
    private readonly HashSet<Vector3> waterDiscovered = new();
    private Transform huntTarget = null;

    void OnEnable()
    {
        TimeController.OnHourPassed += Tick;
    }

    void OnDisable()
    {
        TimeController.OnHourPassed -= Tick;
    }

    void Awake()
    {
        stats = new AnimalStats(); // minden állat külön példányt kap
        ChooseRandomDestination();
    }

    void Update()
    {
        if (currentState == AnimalState.SeekingFood && huntTarget != null)
        {
            moveTo = huntTarget.position;
        }

        if (Vector3.Distance(transform.position, moveTo) > 0.1f)
        {
            transform.LookAt(moveTo);
            transform.position = Vector3.MoveTowards(
                transform.position,
                moveTo,
                speed * (float)TimeController.Instance.currentSpeed * Time.deltaTime
            );
        }
        else if (currentState == AnimalState.Idle)
        {
            ChooseRandomDestination();
        }

        Collider[] colliders = Physics.OverlapSphere(transform.position, 10f);
        huntTarget = null;
        speed = baseSpeed;

        foreach (var coll in colliders)
        {
            if (type == AnimalType.Herbivore && coll.gameObject.CompareTag("plant"))
            {
                foodDiscovered.Add(coll.transform.position);
            }

            if (coll.gameObject.CompareTag("water"))
            {
                waterDiscovered.Add(coll.transform.position);
            }
        }

        if (type == AnimalType.Carnivore && currentState == AnimalState.SeekingFood)
        {
            colliders = Physics.OverlapSphere(transform.position, 25f);

            foreach (var coll in colliders)
            {
                if (coll.gameObject.CompareTag("herbivore"))
                {
                    huntTarget = coll.transform;
                    speed = huntSpeed;
                }
            }
        }

        colliders = Physics.OverlapSphere(transform.position, 1.5f);

        foreach (var coll in colliders)
        {
            if (type == AnimalType.Herbivore && coll.gameObject.CompareTag("plant") && currentState == AnimalState.SeekingFood)
            {
                Eat();
            }

            if (type == AnimalType.Carnivore && coll.gameObject.CompareTag("herbivore") && currentState == AnimalState.SeekingFood)
            {
                Destroy(coll.gameObject, 0.5f / (float)TimeController.Instance.currentSpeed);
                Eat();
            }



            if (coll.gameObject.CompareTag("water") && currentState == AnimalState.SeekingWater)
            {
                Drink();
            }
        }
    }

    void Tick()
    {
        if (currentState == AnimalState.Dead)
        {
            Destroy(gameObject);
            return;
        }

        stats.age += 1f;
        stats.hunger += stats.hungerRate;
        stats.thirst += stats.thirstRate;

        if (stats.hunger >= 100f || stats.thirst >= 100f)
        {
            currentState = AnimalState.Dead;
            // Debug.Log($"{name} meghalt éhségtől vagy szomjúságtól.");
            return;
        }

        if (stats.age > stats.maxAge)
        {
            currentState = AnimalState.Dead;
        }

        if (stats.IsHungry)
        {
            currentState = AnimalState.SeekingFood;
        }
        else if (stats.IsThirsty)
        {
            currentState = AnimalState.SeekingWater;
        }

        switch (currentState)
        {
            case AnimalState.SeekingFood:
                FindFood();
                break;

            case AnimalState.SeekingWater:
                FindWater();
                break;

            case AnimalState.Resting:
                restHoursLeft--;
                // Debug.Log($"{name} pihen ({restHoursLeft} óra maradt).");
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

    void FindWater()
    {
        if (waterDiscovered.Count < 1)
        {
            return;
        }

        Vector3 closest = waterDiscovered.Aggregate(
            (v, nextv) =>
            {
                float d1 = Vector3.Distance(transform.position, v);
                float d2 = Vector3.Distance(transform.position, nextv);
                return d1 < d2 ? v : nextv;
            }
        );

        moveTo = closest;
    }

    void FindFood()
    {
        Debug.Log("seeking food " + foodDiscovered.Count);
        if (foodDiscovered.Count < 1)
        {
            return;
        }

        Vector3 closest = foodDiscovered.Aggregate(
            (v, nextv) =>
            {
                float d1 = Vector3.Distance(transform.position, v);
                float d2 = Vector3.Distance(transform.position, nextv);
                return d1 < d2 ? v : nextv;
            }
        );

        moveTo = closest;
    }

    void ChooseRandomDestination()
    {
        moveTo = UnityEngine.Random.insideUnitSphere * 40;
        moveTo.y = 0f;
    }
}
