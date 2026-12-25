// FILE:     Components/Inputs/IFieldInput.cs
// PURPOSE:  What a larger input must offer, so that FieldBox can use it like a
//           text box. To make a new kind of input, start here.
// USED BY:  Components/Pictures/PictureField.cs, Components/Pick/PickField.cs,
//           Components/Inputs/FieldBox.cs

using System;

namespace ComputerShop
{
    internal interface IFieldInput
    {
        object Value { get; set; }
        bool Locked { set; }

        event Action Changed;

        // Raised with a sentence for the user, for example for a wrong file.
        event Action<string> Failed;
    }
}
