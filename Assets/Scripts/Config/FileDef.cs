using UnityEngine;

/// <summary>A short readable file found on a device, shown exactly as written.</summary>
[CreateAssetMenu(menuName = "Snow-Den/File", fileName = "File")]
public class FileDef : ScriptableObject
{
    public string title = "note.txt";
    [TextArea(3, 8)] public string body = "";
    [Tooltip("Password fragment shown on key devices, empty if none.")]
    public string fragment = "";
}
