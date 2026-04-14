using SurvivorGame;
using UnityEngine;
using UnityEngine.Events;

namespace ToolKit.InputKit
{
    public interface IInputManager
    {
        InputType ActiveInput { get; }
        InputAsset InputAsset { get; }

        Vector2 MovementValue { get; }

        event UnityAction<InputType, InputType> onInputChanged;
    }
}