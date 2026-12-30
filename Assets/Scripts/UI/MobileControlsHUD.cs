using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using SyriaLiberation.Player;
using SyriaLiberation.Vehicles;

namespace SyriaLiberation.UI
{
    public class MobileControlsHUD : MonoBehaviour
    {
        [Header("المراجع الأساسية")]
        public ThirdPersonController playerController;
        public VehicleInteraction vehicleInteraction;
        public ArcadeSimVehicleController activeVehicle;

        [Header("مجموعات الأزرار")]
        public GameObject onFootGroup;
        public GameObject inVehicleGroup;

        [Header("أزرار المشي")]
        public Button runButton;
        public Button jumpButton;
        public Button enterVehicleButton;

        [Header("أزرار السيارة")]
        public Button gasButton;
        public Button reverseButton;
        public Button brakeButton;
        public Button steerLeftButton;
        public Button steerRightButton;
        public Button exitVehicleButton;

        [Header("أزرار عامة")]
        public Button mapButton;
        public Button pauseButton;
        public Button toggleEditLayoutButton;

        [Header("الأزرار القابلة للسحب")]
        public List<RectTransform> customizableButtons = new();

        public event Action OnMapRequested;
        public event Action OnPauseRequested;

        private bool _isEditingLayout;
        private bool _gasHeld, _reverseHeld, _brakeHeld, _steerLeftHeld, _steerRightHeld;

        private void Awake()
        {
            LoadButtonPositions();
            BindEvents();
        }

        private void Update()
        {
            bool inCar = activeVehicle != null && activeVehicle.isPlayerInside;
            if (onFootGroup) onFootGroup.SetActive(!inCar);
            if (inVehicleGroup) inVehicleGroup.SetActive(inCar);

            if (inCar && !_isEditingLayout)
            {
                float throttle = 0f;
                if (_gasHeld) throttle += 1f;
                if (_reverseHeld) throttle -= 1f;

                float steer = 0f;
                if (_steerLeftHeld) steer -= 1f;
                if (_steerRightHeld) steer += 1f;

                activeVehicle.throttleInput = throttle;
                activeVehicle.steerInput = steer;
                activeVehicle.isBraking = _brakeHeld;
            }
        }

        private void BindEvents()
        {
            if (jumpButton) jumpButton.onClick.AddListener(() => { if (!_isEditingLayout) playerController?.RequestJump(); });
            if (enterVehicleButton) enterVehicleButton.onClick.AddListener(() => { if (!_isEditingLayout) vehicleInteraction?.ToggleVehicle(); });
            if (exitVehicleButton) exitVehicleButton.onClick.AddListener(() => { if (!_isEditingLayout) vehicleInteraction?.ToggleVehicle(); });

            if (mapButton) mapButton.onClick.AddListener(() => { if (!_isEditingLayout) OnMapRequested?.Invoke(); });
            if (pauseButton) pauseButton.onClick.AddListener(() => { if (!_isEditingLayout) OnPauseRequested?.Invoke(); });

            if (toggleEditLayoutButton)
                toggleEditLayoutButton.onClick.AddListener(ToggleLayoutEditing);

            AddHoldListeners(runButton, v => playerController.isRunning = v);
            AddHoldListeners(gasButton, v => _gasHeld = v);
            AddHoldListeners(reverseButton, v => _reverseHeld = v);
            AddHoldListeners(brakeButton, v => _brakeHeld = v);
            AddHoldListeners(steerLeftButton, v => _steerLeftHeld = v);
            AddHoldListeners(steerRightButton, v => _steerRightHeld = v);

            foreach (var rect in customizableButtons)
            {
                if (rect == null) continue;
                var drag = rect.gameObject.GetComponent<DraggableHUDElement>() ?? rect.gameObject.AddComponent<DraggableHUDElement>();
                drag.hud = this;
            }
        }

        private void AddHoldListeners(Button btn, Action<bool> setState)
        {
            if (btn == null) return;
            var trigger = btn.gameObject.GetComponent<EventTrigger>() ?? btn.gameObject.AddComponent<EventTrigger>();

            AddTrigger(trigger, EventTriggerType.PointerDown, () => { if (!_isEditingLayout) setState(true); });
            AddTrigger(trigger, EventTriggerType.PointerUp, () => setState(false));
            AddTrigger(trigger, EventTriggerType.PointerExit, () => setState(false));
        }

        private static void AddTrigger(EventTrigger trigger, EventTriggerType type, Action callback)
        {
            var entry = new EventTrigger.Entry { eventID = type };
            entry.callback.AddListener(_ => callback());
            trigger.triggers.Add(entry);
        }

        public void ToggleLayoutEditing()
        {
            _isEditingLayout = !_isEditingLayout;
            if (!_isEditingLayout)
                SaveButtonPositions();
        }

        public bool IsEditingLayout() => _isEditingLayout;

        public void SaveButtonPositions()
        {
            for (int i = 0; i < customizableButtons.Count; i++)
            {
                var r = customizableButtons[i];
                if (r == null) continue;
                PlayerPrefs.SetFloat($"HUD_X_{i}", r.anchoredPosition.x);
                PlayerPrefs.SetFloat($"HUD_Y_{i}", r.anchoredPosition.y);
            }
            PlayerPrefs.Save();
        }

        public void LoadButtonPositions()
        {
            for (int i = 0; i < customizableButtons.Count; i++)
            {
                var r = customizableButtons[i];
                if (r == null) continue;
                if (PlayerPrefs.HasKey($"HUD_X_{i}") && PlayerPrefs.HasKey($"HUD_Y_{i}"))
                {
                    r.anchoredPosition = new Vector2(
                        PlayerPrefs.GetFloat($"HUD_X_{i}"),
                        PlayerPrefs.GetFloat($"HUD_Y_{i}")
                    );
                }
            }
        }
    }

    public class DraggableHUDElement : MonoBehaviour, IDragHandler
    {
        public MobileControlsHUD hud;
        private RectTransform _rect;

        private void Awake() => _rect = GetComponent<RectTransform>();

        public void OnDrag(PointerEventData eventData)
        {
            if (hud == null || !hud.IsEditingLayout()) return;
            _rect.anchoredPosition += eventData.delta;
        }
    }
}
