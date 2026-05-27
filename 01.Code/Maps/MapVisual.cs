using UnityEngine;

namespace Menbers.Wst._01.Code.Maps
{
    public class MapVisual : MonoBehaviour
    {
        private SpriteRenderer spriteRenderer;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        public void MapScrollSpeed(float speed)
        {
            spriteRenderer.material.SetVector("_ScrollSpeed", new Vector4( speed/10, 0, 0, 0));
        }
    }
}
