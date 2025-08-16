using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LogicScript : MonoBehaviour
{
    public int Score;
    public Text scoretext;
    public GameObject gameOverScreen;
    public GameObject playgamescene;
    public Button Play;
    public GameObject Instruct;
    private string UserName, MemberID, SchoolID, MobileNo;

    // InputFields for capturing user input
    public InputField userNameInput;
    public InputField memberIDInput;
    public InputField schoolIDInput;
    public InputField mobileNoInput;

    private void Start()
    {
        // Ensure the playgamescene is active at the start
        playgamescene.SetActive(true);

        // Pause the game when the playgamescene is active
        if (playgamescene.activeSelf)
        {
            Time.timeScale = 0f;
        }

        // Add a listener to the Play button
        Play.onClick.AddListener(OnPlayButtonClick);
    }

    public void Register()
    {
        if (userNameInput == null || memberIDInput == null || schoolIDInput == null || mobileNoInput == null)
        {
            Debug.LogError("One or more InputFields are not assigned in the Inspector.");
            return;
        }

        // Capture InputField values
        UserName = userNameInput.text;
        MemberID = memberIDInput.text;
        SchoolID = schoolIDInput.text;
        MobileNo = mobileNoInput.text;

        Debug.Log("Registered Successfully! UserName: " + UserName + ", MemberID: " + MemberID + ", SchoolID: " + SchoolID + ", MobileNo: " + MobileNo);
    }

    // Methods to capture InputField values
    public void OnUserNameChanged(string value)
    {
        UserName = value;
    }

    public void OnMemberIDChanged(string value)
    {
        MemberID = value;
    }

    public void OnSchoolIDChanged(string value)
    {
        SchoolID = value;
    }

    public void OnMobileNoChanged(string value)
    {
        MobileNo = value;
    }

    [ContextMenu("Increase Score")]
    public void addtoscore(int scoretoadd)
    {
        Score = Score + scoretoadd;
        scoretext.text = Score.ToString();
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void gameOver()
    {
        gameOverScreen.SetActive(true);
        StartCoroutine(PostScoreToApi());
    }

    IEnumerator PostScoreToApi()
    {
        string url = "https://test.smartcookie.in/core/Version7/webservice_game.php";

        // Create the JSON data
        string json = "{\r\n    \"operation\": \"self_rewards\",\r\n    \"SC_Member_ID\": \"" + MemberID + "\",\r\n    \"Member_type\": \"student\",\r\n    \"School_id\": \"" + SchoolID + "\",\r\n    \"mobile_no\": \"" + MobileNo + "\",\r\n    \"user_name\": \"" + UserName + "\",\r\n    \"game_id\": \"sbs101\",\r\n    \"game_name\": \"SBS\",\r\n    \"exps\": \"null\",\r\n    \"level\": \"null\",\r\n    \"kils\": \"null\",\r\n    \"badges\": \"null\",\r\n    \"score\": \"" + Score + "\",\r\n    \"img\": \"null\",\r\n    \"times\": \"null\",\r\n    \"times2\": \"null\"\r\n}";

        // Create a UnityWebRequest to post the JSON data
        UnityWebRequest www = new UnityWebRequest(url, "POST");
        byte[] bodyRaw = new System.Text.UTF8Encoding().GetBytes(json);
        www.uploadHandler = new UploadHandlerRaw(bodyRaw);
        www.downloadHandler = new DownloadHandlerBuffer();
        www.SetRequestHeader("Content-Type", "application/json");

        yield return www.SendWebRequest();

        if (www.result == UnityWebRequest.Result.ConnectionError || www.result == UnityWebRequest.Result.ProtocolError)
        {
            Debug.LogError("Error: " + www.error);
        }
        else
        {
            Debug.Log("Response: Data sent successfully - " + www.downloadHandler.text);
        }
    }

    public void PlayGame()
    {
        // Hide the play game scene and resume the game
        playgamescene.SetActive(false);
        Time.timeScale = 1f; // Resume the game
    }

    private void OnPlayButtonClick()
    {
        PlayGame();
    }

    public void LoadSceneByName()
    {
        SceneManager.LoadScene("ShopOptions");
    }

    public void Instructions()
    {
        Instruct.SetActive(true);
        playgamescene.SetActive(false);
    }

    public void back()
    {
        playgamescene.SetActive(true);
        Instruct.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
    }
}
