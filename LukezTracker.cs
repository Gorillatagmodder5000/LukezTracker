using BepInEx;
using Photon.Pun;
using System.Collections;
using System.IO;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

[BepInPlugin("com.luke.lukeztracker", "LukezTracker", "1.0")]
public class LukezTracker : BaseUnityPlugin
{
  private string webhook;
  private string lastRoom = "";
  private bool hasSent = false;
  private string folder;
  private string file;

  private void Start()
  {
    this.folder = Path.Combine(Directory.GetParent(Application.dataPath).FullName, nameof (LukezTracker));
    this.file = Path.Combine(this.folder, "tracker-webhook.txt");
    if (!Directory.Exists(this.folder))
      Directory.CreateDirectory(this.folder);
    if (!File.Exists(this.file))
    {
      File.WriteAllText(this.file, "paste webhook here");
      Debug.Log((object) "Created webhook file. Put your webhook in it.");
    }
    this.webhook = File.ReadAllText(this.file).Trim();
  }

  private void Update()
  {
    if (string.IsNullOrEmpty(this.webhook) || this.webhook.Contains("paste"))
      return;
    if (!PhotonNetwork.InRoom)
    {
      this.hasSent = false;
    }
    else
    {
      string name = PhotonNetwork.CurrentRoom.Name;
      if (!this.hasSent || name != this.lastRoom)
      {
        this.lastRoom = name;
        this.hasSent = true;
        Debug.Log((object) ("Room: " + name));
        ((MonoBehaviour) this).StartCoroutine(this.Post("Room: " + name));
      }
      if (!Input.GetKeyDown(KeyCode.R))
        return;
      ((MonoBehaviour) this).StartCoroutine(this.Post("Manual: " + name));
    }
  }

  private IEnumerator Post(string msg)
  {
    string json = $"{{\"content\":\"{msg}\"}}";
    byte[] data = Encoding.UTF8.GetBytes(json);
    UnityWebRequest req = new UnityWebRequest(this.webhook, "POST");
    req.uploadHandler = (UploadHandler) new UploadHandlerRaw(data);
    req.downloadHandler = (DownloadHandler) new DownloadHandlerBuffer();
    req.SetRequestHeader("Content-Type", "application/json");
    yield return (object) req.SendWebRequest();
    if (req.result != 1)
      Debug.LogError((object) req.error);
  }
}
