// FILE:     Components/Inputs/FormCard.cs
// PURPOSE:  Shows one section of a form: title, step "1 / 2", groups with a
//           line between them, and the fields in two columns. In a narrow
//           window the fields stand below each other.
// CONNECTS: Components/Inputs/FieldBox.cs, Components/Layout/ScrollArea.cs
// USED BY:  Pages/EditPage.Layout.cs
// BASED ON: Components/Cards/Card.cs

using System.Drawing;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    // One step of a form. Heading fields start a new group.
    internal class Section
    {
        public string Name, Note, Glyph;
        public Field[] Fields;

        public Section(string name, string glyph, string note, params Field[] fields)
        {
            Name = name;
            Glyph = glyph;
            Note = note;
            Fields = fields;
        }
    }

    internal class FormCard : Card
    {
        private readonly Section section;
        private readonly string step;

        // step = "1 / 2", or "" when there is only one section.
        public FormCard(Section section, FieldBox[] boxes, string step)
        {
            this.section = section;
            this.step = step;
            Padding = new Padding(1, Px(72), 1, Px(8));

            FormBody body = new FormBody { Padding = Space(20, 18, 20, 16) };
            for (int i = 0; i < boxes.Length; i++)
                body.Controls.Add(boxes[i] ??
                    (Control)new GroupTitle(section.Fields[i], i > 0));

            Controls.Add(new ScrollArea(body));
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            int width = Width - Px(110);

            Draw.Text(g, section.Name, Theme.Subtitle,
                new Rectangle(Px(20), Px(15), width, Px(24)), Theme.Ink);
            Draw.Text(g, section.Note, Theme.Small,
                new Rectangle(Px(20), Px(40), width, Px(18)), Theme.Muted);
            Draw.Fill(g, new Rectangle(1, Px(71), Width - 2, 1), Theme.Border);

            if (step == "")
                return;

            Rectangle pill = new Rectangle(Width - Px(62), Px(16), Px(42), Px(22));
            Draw.Box(g, pill, Px(11), Theme.SurfaceMuted, Theme.SurfaceMuted);
            Draw.Text(g, step, Theme.SmallMedium, pill, Theme.Muted, Align.Center);
        }

        // ---------- Fields in one or two columns ----------

        private class FormBody : Area, IFitHeight
        {
            public int HeightFor(int width)
            {
                return Arrange(width, false);
            }

            protected override void OnLayout(LayoutEventArgs e)
            {
                base.OnLayout(e);
                Arrange(Width, true);
            }

            private int Arrange(int width, bool move)
            {
                int inside = width - Padding.Horizontal;
                bool two = inside >= Px(480);
                int half = two ? (inside - Px(14)) / 2 : inside;
                int top = Padding.Top, column = 0, line = 0;

                foreach (Control control in Controls)
                {
                    FieldBox box = control as FieldBox;
                    bool wide = !two || box == null || box.Field.Wide;

                    if (wide && column == 1)
                    {
                        top += line + Px(12);
                        column = line = 0;
                    }

                    int own = wide ? inside : half;
                    int height = HeightOf(control, own);

                    if (move)
                        control.SetBounds(Padding.Left + column * (half + Px(14)),
                            top, own, height);

                    line = System.Math.Max(line, height);

                    if (wide || column == 1)
                    {
                        top += line + Px(12);
                        column = line = 0;
                    }
                    else
                        column = 1;
                }

                return top + line + Padding.Bottom;
            }
        }

        private class GroupTitle : Area
        {
            private readonly Field field;
            private readonly int above;

            public GroupTitle(Field field, bool lineAbove)
            {
                this.field = field;
                above = lineAbove ? Px(26) : 0;
                Height = above + Px(40);
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                if (above > 0)
                    Draw.Fill(e.Graphics,
                        new Rectangle(0, Px(6), Width, 1), Theme.Border);

                Draw.Text(e.Graphics, field.Label, Theme.Heading,
                    new Rectangle(0, above, Width, Px(20)), Theme.Ink);
                Draw.Text(e.Graphics, field.Note, Theme.Small,
                    new Rectangle(0, above + Px(20), Width, Px(18)), Theme.Muted);
            }
        }
    }
}
