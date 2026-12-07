using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEngine.RectTransform;
using static UnityEngine.UI.ContentSizeFitter;

namespace BlanketGhost.Tools
{
    /// <summary>
    /// Resizes a RectTransform to its layout's min or preferred size, like <see cref="ContentSizeFitter"/>,
    /// but sizes the child adjusters first so nested content resolves inside-out.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    public class ContentSizeAdjuster : UIBehaviour
    {
        private static readonly WaitForEndOfFrame waitForEndOfFrame = new WaitForEndOfFrame();

        [SerializeField] private bool autoAdjustOnEnable = true;
        [SerializeField] private FitMode horizontalFit = FitMode.Unconstrained;
        [SerializeField] private FitMode verticalFit = FitMode.Unconstrained;
        [SerializeField] private List<ContentSizeAdjuster> childAdjusters = new List<ContentSizeAdjuster>();

        [NonSerialized] private RectTransform cachedRectTransform;
        private Coroutine pendingAdjust;
        private bool adjustRequested;

        private RectTransform rectTransform
        {
            get
            {
                if (cachedRectTransform == null)
                    cachedRectTransform = GetComponent<RectTransform>();
                return cachedRectTransform;
            }
        }

        /// <summary>Adjust automatically every time the component is enabled.</summary>
        public bool AutoAdjustOnEnable { get => autoAdjustOnEnable; set => autoAdjustOnEnable = value; }

        /// <summary>How the width is controlled. Unconstrained leaves the width alone.</summary>
        public FitMode HorizontalFit { get => horizontalFit; set => horizontalFit = value; }

        /// <summary>How the height is controlled. Unconstrained leaves the height alone.</summary>
        public FitMode VerticalFit { get => verticalFit; set => verticalFit = value; }

        /// <summary>Adjusters sized before this one. Each child adjusts its own subtree.</summary>
        public List<ContentSizeAdjuster> ChildAdjusters { get => childAdjusters; set => childAdjusters = value; }

        protected override void OnEnable()
        {
            base.OnEnable();

            // Also catch up on a request made while the object was inactive.
            if (autoAdjustOnEnable || adjustRequested)
                AdjustContentSize();
        }

        protected override void OnDisable()
        {
            // Coroutines keep running on a disabled component, so stop it here; adjustRequested resumes it on enable.
            if (pendingAdjust != null)
            {
                StopCoroutine(pendingAdjust);
                pendingAdjust = null;
            }

            base.OnDisable();
        }

        protected override void OnRectTransformDimensionsChange()
        {
            AdjustContentSize();
        }

        /// <summary>
        /// Adjusts at the end of the frame, after the rest of the UI has updated.
        /// Repeated calls in one frame run once. If the component is inactive, it runs when it is next enabled.
        /// Coroutines do not run in Edit mode; use <see cref="AdjustContentSizeImmediate"/> there.
        /// </summary>
        public void AdjustContentSize()
        {
            adjustRequested = true;

            if (!isActiveAndEnabled)
                return;

            if (pendingAdjust != null)
                StopCoroutine(pendingAdjust);

            pendingAdjust = StartCoroutine(AdjustAtEndOfFrame());
        }

        /// <summary>Adjusts both axes now, child adjusters first. Works in Edit mode.</summary>
        public void AdjustContentSizeImmediate()
        {
            AdjustContentSize(0);
            AdjustContentSize(1);
        }

        private IEnumerator AdjustAtEndOfFrame()
        {
            yield return waitForEndOfFrame;

            pendingAdjust = null;
            adjustRequested = false;
            AdjustContentSizeImmediate();
        }

        private void AdjustContentSize(int axis)
        {
            if (childAdjusters != null)
            {
                foreach (ContentSizeAdjuster adjuster in childAdjusters)
                {
                    if (adjuster != null)
                        adjuster.AdjustContentSize(axis);
                }
            }

            FitMode fitting = axis == 0 ? horizontalFit : verticalFit;

            if (fitting == FitMode.Unconstrained)
                return;

            LayoutRebuilder.ForceRebuildLayoutImmediate(rectTransform);

            float size = fitting == FitMode.MinSize
                ? AdjusterLayoutUtility.GetMinSize(rectTransform, axis)
                : AdjusterLayoutUtility.GetPreferredSize(rectTransform, axis);

            rectTransform.SetSizeWithCurrentAnchors((Axis)axis, size);
        }

        /// <summary>
        /// Fills <see cref="ChildAdjusters"/> with the nearest adjusters below this one, including inactive ones.
        /// Adjusters nested under another adjuster are left to that adjuster.
        /// </summary>
        public void GetChildAdjusters()
        {
            if (childAdjusters == null)
                childAdjusters = new List<ContentSizeAdjuster>();

            childAdjusters.Clear();
            CollectChildAdjusters(transform);
        }

        private void CollectChildAdjusters(Transform parent)
        {
            foreach (Transform child in parent)
            {
                if (child.TryGetComponent(out ContentSizeAdjuster adjuster))
                    childAdjusters.Add(adjuster);
                else
                    CollectChildAdjusters(child);
            }
        }
    }
}
