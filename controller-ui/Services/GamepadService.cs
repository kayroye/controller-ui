using System;
using System.Collections.Generic;
using System.Threading;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml.Input;
using Windows.Gaming.Input;

namespace controller_ui.Services
{
    public enum SemanticAction
    {
        None,
        Up,
        Down,
        Left,
        Right,
        Accept,
        Back
    }

    public sealed class GamepadService : IDisposable
    {
        private readonly DispatcherQueue _dispatcher;
        private readonly DispatcherQueueTimer _pollTimer;
        private readonly object _lock = new();
        private readonly List<Gamepad> _gamepads = new();

        private GamepadReading _previousReading;

        // Repeat-rate settings (milliseconds)
        private const int InitialDelayMs = 400;
        private const int RepeatIntervalMs = 120;
        private const double DeadzoneRadius = 0.45;

        private SemanticAction _lastDirection = SemanticAction.None;
        private DateTimeOffset _lastDirectionTime = DateTimeOffset.MinValue;
        private bool _directionHeld;

        public event Action<SemanticAction>? ActionTriggered;

        public GamepadService(DispatcherQueue dispatcher)
        {
            _dispatcher = dispatcher;

            Gamepad.GamepadAdded += OnGamepadAdded;
            Gamepad.GamepadRemoved += OnGamepadRemoved;

            // Seed initial gamepads
            lock (_lock)
            {
                foreach (var gp in Gamepad.Gamepads)
                {
                    if (!_gamepads.Contains(gp))
                        _gamepads.Add(gp);
                }
            }

            _pollTimer = _dispatcher.CreateTimer();
            _pollTimer.Interval = TimeSpan.FromMilliseconds(16); // ~60 Hz
            _pollTimer.Tick += PollTick;
            _pollTimer.Start();
        }

        private void OnGamepadAdded(object? sender, Gamepad e)
        {
            lock (_lock)
            {
                if (!_gamepads.Contains(e))
                    _gamepads.Add(e);
            }
        }

        private void OnGamepadRemoved(object? sender, Gamepad e)
        {
            lock (_lock) { _gamepads.Remove(e); }
        }

        private void PollTick(DispatcherQueueTimer sender, object args)
        {
            Gamepad? gamepad;
            lock (_lock)
            {
                if (_gamepads.Count == 0) return;
                gamepad = _gamepads[0];
            }

            var reading = gamepad.GetCurrentReading();

            // Buttons — detect rising edge (just pressed)
            ProcessButton(reading, GamepadButtons.A, SemanticAction.Accept);
            ProcessButton(reading, GamepadButtons.B, SemanticAction.Back);
            ProcessButton(reading, GamepadButtons.DPadUp, SemanticAction.Up);
            ProcessButton(reading, GamepadButtons.DPadDown, SemanticAction.Down);
            ProcessButton(reading, GamepadButtons.DPadLeft, SemanticAction.Left);
            ProcessButton(reading, GamepadButtons.DPadRight, SemanticAction.Right);

            // Left thumbstick → directional with repeat-rate
            ProcessStick(reading);

            _previousReading = reading;
        }

        private void ProcessButton(GamepadReading reading, GamepadButtons button, SemanticAction action)
        {
            bool now = (reading.Buttons & button) == button;
            bool prev = (_previousReading.Buttons & button) == button;

            if (now && !prev)
            {
                ActionTriggered?.Invoke(action);
            }
        }

        private void ProcessStick(GamepadReading reading)
        {
            double x = reading.LeftThumbstickX;
            double y = reading.LeftThumbstickY;

            SemanticAction direction = SemanticAction.None;

            if (x * x + y * y > DeadzoneRadius * DeadzoneRadius)
            {
                // Determine dominant direction
                if (Math.Abs(x) > Math.Abs(y))
                    direction = x > 0 ? SemanticAction.Right : SemanticAction.Left;
                else
                    direction = y > 0 ? SemanticAction.Up : SemanticAction.Down;
            }

            var now = DateTimeOffset.UtcNow;

            if (direction == SemanticAction.None)
            {
                _lastDirection = SemanticAction.None;
                _directionHeld = false;
                return;
            }

            if (direction != _lastDirection)
            {
                // New direction — fire immediately and start hold timer
                _lastDirection = direction;
                _lastDirectionTime = now;
                _directionHeld = false;
                ActionTriggered?.Invoke(direction);
            }
            else
            {
                // Same direction held
                double elapsed = (now - _lastDirectionTime).TotalMilliseconds;

                if (!_directionHeld && elapsed >= InitialDelayMs)
                {
                    _directionHeld = true;
                    _lastDirectionTime = now;
                    ActionTriggered?.Invoke(direction);
                }
                else if (_directionHeld && elapsed >= RepeatIntervalMs)
                {
                    _lastDirectionTime = now;
                    ActionTriggered?.Invoke(direction);
                }
            }
        }

        public void Dispose()
        {
            _pollTimer.Stop();
            Gamepad.GamepadAdded -= OnGamepadAdded;
            Gamepad.GamepadRemoved -= OnGamepadRemoved;
        }
    }
}
