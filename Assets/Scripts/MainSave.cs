using System;
using TMPro;
using UnityEditor.Overlays;
using UnityEngine;
using System.IO;

public class MainSave : MonoBehaviour
{
  public static MainSave Instance;
  public int Score;
  public string m_name;

  public void PlayerName(string name)
  {
    this.name = name;
    Debug.Log(name);
  }
  private void Awake()
  {
    if (Instance != null)
    {
      Destroy(gameObject);
      return;
    }
    Instance = this;
    DontDestroyOnLoad(gameObject);
  }
  [System.Serializable]
  public class SaveData
  {
    public string m_name;
    public int score;
  }

  public void SavePlayer()
  {
    SaveData data = new SaveData();
    data.m_name = name;
    data.score = Score;
    string json = JsonUtility.ToJson(data);
    File.WriteAllText(Application.persistentDataPath + "/player.json", json);
  }
  public void LoadPlayer()
  {
    if (File.Exists(Application.persistentDataPath + "/player.json"))
    {
      string json = File.ReadAllText(Application.persistentDataPath + "/player.json");
      SaveData data = JsonUtility.FromJson<SaveData>(json);
      m_name = data.m_name;
      Score = data.score;
    }
  }
}

 
