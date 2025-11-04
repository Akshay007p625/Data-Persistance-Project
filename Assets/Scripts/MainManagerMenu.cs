using System.IO;
using UnityEngine;

public class MainManagerMenu : MonoBehaviour
{
    public static MainManagerMenu Instance;
    public string Username;
    public string bestUsername;
    public int bestScore;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        LoadNameAndScore();

        
        Instance = this;
        DontDestroyOnLoad(gameObject);

        
    }

    public void SetUsername(string username)
    {
        Username = username;
    }
    public void SetBestUsername(string username)
    {
        bestUsername = username;
    }
    public void SetBestScore(int score)
    {
        bestScore = score;
    }


    [System.Serializable]
    public class SaveData
    {
        public string bestUsername;
        public int bestScore;
    }

    public void SaveNameAndScore(string bestUser , int bestScore)
    {
        SaveData data = new SaveData();
        data.bestUsername = bestUser;
        data.bestScore = bestScore;

        string json = JsonUtility.ToJson(data);

        File.WriteAllText(Application.persistentDataPath + "/savefile.json", json);

        this.bestUsername = bestUser;
        this.bestScore = bestScore;
    }

    public void LoadNameAndScore()
    {
        string path = Application.persistentDataPath + "/savefile.json";

        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            bestScore = data.bestScore;
            bestUsername = data.bestUsername;
        }
    }

    public void ResetHighScore()
    {
        string path = Application.persistentDataPath + "/savefile.json";
        if (File.Exists(path))
        {
            File.Delete(path);
        }
        bestUsername = "";
        bestScore = 0;
    }
}