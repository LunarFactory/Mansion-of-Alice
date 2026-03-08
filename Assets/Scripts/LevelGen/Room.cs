using UnityEngine;

namespace MansionOfAlice.LevelGen
{
    public class Room : MonoBehaviour
    {
        [Header("Room Info")]
        public string roomName;
        public Vector2 roomSize;

        [Header("Connection Points (Slots)")]
        public Transform leftDoor;
        public Transform rightDoor;
        public Transform topDoor;
        public Transform bottomDoor;

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(transform.position, roomSize);
        }
    }
}
