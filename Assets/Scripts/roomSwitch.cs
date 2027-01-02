using Unity.Mathematics;
using System.Collections;
using UnityEngine;

public class roomSwitch : MonoBehaviour
{   

    [SerializeField] private GameObject[] rooms;
    [SerializeField] playerCoinPickup playerCoinPickup;

    private GameObject currentRoom;
    private int roomIndex = 0;

    void Awake()
    {
        currentRoom = Instantiate(rooms[roomIndex], Vector3.zero, Quaternion.identity);
    }

    void Update()
    {
        if (currentRoom != null && playerCoinPickup.coinCounter == 3)
        {
            Destroy(currentRoom, 1f);
            currentRoom = null;

            playerCoinPickup.coinCounter = 0;

            roomIndex += 1;
            if (roomIndex < rooms.Length) StartCoroutine(spawnRoom(roomIndex, 1f));
        }
    }

    private IEnumerator spawnRoom(int index, float delay)
    {
        if (delay > 0f) yield return new WaitForSeconds(delay);
        
        currentRoom = Instantiate(rooms[index], Vector3.zero, quaternion.identity);
    }
}
