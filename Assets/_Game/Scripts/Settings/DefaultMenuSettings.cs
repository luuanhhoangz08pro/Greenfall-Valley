using UnityEngine;

namespace Willowhaven.MainMenu
{
    [CreateAssetMenu(menuName = "Willowhaven/Default Menu Settings")]
    public sealed class DefaultMenuSettings : ScriptableObject
    {
        public GameSettings values = new();
        public string copyright;
    }
}
