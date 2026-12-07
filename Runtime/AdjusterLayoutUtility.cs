using System;
using UnityEngine;
using UnityEngine.Pool;
using UnityEngine.UI;

namespace BlanketGhost.Tools
{
    /// <summary>
    /// Reads min and preferred sizes the same way as <see cref="UnityEngine.UI.LayoutUtility"/>, with one difference:
    /// disabled layout elements are not skipped, so content under an inactive object can still be measured.
    /// </summary>
    internal static class AdjusterLayoutUtility
    {
        /// <summary>Min width (axis 0) or min height (axis 1).</summary>
        public static float GetMinSize(RectTransform rect, int axis)
        {
            return axis == 0 ? GetMinWidth(rect) : GetMinHeight(rect);
        }

        /// <summary>Preferred width (axis 0) or preferred height (axis 1), never less than the min size.</summary>
        public static float GetPreferredSize(RectTransform rect, int axis)
        {
            return axis == 0 ? GetPreferredWidth(rect) : GetPreferredHeight(rect);
        }

        public static float GetMinWidth(RectTransform rect)
        {
            return GetLayoutProperty(rect, e => e.minWidth, 0);
        }

        public static float GetMinHeight(RectTransform rect)
        {
            return GetLayoutProperty(rect, e => e.minHeight, 0);
        }

        public static float GetPreferredWidth(RectTransform rect)
        {
            return Mathf.Max(GetLayoutProperty(rect, e => e.minWidth, 0), GetLayoutProperty(rect, e => e.preferredWidth, 0));
        }

        public static float GetPreferredHeight(RectTransform rect)
        {
            return Mathf.Max(GetLayoutProperty(rect, e => e.minHeight, 0), GetLayoutProperty(rect, e => e.preferredHeight, 0));
        }

        /// <summary>
        /// Picks the value from the highest-priority <see cref="ILayoutElement"/> on the object,
        /// taking the largest value on a tie and ignoring negative values.
        /// </summary>
        public static float GetLayoutProperty(RectTransform rect, Func<ILayoutElement, float> property, float defaultValue)
        {
            if (rect == null)
                return 0;

            float result = defaultValue;
            int maxPriority = int.MinValue;
            var components = ListPool<Component>.Get();
            rect.GetComponents(typeof(ILayoutElement), components);

            foreach (Component component in components)
            {
                // UnityEngine.UI.LayoutUtility skips disabled behaviours here; this version keeps them on purpose.
                var layoutElement = (ILayoutElement)component;

                int priority = layoutElement.layoutPriority;
                if (priority < maxPriority)
                    continue;

                float value = property(layoutElement);
                if (value < 0)
                    continue;

                if (priority > maxPriority)
                {
                    result = value;
                    maxPriority = priority;
                }
                else if (value > result)
                {
                    result = value;
                }
            }

            ListPool<Component>.Release(components);
            return result;
        }
    }
}
