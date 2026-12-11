using UnityEngine;

namespace Willowhaven.MainMenu
{
    internal static class GameCursor
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void UseWillowCursor()
        {
            var texture = Resources.Load<Texture2D>("Greenfall/WillowCursor");
            if (texture)
                Cursor.SetCursor(texture, new Vector2(2, 2), CursorMode.Auto);
        }
    }
}
