using GamePackages.Core;
using NaughtyAttributes;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace GamePackages.InputSystem
{
    public class GuiHit : MonoBehaviour
    {
        [SerializeField]
        GraphicRaycaster[] graphicRaycasters;

        List<RaycastResult> objectUnderPointer = new List<RaycastResult>();
        bool isGuiUnderPointer = false;
        bool valueCalculated = true; //Пропускаем первый кадр

        public bool IsGuiUnderPointer
        {
            get
            {
                if (valueCalculated)
                    return isGuiUnderPointer;

                isGuiUnderPointer = HitGraphic();
                valueCalculated = true;
                return isGuiUnderPointer;
            }
        }

        public static Vector2 GetWorldPoint(Transform transform, Camera gameCamera)
        {
            Canvas canvas = transform.GetComponentInParent<Canvas>();
            if (canvas)
            {
                Camera cam = null;
                if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
                    cam = canvas.worldCamera;

                Vector3 screenPoint = RectTransformUtility.WorldToScreenPoint(cam, transform.position);
                return gameCamera.ScreenPointToWorldPointOnPlane(screenPoint, Plaine.XY);
            }
            else
            {
                return transform.position;
            }
        }

        public static Vector3 WorldPointToCanvasWorldPoint(Vector3 worldPosition, RectTransform targetRectTransform, Camera gameCamera)
        {
            Canvas canvas = targetRectTransform.GetComponentInParent<Canvas>();
            if (canvas)
            {
                Camera cam = null;
                if (canvas.renderMode == RenderMode.ScreenSpaceCamera)
                    cam = canvas.worldCamera;

                // 1. Переводим мировую позицию в экранную через игровую камеру
                Vector2 screenPoint = gameCamera.WorldToScreenPoint(worldPosition);

                // 2. Переводим экранную точку в мировую точку на плоскости Canvas
                RectTransformUtility.ScreenPointToWorldPointInRectangle(
                    targetRectTransform,
                    screenPoint,
                    cam,
                    out Vector3 canvasWorldPoint
                );

                return canvasWorldPoint;
            }
            else
            {
                return worldPosition;
            }
        }


        bool HitGraphic()
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            PointerEventData pointEvent = new PointerEventData(null);
            pointEvent.position = mousePos;

            foreach (var raycaster in graphicRaycasters)
            {
                objectUnderPointer.Clear();
                raycaster.Raycast(pointEvent, objectUnderPointer);
                if (objectUnderPointer.Count > 0)
                    return true;
            }

            return false;
        }

        void LateUpdate()
        {
            valueCalculated = false;
        }

        [SerializeField] Camera gameCamera;
        [SerializeField] Transform rectGui;
        [SerializeField] Transform objectToReplace;

        [Button]
        void TestGetWorldPoint()
        {
            objectToReplace.position = GetWorldPoint(rectGui, gameCamera);
        }

        [Button]
        public void DisableRaycastTargets()
        {
#if UNITY_EDITOR
            Graphic[] graphics = GetComponentsInChildren<Graphic>(true);
            int disabledCount = 0;

            foreach (Graphic graphic in graphics)
            {
                // Пропускаем, если Raycast Target уже выключен
                if (!graphic.raycastTarget)
                    continue;

                // Оставляем включённым, если на этом же объекте висит кнопка, слайдер и т.п.
                //if (graphic.GetComponent<Selectable>() != null)
                //   continue;

                graphic.raycastTarget = false;
                disabledCount++;

                // Помечаем объект изменённым, чтобы Unity сохранила изменения в сцене/префабе
                UnityEditor.EditorUtility.SetDirty(graphic);
            }

            Debug.Log($"Отключено RaycastTarget: {disabledCount}");
#endif
        }
    }
}