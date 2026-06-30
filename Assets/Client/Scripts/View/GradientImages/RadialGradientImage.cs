using UnityEngine;
using UnityEngine.UI;

namespace Client.View.GradientImages
{
    public class RadialGradientImage : Image
    {
        [Header("GRADIENT")] 
        [SerializeField, SerializeReference]
        private Color _cornersColor = Color.white;
        [SerializeField, SerializeReference]
        private Vector2 _cornersSize = Vector2.one;
        [SerializeField, SerializeReference]
        private Vector2 _pivotOffset;
        
        
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            base.OnPopulateMesh(vh);
    
            var invertRadiusX = _cornersSize.x / (rectTransform.rect.width * rectTransform.rect.width + rectTransform.rect.height * rectTransform.rect.height) ;
            var invertRadiusY = _cornersSize.y / (rectTransform.rect.width * rectTransform.rect.width + rectTransform.rect.height * rectTransform.rect.height);
            var pivotOffset = _pivotOffset;
            pivotOffset.x *= rectTransform.rect.width;
            pivotOffset.y *= rectTransform.rect.height;
            
            for (int i = 0; i < vh.currentVertCount; i++)
            {
                UIVertex vertex = new UIVertex();
                vh.PopulateUIVertex(ref vertex, i);

                var x = pivotOffset.x - vertex.position.x;
                var y = pivotOffset.y - vertex.position.y;
                var multiplier = x * x * invertRadiusX + y * y * invertRadiusY ;
                vertex.color = Color.Lerp(vertex.color, _cornersColor, multiplier);
    
                vh.SetUIVertex(vertex, i);
            }
        }
    }
}
