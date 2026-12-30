using System;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace SyriaLiberation.UI
{
    public static class ArabicRTLHelper
    {
        public static bool ContainsArabic(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            foreach (char c in text)
            {
                if ((c >= 0x0600 && c <= 0x06FF) || (c >= 0x0750 && c <= 0x077F))
                    return true;
            }
            return false;
        }

        // عكس بسيط للأسطر كبديل أولي عند عدم توفر مكتبة تشكيل خارجية
        public static string ReverseLinesForLegacyUI(string input)
        {
            if (string.IsNullOrEmpty(input)) return input;
            string[] lines = input.Replace("\r\n", "\n").Split('\n');
            var sb = new StringBuilder(input.Length);

            for (int i = 0; i < lines.Length; i++)
            {
                char[] chars = lines[i].ToCharArray();
                Array.Reverse(chars);
                sb.Append(chars);
                if (i < lines.Length - 1) sb.Append('\n');
            }
            return sb.ToString();
        }

        public static void ApplyToLegacyText(Text target, string arabicText, bool reverseFallback = false)
        {
            if (target == null) return;
            target.alignment = TextAnchor.MiddleRight;
            target.text = reverseFallback ? ReverseLinesForLegacyUI(arabicText) : arabicText;
        }
    }
}
