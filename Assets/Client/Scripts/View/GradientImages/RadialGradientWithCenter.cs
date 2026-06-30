using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Sprites;

namespace Client.View.GradientImages
{
    /// <summary>
    /// expected to draw a perfect circle, but apparently impossible due to fragment shader specifics
    /// </summary>
    public class RadialGradientWithCenter : Image
    {
        [Header("GRADIENT")] 
        [SerializeField, SerializeReference]
        private Color _cornersColor = Color.white;
        [SerializeField, SerializeReference]
        private Vector2 _circlePos;
        
        
        protected override void OnPopulateMesh(VertexHelper vh)
        {
            var r = GetPixelAdjustedRect();
            var v = new Vector4(r.x, r.y, r.x + r.width, r.y + r.height);
            var uv = (sprite != null) ? DataUtility.GetOuterUV(sprite) : Vector4.zero;
            
            vh.Clear();

            
            var circlePos = new Vector3(Mathf.Lerp(v.x, v.z, _circlePos.x), Mathf.Lerp(v.y, v.w, _circlePos.y));

            vh.AddVert(new Vector3(v.x, v.y), _cornersColor, new Vector2(uv.x, uv.y));
            vh.AddVert(new Vector3(v.x, v.w), _cornersColor, new Vector2(uv.x, uv.w));
            vh.AddVert(new Vector3(v.z, v.w), _cornersColor, new Vector2(uv.z, uv.w));
            vh.AddVert(new Vector3(v.z, v.y), _cornersColor, new Vector2(uv.z, uv.y));
            
            // 4. center vertex
            vh.AddVert(circlePos,
                color, 
                new Vector2(Mathf.Lerp(uv.x, uv.z, _circlePos.x), Mathf.Lerp(uv.y, uv.w, _circlePos.y)));

            vh.AddTriangle(0, 1, 4);
            vh.AddTriangle(1, 2, 4);
            vh.AddTriangle(2, 3, 4);
            vh.AddTriangle(3, 0, 4);
        }
    }
}
