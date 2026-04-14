using ToolKit.EventSystem;
using ToolKit.InputKit;

namespace ToolKit
{
    public class InputTypeChangeEvent:GameEventBase
    {
        public InputType OldType { get; set; }
        public InputType NewType { get; set; }
        public InputTypeChangeEvent(InputType oldType, InputType newType)
        {
            OldType = oldType;
            NewType = newType;
        }
    }
}