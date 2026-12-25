// FILE:     Components/Layout/Area.cs
// PURPOSE:  Empty panel without flicker, the parent of all other containers.
//           It asks for its colour each time it is drawn, so it follows light
//           and dark mode by itself.
// EXAMPLE:  new Area(() => Theme.Sidebar)
// EXTENDED: Card, Stack, CardGrid, ScrollArea, FieldBox, PageBase ...

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace ComputerShop
{
    // For controls whose height depends on the width they get, for example
    // because fields move to a second line.
    internal interface IFitHeight
    {
        int HeightFor(int width);
    }

    internal class Area : Panel
    {
        private readonly Func<Color> color;

        // Without a colour the area looks like its parent.
        public Area(Func<Color> color = null)
        {
            this.color = color;
            Margin = Padding.Empty;
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw, true);
        }

        public override Color BackColor
        {
            get { return color == null ? base.BackColor : color(); }
            set { base.BackColor = value; }
        }

        // Call this when the needed height of a control has changed.
        public static void Refit(Control control)
        {
            List<Control> parents = new List<Control>();

            for (Control c = control.Parent; c != null; c = c.Parent)
            {
                if (c is Area)
                    parents.Insert(0, c);

                if (c is ScrollArea)
                    break;
            }

            // From the outside to the inside.
            foreach (Control parent in parents)
                parent.PerformLayout();
        }

        protected static int HeightOf(Control control, int width)
        {
            IFitHeight fit = control as IFitHeight;
            return fit == null ? control.Height : fit.HeightFor(width);
        }
    }
}
