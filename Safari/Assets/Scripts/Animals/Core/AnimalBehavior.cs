using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class AnimalBehavior : MonoBehaviour
{
    public string animalName;
    public float childSize = 0.2f;
    public float adultSize = 0.4f;
    public AnimalType type;
    public AnimalStats stats;
    public AnimalState currentState = AnimalState.Idle;

    private int restHoursLeft = 0;
    private int birthCooldown = 0;

    public Vector3 MoveTo { get; private set; } = Vector3.zero;
    private float speed = 2f;
    public float baseSpeed = 2f;
    public float huntSpeed = 4f;

    private readonly HashSet<Vector3> foodDiscovered = new();
    private readonly HashSet<Vector3> waterDiscovered = new();
    private Transform huntTarget = null;
    public Transform partner = null;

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
        // UnityEngine.Random.InitState(Mathf.RoundToInt(Time.realtimeSinceStartup * 1000));
        stats = new AnimalStats(); // every animal gets a new instance
        currentState = AnimalState.Idle;
        transform.localScale = Vector3.one * childSize;
        ChooseRandomDestination();
    }

    void Update()
    {
        if (TimeController.Instance.isPaused)
        {
            return;
        }

        if (currentState == AnimalState.SeekingFood && huntTarget != null)
        {
            MoveTo = huntTarget.position;
        }

        if (currentState == AnimalState.Copulating && partner != null)
        {
            // Debug.Log("chasing partner");
            MoveTo = partner.position;
        }

        // movement
        if (currentState != AnimalState.Resting && Vector3.Distance(transform.position, MoveTo) > 0.05f)
        {
            transform.LookAt(MoveTo);
            transform.position = Vector3.MoveTowards(
                transform.position,
                MoveTo,
                speed * (float)TimeController.Instance.currentSpeed * Time.deltaTime
            );
        }
        else if (currentState == AnimalState.Idle)
        {
            ChooseRandomDestination();
        }

        huntTarget = null;
        partner = null;
        speed = baseSpeed;

        CheckInRadius(10f, coll =>
        {
            // discover food
            if (type == AnimalType.Herbivore && coll.gameObject.CompareTag("plant"))
            {
                foodDiscovered.Add(coll.transform.position);
            }

            // discover water
            if (coll.gameObject.CompareTag("water"))
            {
                waterDiscovered.Add(coll.transform.position);
            }

            // copulate
            var animal = coll.gameObject.GetComponent<AnimalBehavior>();

            if (currentState != AnimalState.Copulating && animal != null
                && animalName == animal.animalName
                && stats.IsAdult && animal.stats.IsAdult
                && birthCooldown == 0 && animal.birthCooldown <= 2
                )
            {
                currentState = AnimalState.Copulating;
                // Debug.Log($"{gameObject.name} copulating state");
            }

            if (currentState == AnimalState.Copulating && animal != null && animal.stats.IsAdult)
            {
                partner = animal.transform;
            }

            // run away from predator
            if (type == AnimalType.Herbivore && coll.gameObject.CompareTag("carnivore"))
            {
                transform.LookAt(coll.transform);
                transform.Rotate(0f, 180f, 0f);
                MoveTo = transform.position + transform.forward * 5f;
                RestrictDestination();
            }

            // avoid overlapping
            if (coll.gameObject.CompareTag(gameObject.tag)
                && Vector3.Distance(transform.position, coll.transform.position) < 2f
                && Vector3.Distance(MoveTo, animal.MoveTo) < 10f)
            {
                ChooseRandomDestination();
            }
        });

        if (type == AnimalType.Carnivore && currentState == AnimalState.SeekingFood)
        {
            CheckInRadius(22f, coll =>
            {
                // hunt prey
                if (coll.gameObject.CompareTag("herbivore"))
                {
                    huntTarget = coll.transform;
                    speed = huntSpeed;
                }
            });
        }

        CheckInRadius(0.75f, coll =>
        {
            if (type == AnimalType.Herbivore && currentState == AnimalState.SeekingFood && coll.gameObject.CompareTag("plant"))
            {
                Eat();
            }

            // kill prey
            if (type == AnimalType.Carnivore && currentState == AnimalState.SeekingFood && coll.gameObject.CompareTag("herbivore"))
            {
                Destroy(coll.gameObject, 0.5f / (float)TimeController.Instance.currentSpeed);
                Eat();
            }

            if (coll.gameObject.CompareTag("water") && currentState == AnimalState.SeekingWater)
            {
                Drink();
            }

            if (currentState == AnimalState.Copulating && partner != null && ReferenceEquals(coll.gameObject, partner.gameObject))
            {
                if (!partner.GetComponent<AnimalBehavior>().stats.IsAdult) return;

                AnimalManager.Instance.Copulate(gameObject, partner.gameObject);
                // Debug.Log($"age: {stats.age} {gameObject.name}: copulate");
                currentState = AnimalState.Resting;
                restHoursLeft = 2;
                birthCooldown = 10;
                partner = null;
            }
        });


    }



    void Tick()
    {
        if (currentState == AnimalState.Dead)
        {

            if (type == AnimalType.Herbivore)
                GameProgressTracker.Instance.currentHerbivores--;
            else if (type == AnimalType.Carnivore)
                GameProgressTracker.Instance.currentCarnivores--;
            GameProgressTracker.Instance.currentAnimals--;
            Destroy(gameObject);
            return;
        }

        stats.age += 1f;
        transform.localScale = Vector3.one * Mathf.Lerp(childSize, adultSize, stats.age / stats.maxAge);
        stats.hunger += stats.hungerRate;
        stats.thirst += stats.thirstRate;

        if (stats.hunger >= 100f || stats.thirst >= 100f || stats.age > stats.maxAge)
        {
            currentState = AnimalState.Dead;
            return;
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

        if (birthCooldown > 0)
        {
            birthCooldown--;
        }

        if (currentState == AnimalState.Idle)
        {
            // group movement
            CheckInRadius(12f, coll =>
            {
                if (coll.gameObject.CompareTag(gameObject.tag) && Vector3.Distance(transform.position, coll.gameObject.transform.position) > 6f)
                {
                    transform.LookAt(coll.gameObject.transform);
                    transform.Rotate(0f, UnityEngine.Random.Range(-20f, 20f), 0f);
                    MoveTo = transform.position + transform.forward * 10f;
                    RestrictDestination();
                }
            });
        }
    }

    void CheckInRadius(float r, Action<Collider> f)
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, r);

        foreach (var coll in colliders)
        {
            if (coll == null) continue;
            if (coll.gameObject == gameObject) continue;
            f(coll);
        }
    }

    void Eat()
    {
        stats.hunger = 0f;
        currentState = AnimalState.Resting;
        restHoursLeft = 3;
    }

    void Drink()
    {
        stats.thirst = 0f;
        currentState = AnimalState.Resting;
        restHoursLeft = 1;
    }

    void FindWater()
    {
        if (waterDiscovered.Count < 1)
        {
            ChooseRandomDestination();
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

        MoveTo = closest;
    }

    void FindFood()
    {
        // Debug.Log("seeking food " + foodDiscovered.Count);
        if (foodDiscovered.Count < 1)
        {
            ChooseRandomDestination();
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

        MoveTo = closest;
    }

    void ChooseRandomDestination()
    {
        MoveTo = UnityEngine.Random.insideUnitSphere * 45f;
        RestrictDestination();
    }

    void RestrictDestination()
    {
        MoveTo = new Vector3(
            Mathf.Clamp(MoveTo.x, -29f, 29f),
            0f,
            Mathf.Clamp(MoveTo.x, -29f, 29f)
        );
    }
}
