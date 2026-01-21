using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static LinqExample;

public class LinqExample : MonoBehaviour
{
    public List<PlayerData> players;
    public void Start()
    {
        players = new List<PlayerData>();
        players.Add(new PlayerData
        {
           name = "Alek",
           health = 100,
           speed = 5,
        });

        players.Add(new PlayerData
        {
            name = "Jenn",
            health = 90,
            speed = 6,
        });

        //tu donnes a linq une condition ou un object et il va faire son algo avec ce que tu lui donnes

        List<PlayerData> newPlayerDatas = players.Where(playerData => playerData.name.Contains('J')).ToList(); //retourne les noms contenant un J
        players.OrderBy(playerData => playerData.speed);
        players.OrderByDescending(playerData => playerData.speed);

        players.Select(playerData => playerData.name); //retourne la chose demandée, dans ce cas-ci, le nom
        players.All(playerData => playerData.health > 0);   //si tous les objects contiennent la condition, ca retourne true. Genre est-ce que tous mes party players on leur hp en haut de 0 ?
        players.Any(playerData => playerData.speed > 2); // retourne true si au moins un des party players a un stat de speed en haut de 2
        players.Average(playerData => playerData.speed);
        players.Max(playerData => playerData.speed);

        //deux étapes pour trouver le minimum speed :
        float min = players.Min(playerData => playerData.speed);
        players.FirstOrDefault(playerData => playerData.speed == min);

        //players.Count(playerData.health > 0); //compte la quantité de players dont le hp est en aut de 0
    }

public struct PlayerData
    {
        public string name;
        public float health;
        public float speed;
    }
}
