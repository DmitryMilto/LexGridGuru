// WARNING: Do not modify! Generated file.

namespace UnityEngine.Purchasing.Security {
    public class GooglePlayTangle
    {
        private static byte[] data = System.Convert.FromBase64String("pCeA4Q6iQJ0od+f/QZz/aSQYGuhcxQdZvwrjkTru+YyIujs4FjrAOWROyC0u8tcklI8hUfHjd157yZBq2bPUr9toCJu2zDH0rYLiPqhrtl0qXbbPQvVCM0oEMenifF2HsqrePfJAw+Dyz8TL6ESKRDXPw8PDx8LB5uDryweseOSkFpTnx9wz3d0JbzNAw83C8kDDyMBAw8PCLhbOWLK2SaPfZ8FZJINH8/0h7M1uLvMyoV3JvT+5x0ZzogIhCk767FYXW+9rakURKDVu0II3SLG3vwuGqFz5DlgswKg2pw9Z7fmIQ+hUwY9+MWfMy5PrOvMh34BuFTruuM4f3+algL8Y0vYBlG983qzPO0sd9DwnAw+o65SYFsYzyV56KlUx0cDBw8LD");
        private static int[] order = new int[] { 5,8,12,4,4,5,7,8,8,12,12,13,12,13,14 };
        private static int key = 194;

        public static readonly bool IsPopulated = true;

        public static byte[] Data() {
        	if (IsPopulated == false)
        		return null;
            return Obfuscator.DeObfuscate(data, order, key);
        }
    }
}
