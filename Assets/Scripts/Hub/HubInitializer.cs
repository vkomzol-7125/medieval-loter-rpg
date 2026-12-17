using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HubInitializer : MonoBehaviour
{
    [Header("UI Prefabs")]
    public GameObject hubUIPrefab;
    public GameObject mobileControlsPrefab;

    [Header("Player")]
    public GameObject playerPrefab;

    private void Start()
    {
        InitializeHub();
    }

    private void InitializeHub()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null && playerPrefab != null)
        {
            player = Instantiate(playerPrefab, Vector3.zero, Quaternion.identity);
            player.tag = "Player";
        }

        if (player != null)
        {
            DontDestroyOnLoad(player);
            var controller = player.GetComponent<PlayerController>();
            if (controller != null)
            {
                if (SaveSystem.Instance != null && SaveSystem.Instance.HasSave())
                {
                    SaveSystem.Instance.LoadGame();
                }
                else
                {
                    controller.LoadClass(controller.currentClassId);
                }
            }

            var progression = player.GetComponent<PlayerProgression>();
            if (progression == null)
                progression = player.AddComponent<PlayerProgression>();

            var inventory = player.GetComponent<PlayerInventory>();
            if (inventory == null)
                inventory = player.AddComponent<PlayerInventory>();

            var input = player.GetComponent<PlayerInput>();
            if (input == null)
                input = player.AddComponent<PlayerInput>();
        }

        if (HubUI.Instance == null && hubUIPrefab != null)
        {
            GameObject ui = Instantiate(hubUIPrefab);
            ui.name = "HubUI";
            DontDestroyOnLoad(ui);
        }

        if (MobileControls.Instance == null && mobileControlsPrefab != null)
        {
            GameObject mobile = Instantiate(mobileControlsPrefab);
            mobile.name = "MobileControls";
            DontDestroyOnLoad(mobile);
        }

        if (SaveSystem.Instance == null)
        {
            GameObject saveObj = new GameObject("SaveSystem");
            saveObj.AddComponent<SaveSystem>();
            DontDestroyOnLoad(saveObj);
        }

        if (MissionManager.Instance == null)
        {
            GameObject missionObj = new GameObject("MissionManager");
            missionObj.AddComponent<MissionManager>();
            DontDestroyOnLoad(missionObj);
        }

        if (DataLoader.Instance == null)
        {
            GameObject dataObj = new GameObject("DataLoader");
            dataObj.AddComponent<DataLoader>();
            DontDestroyOnLoad(dataObj);
        }

        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    public void OnNewGameClick()
    {
        SaveSystem.Instance?.DeleteSave();
        var player = GameObject.FindGameObjectWithTag("Player")?.GetComponent<PlayerController>();
        if (player != null)
        {
            Destroy(player.gameObject);
        }
        InitializeHub();
    }

    public void OnLoadGameClick()
    {
        if (SaveSystem.Instance != null && SaveSystem.Instance.HasSave())
        {
            SaveSystem.Instance.LoadGame();
        }
    }

    public void OnQuitClick()
    {
        Application.Quit();
    }
}