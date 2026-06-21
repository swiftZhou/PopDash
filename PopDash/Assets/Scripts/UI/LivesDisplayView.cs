using TMPro;
using UnityEngine;

namespace PopDash
{
    /// <summary>
    /// Shows remaining lives as red ♥ characters.
    /// </summary>
    public class LivesDisplayView : MonoBehaviour
    {
        private static readonly Color ActiveHeart = new Color(1f, 0.22f, 0.32f, 1f);
        private static readonly Color LostHeart = new Color(0.45f, 0.45f, 0.5f, 0.55f);

        private TextMeshProUGUI[] _hearts;

        public void Build(TextMeshProUGUI[] hearts)
        {
            _hearts = hearts;
            SetLives(3, 3);
        }

        public void SetLives(int current, int max)
        {
            if (_hearts == null)
                return;

            for (var i = 0; i < _hearts.Length; i++)
            {
                if (_hearts[i] == null)
                    continue;

                _hearts[i].gameObject.SetActive(i < max);
                _hearts[i].text = "♥";
                _hearts[i].color = i < current ? ActiveHeart : LostHeart;
            }
        }
    }
}
