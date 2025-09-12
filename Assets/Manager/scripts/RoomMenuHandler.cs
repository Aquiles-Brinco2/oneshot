using UnityEngine;
using Alteruna; 

public class RoomMenuHandler : MonoBehaviour
{
    [Tooltip("Asigna el GameObject del menu de sala (puede ser null si lo buscas por tag)")]
    public GameObject roomMenu;

    private void OnEnable()
    {
        if (Multiplayer.Instance != null)
            Multiplayer.Instance.OnRoomJoined.AddListener(OnRoomJoined);
    }

    private void OnDisable()
    {
        if (Multiplayer.Instance != null)
            Multiplayer.Instance.OnRoomJoined.RemoveListener(OnRoomJoined);
    }

    private void OnRoomJoined(Multiplayer m, Room r, User u)
    {
        if (roomMenu != null) Destroy(roomMenu);
        else
        {
            var rm = GameObject.FindWithTag("RoomMenu");
            if (rm) Destroy(rm);
        }
    }
}
