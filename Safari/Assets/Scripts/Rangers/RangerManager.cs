using UnityEngine;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEditorInternal;
using System.Linq;

namespace Assets.Scripts.Rangers
{
	public class RangerManager : MonoBehaviour
	{
        [SerializeField] int rangerCost = 100;
        [SerializeField] int rangerSalary = 20;
        [SerializeField] GameObject rangerPrefab;

        public static RangerManager manager;

		List<Ranger> rangers;
        Queue<Target> targetQueue;

        public struct Target
        {
            public GameObject target;
            public int bounty;
        }

        private void Awake()
        {
            if(manager == null)
            {
                rangers = new List<Ranger>();
                manager = this;
                TimeController.OnMonthPassed += DeductSalary;
                targetQueue = new Queue<Target>();
            }
        }

        private void Update()
        {
            if (targetQueue.Count > 0)
            {
                foreach(Ranger ranger in rangers)
                {
                    if (!ranger.IsHunting())
                    {
                        ranger.Kill(targetQueue.Dequeue());
                        break;
                    }
                }
            }
        }

        public void AddRanger()
        {
            var ranger = Instantiate(rangerPrefab);
            rangers.Add(ranger.GetComponent<Ranger>());
            MoneyManager.Instance.SpendMoney(rangerCost);
        }

        

        private void DeductSalary()
        {
            if(MoneyManager.Instance.GetMoney() >= rangers.Count * rangerSalary)
            {
                MoneyManager.Instance.SpendMoney(rangers.Count * rangerSalary);
            }
            else
            {
                while (rangers.Count > 0 || MoneyManager.Instance.GetMoney() < rangers.Count * rangerSalary) {
                    Ranger ranger = rangers[0];
                    rangers.RemoveAt(0);
                    if(ranger.IsHunting())
                    {
                        targetQueue.Enqueue(ranger.GetTarget());
                    }
                    GameObject.Destroy(ranger.gameObject);
                }
            }

        }

        public void AddTarget(GameObject target, int bounty)
        {
            Target tar;
            tar.target = target;
            tar.bounty = bounty;
            targetQueue.Enqueue(tar);
        }

    }
}