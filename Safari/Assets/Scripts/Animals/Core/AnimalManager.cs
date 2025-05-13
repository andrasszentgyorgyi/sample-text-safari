using System.Collections.Generic;
using System.Collections;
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

        Debug.Log($"AM: {animal1.name}");

        Instantiate(animal1);
        blacklist.Add(animal2);
    }

}
