using System.Collections.Generic;
using UnityEngine;

namespace SuikaMerge.Core
{
    [CreateAssetMenu(fileName = "ThemeRegistry", menuName = "Merge It/Theme Registry")]
    public class ThemeRegistrySO : ScriptableObject
    {
        public List<GameThemeSO> themes = new List<GameThemeSO>();
    }
}
