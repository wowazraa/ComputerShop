// FILE:     Components/Cards/FormPanel.cs
// PURPOSE:  Card as high as its content, for short forms and for texts.
// USED BY:  Components/Docs/Article.cs
// BASED ON: Components/Cards/Card.cs

using System.Windows.Forms;

namespace ComputerShop
{
    internal class FormPanel : Card, IFitHeight
    {
        private readonly Stack form;
        private readonly int widest;

        // widest = very wide inputs and lines are hard to read.
        public FormPanel(string title, string note, Stack form, int widest = 620)
            : base(title, note)
        {
            this.widest = Sizes.Px(widest);
            this.form = form;
            Controls.Add(form);
        }

        public int HeightFor(int width)
        {
            return Padding.Vertical + form.HeightFor(FormWidth(width));
        }

        private int FormWidth(int width)
        {
            return System.Math.Min(widest, width - Padding.Horizontal);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);

            if (form != null)
                form.SetBounds(Padding.Left, Padding.Top,
                    FormWidth(Width), Height - Padding.Vertical);
        }
    }
}
