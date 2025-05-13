[System.Serializable]
public class AnimalStats
{
    public float hunger;
    public float thirst;
    public float age;
    public float maxAge;

    public float hungerRate;
    public float thirstRate;

    public AnimalStats()
    {
        hunger = 0f;
        thirst = 0f;
        age = 0f;
        maxAge = 100f;
        hungerRate = 2f;
        thirstRate = 1.5f;
    }

    public bool IsHungry => hunger >= 50f;
    public bool IsThirsty => thirst >= 50f;
    public bool IsFull => hunger <= 0f;
    public bool IsHydrated => thirst <= 0f;
    public bool IsAdult => age >= 40f;
}
