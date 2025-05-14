using System.Collections.Generic;
using UnityEngine;

public class AnimalManager : MonoBehaviour
{
    public static AnimalManager Instance;
    private List<GameObject> blacklist = new(); // to ensure single child/couple

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    public void Copulate(GameObject animal1, GameObject animal2)
    {
        if (blacklist.Contains(animal1))
        {
            blacklist.Remove(animal1);
            return;
        }

        Vector3 pos = animal1.transform.position + new Vector3(Random.Range(-1f, 1f), 0f, Random.Range(-2f, 2f));
        Quaternion rot = animal1.transform.rotation * Quaternion.Euler(0f, Random.Range(20f, 340f), 0f);

        Instantiate(animal1, pos, rot);
        blacklist.Add(animal2);

        var animal = animal1.GetComponent<AnimalTypeComponent>();
        if (animal != null)
        {
            if (animal.type == AnimalType.Herbivore)
                GameProgressTracker.Instance.currentHerbivores++;
            else if (animal.type == AnimalType.Carnivore)
                GameProgressTracker.Instance.currentCarnivores++;
        }
        GameProgressTracker.Instance.currentAnimals++;
    }

}
