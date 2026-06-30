using UnityEngine;
using UnityEngine.UI;

namespace Client.View.GradientImages
{
    public class RectGradientImage : Image
    {
        [Header("GRADIENT")] [SerializeField, SerializeReference]
        private Color _bottom = Color.white;
        [SerializeField, SerializeReference]
        private Color _left = Color.white, _right = Color.white;
        
        
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            base.OnPopulateMesh(vh);

            var pivotOffset = Vector2.one - rectTransform.pivot;
            var invertWidth = 1 / rectTransform.rect.width;
            var invertHeight = 1 / rectTransform.rect.height;
            
            for (int i = 0; i < vh.currentVertCount; i++)
            {
                UIVertex vertex = new UIVertex();
                vh.PopulateUIVertex(ref vertex, i);

                var x = pivotOffset.x - vertex.position.x * invertWidth;
                var y = pivotOffset.y - vertex.position.y * invertHeight;

                vertex.color = Color.Lerp(Color.Lerp(_right, _left, x),
                    Color.Lerp(color, _bottom, y), 0.5f);
    
                vh.SetUIVertex(vertex, i);
            }
        }
    }
}
