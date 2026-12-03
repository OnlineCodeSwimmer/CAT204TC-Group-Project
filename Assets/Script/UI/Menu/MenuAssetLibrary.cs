using UnityEngine;

// [Jinyang.Li] Runtime references for the home menu, settings panel and curse
// presentation. Keeping the sprites here avoids moving the source artwork.
[CreateAssetMenu(fileName = "MenuAssetLibrary", menuName = "UI/Menu Asset Library")]
public class MenuAssetLibrary : ScriptableObject
{
    public Texture2D backgroundTexture;
    public Texture2D buttonTexture;
    public Texture2D titleTexture;
    public Texture2D settingsScrollTexture;
    public Sprite[] debuffCards = new Sprite[0];
    public AudioClip curseBell;

    public static MenuAssetLibrary Load()
    {
        return Resources.Load<MenuAssetLibrary>("MenuAssetLibrary");
    }
}
