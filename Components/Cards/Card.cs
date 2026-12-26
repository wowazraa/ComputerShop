// FILE:     Components/Cards/Card.cs
// PURPOSE:  White box with round corners that holds a part of a page. Can show
//           a title and a line of explanation at the top.
// EXAMPLE:  new Card("Filters", "Show only what you need.")
// USED BY:  Pages/HomePage.cs
// EXTENDED: StatCard.cs, TableCard.cs, FilterBar.cs, FormCard.cs

using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class Card : Area
    {
        private string title;
        private string note;

        public Card(string title = null, string note = null)
            : base(() => Theme.Surface)
        {
            this.title = title;
            this.note = note;
            Padding = new Padding(CardPadding, CardPadding + TitleHeight,
                CardPadding, CardPadding);
        }

        public Card With(Control content)
        {
            content.Dock = DockStyle.Fill;
            Controls.Add(content);
            return this;
        }

        public string Note
        {
            get { return note; }
            set { note = value; Invalidate(); }
        }

        protected int TitleHeight
        {
            get { return title == null ? 0 : note == null ? Px(26) : Px(46); }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int width = Width - CardPadding * 2;

            g.Clear(Parent == null ? Theme.Canvas : Parent.BackColor);
            Draw.Box(g, ClientRectangle, CardRadius, Theme.Surface, Theme.Border);

            if (title != null)
                Draw.Text(g, title, Theme.Heading,
                    new Rectangle(CardPadding, Px(12), width, Px(20)), Theme.Ink);

            if (note != null)
                Draw.Text(g, note, Theme.Small,
                    new Rectangle(CardPadding, Px(33), width, Px(18)), Theme.Muted);
        }
    }
}
