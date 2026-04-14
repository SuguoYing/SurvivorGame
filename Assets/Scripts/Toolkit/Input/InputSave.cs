using ToolKit.Save;
using UnityEngine;

namespace ToolKit.InputKit
{
    public class InputSave : ISave
    {
        [SerializeField] InputType activeInput;

        public InputType ActiveInput { get => activeInput; set => activeInput = value; }

        public void Flush()
        {

        }
    }
}