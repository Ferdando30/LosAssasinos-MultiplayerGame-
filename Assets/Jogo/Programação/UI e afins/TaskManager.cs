using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;
using TMPro;

public class TaskManager : NetworkBehaviour
{
    public List<string> tasks;

    public NetworkList<bool> completedTasks = new NetworkList<bool>();

    public GameObject assassinClothes;

    public GameObject victoryScreen;
    public TMP_Text winnerText;

    private bool allTasksCompleted = false;

    private bool gameEnded = false;
    private ulong winnerID;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            for (int i = 0; i < tasks.Count; i++)
            {
                completedTasks.Add(false);
            }
        }
    }

    public bool IsTaskCompleted(int index)
    {
        if (index < 0 || index >= completedTasks.Count)
        {
            return false;
        }

        return completedTasks[index];
    }

    public void CompleteTask(int taskIndex, ulong playerID)
    {
        if (!IsServer || allTasksCompleted)
        {
            return;
        }

        if (taskIndex < 0 || taskIndex >= tasks.Count)
        {
            return;
        }

        if (completedTasks[taskIndex])
        {
            return;
        }

        completedTasks[taskIndex] = true;

        if (NetworkManager.Singleton.ConnectedClients.TryGetValue(playerID, out var client))
        {
            PlayerScore score = client.PlayerObject.GetComponent<PlayerScore>();

            if (score != null)
            {
                Debug.Log("Awarding point to Client ID: " + playerID);
                score.AddPoint();
            }
        }

        CheckCompletion();
    }

    public void CheckCompletion()
    {
        foreach (bool completed in completedTasks)
        {
            if (!completed)
                return;
        }

        if (allTasksCompleted)
            return;

        allTasksCompleted = true;
        SelectWinner();
    }

    private void SelectWinner()
    {
        int highestScore = -1;
        List<ulong> winners = new List<ulong>();

        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            if (client.PlayerObject == null)
                continue;

            PlayerScore score = client.PlayerObject.GetComponent<PlayerScore>();

            if (score == null)
            {
                continue;
            }

            int points = score.Points.Value;

            Debug.Log(
            "Client ID: " + client.ClientId +
            " | Points: " + points +
            " | Server sees position: " + client.PlayerObject.transform.position
            );

            if (points > highestScore)
            {

                highestScore = points;
                winners.Clear();
                winners.Add(client.ClientId);
            }
            else if (points == highestScore)
            {
                winners.Add(client.ClientId);
            }

        }

        if (winners.Count == 0)
        {
            return;
        }

        ulong winnerID = winners[Random.Range(0, winners.Count)];

        Debug.Log("Selected winner: " + winnerID);

        SpawnCostume(winnerID);
    }

    private void SpawnCostume(ulong winnerID)
    {
        Debug.Log("SpawnCostume called. IsServer: " + IsServer);

        if (!IsServer)
            return;

        if (assassinClothes == null)
        {
            Debug.LogError("Assassin Clothes prefab is not assigned!");
            return;
        }

        if (!NetworkManager.Singleton.ConnectedClients.TryGetValue(
            winnerID, out var client))
        {
            return;
        }

        if (client.PlayerObject == null)
            return;

        Vector3 spawnPosition =
            client.PlayerObject.transform.position + Vector3.down * 1.5f;

        GameObject costume = Instantiate(
            assassinClothes,
            spawnPosition,
            Quaternion.identity
        );

        NetworkObject networkObject = costume.GetComponent<NetworkObject>();

        if (networkObject == null)
        {
            Debug.LogError("Assassin Clothes prefab has no NetworkObject!");
            Destroy(costume);
            return;
        }

        if (networkObject.IsSpawned)
        {
            Debug.LogError("Costume is already spawned before calling Spawn()!");
            Destroy(costume);
            return;
        }

        networkObject.Spawn();

        Debug.Log("Costume successfully spawned!");
    }

    public void ResetTasks()
    {
        if (!IsServer)
            return;

        for (int i = 0; i < completedTasks.Count; i++)
        {
            completedTasks[i] = false;
        }

        allTasksCompleted = false;

        MinigameButton minigameButton =
            FindFirstObjectByType<MinigameButton>();

        if (minigameButton != null)
        {
            minigameButton.ResetMinigames();
        }
        else
        {
            Debug.LogError("MinigameButton could not be found!");
        }
    }

    public void CheckLastPlayerStanding()
    {
        if (!IsServer || gameEnded)
            return;

        int alivePlayers = 0;
        ulong lastPlayerID = 0;

        foreach (var client in NetworkManager.Singleton.ConnectedClientsList)
        {
            NetworkObject player = client.PlayerObject;

            if (player == null)
                continue;

            PlayerFreeze freeze = player.GetComponent<PlayerFreeze>();

            if (freeze != null && !freeze.IsFrozen.Value)
            {
                alivePlayers++;
                lastPlayerID = client.ClientId;
            }
        }

        if (alivePlayers == 1)
        {
            gameEnded = true;
            winnerID = lastPlayerID;

            AnnounceWinnerRpc(winnerID);

            Debug.Log("PLAYER " + winnerID + " WON!");
        }
    }

    [Rpc(SendTo.ClientsAndHost)]
    private void AnnounceWinnerRpc(ulong playerID)
    {
        Debug.Log("The winner is player: " + playerID);

        if (victoryScreen != null)
        {
            victoryScreen.SetActive(true);
        }

        if (winnerText != null)
        {
            winnerText.text = "PLAYER " + (playerID + 1) + " WINS!";
        }
        else
        {
            Debug.LogError("Winner Text is not assigned!");
        }
    }
}
