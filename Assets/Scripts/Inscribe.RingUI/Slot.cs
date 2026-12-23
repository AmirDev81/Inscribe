using Inscribe.Shapes;
using UnityEngine;
using UnityEngine.UI;

namespace Inscribe.RingUI
{
    public class Slot : MonoBehaviour
    {
        [SerializeField] protected Image image;
        public Shape shape { get; protected set; }
        private void Awake()
        {
            image.enabled = false;
        }
        public virtual void SetShape(Shape item)
        {
            shape = item;

            SetShapeIcon(item != null ? item.Icon : null);
        }
        public virtual void SetShapeIcon(Texture2D sprite)
        {
            image.enabled = sprite == null ? false : true;
            //image.sprite = sprite;
        }
    }
}