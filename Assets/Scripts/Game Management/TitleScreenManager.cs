using Steamworks;
using Steamworks.Data;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class TitleScreenManager : MonoBehaviour
{
    [SerializeField] private GameObject _titleScrenPanel;
    [SerializeField] private GameObject _lobbyScreenPanel;
    [SerializeField] private GameObject _startGameButton;
    [SerializeField] private TMP_Text _playerNameText;
    [SerializeField] private GameObject _playerNameList;

    private List<TMP_Text> _playersTextList;

    private void Start()
    {
        if (SteamSessionManager.Instance == null)
        {
            Debug.LogError("Steam session manager does not exist. Something is wrong");
            return;
        }

        SteamSessionManager.Instance.OnLobbyJoined.AddListener(JoinLobby);
        SteamSessionManager.Instance.OnPlayerJoined.AddListener(AddPlayer);
        SteamSessionManager.Instance.OnPlayerLeave.AddListener(RemovePlayer);

    }

    private void OnDisable()
    {
        SteamSessionManager.Instance.OnLobbyJoined.RemoveListener(JoinLobby);
        SteamSessionManager.Instance.OnPlayerJoined.RemoveListener(AddPlayer);
        SteamSessionManager.Instance.OnPlayerLeave.RemoveListener(RemovePlayer);
    }


    // Called when successfully joining a lobby
    public void JoinLobby(bool isHost, Lobby lobby)
    {
        _titleScrenPanel.SetActive(false);
        _lobbyScreenPanel.SetActive(true);

        if (isHost)
        {
            _startGameButton.SetActive(true);
        }


        // Creates UI text for each player
        foreach (Friend friend in lobby.Members)
        {
            if (friend.Name == Steamworks.SteamClient.Name)
            {
                _playerNameText.text = friend.Name;
            }
            else
            {
                TMP_Text text = Instantiate(_playerNameText, _playerNameList.transform);
                text.text = friend.Name;
                _playersTextList.Add(text);
            }
        }
    }

    // Adds player text to the lobby list
    public void AddPlayer(Friend friend)
    {
        TMP_Text text = Instantiate(_playerNameText, _playerNameList.transform);
        text.text = friend.Name;
        _playersTextList.Add(text);
    }

    // Adds remove player to the lobby list
    public void RemovePlayer(Friend friend, Lobby lobby)
    {
        foreach (TMP_Text text in _playersTextList)
        {
            Debug.Log(text);
            if (text.text == friend.Name)
            {
                _playersTextList.Remove(text);
                Destroy(text.gameObject);
                break;
            }
        }

        if (lobby.Owner.Id == Steamworks.SteamClient.SteamId)
        {
            _startGameButton.SetActive(true);
        }
    }


    // Moves back to title screen and disconnects player
    public void LeaveLobby()
    {
        _startGameButton.SetActive(false);
        _lobbyScreenPanel.SetActive(false);
        _titleScrenPanel.SetActive(true);

        SteamSessionManager.Instance.Disconnected();

        if (_playersTextList == null || _playersTextList.Count < 1)
        {
            Debug.Log("No other players are in lobby to remove");
            return;
        }

        // Removes old player text
        foreach (TMP_Text text in _playersTextList)
        {
            Debug.Log(text.text + " Text Remove");
            Destroy(text.gameObject);
        }

        _playersTextList.Clear();
    }


    // Quits Game
    public void QuitGame()
    {

#if UNITY_EDITOR
        EditorApplication.ExitPlaymode();
#else
        Application.Quit();S
#endif
    }
}
