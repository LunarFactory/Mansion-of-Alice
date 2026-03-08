using System.Collections.Generic;
using UnityEngine;

namespace MansionOfAlice.LevelGen
{
    public class LevelGenerator : MonoBehaviour
    {
        [Header("Room Prefabs")]
        public Room startRoomPrefab;
        public Room endRoomPrefab;
        public List<Room> normalRoomPrefabs;

        [Header("Generation Settings")]
        public int requiredRoomsCount = 5;
        
        // 현재 생성된 맵을 추적
        public List<Room> generatedRooms = new List<Room>();

        private void Start()
        {
            GenerateLevel();
        }

        public void GenerateLevel()
        {
            // 1. 시작 방 생성
            Room startRoom = Instantiate(startRoomPrefab, Vector3.zero, Quaternion.identity);
            generatedRooms.Add(startRoom);
            
            // 2. 이후 방들을 출구와 입구가 맞도록 이어붙이는 로직 (BSP나 방향 기반)
            // TODO: 실제 연결 로직 구현
            
            Debug.Log("Map Generation Complete.");
        }
    }
}
