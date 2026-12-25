// FILE:     Lib/Data/ImportCheck.cs
// PURPOSE:  What was found in a file, before and after it is saved: the new
//           records, those that are already there, and the lines with a mistake.
// FILLED BY: Lib/Adapters/ImportAdapter.cs
// USED BY:  Pages/ImportDialog.cs

using System.Collections.Generic;

namespace ComputerShop
{
    // One line of the file with its values.
    internal class ImportLine
    {
        public int Number;              // as shown in Excel, the heading is 1
        public Record Values;
    }

    // Why a line is not added.
    internal class ImportProblem
    {
        public int Line;
        public string Text;
    }

    internal class ImportCheck
    {
        public readonly List<ImportLine> Fresh = new List<ImportLine>();
        public readonly List<ImportProblem> Same = new List<ImportProblem>();
        public readonly List<ImportProblem> Wrong = new List<ImportProblem>();

        // Columns of the file that this program does not know.
        public string[] Ignored = new string[0];

        // How many were saved.
        public int Added;
    }
}
