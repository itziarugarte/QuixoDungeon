using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RoomItem : MonoBehaviour
{
    public Text roomName;
    LobbyManager manager;

    public void Initialize(LobbyManager lobbyManager)
    {
        manager = lobbyManager;
    }

    public void SetRoomName(string _roomName)
    {
        roomName.text = _roomName;
    }

    public void OnClickItem()
    {
        if (manager != null)
        {
            manager.JoinRoom(roomName.text);
        }
        else
        {
            Debug.LogError("LobbyManager reference is null!");
        }
    }
}
