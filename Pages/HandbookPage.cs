// FILE:     Pages/HandbookPage.cs
// PURPOSE:  The documentation of the program, inside the program: articles on
//           the left, the open article on the right.
// OPENED BY: Modules/ModuleCatalog.cs
// CONNECTS: Lib/Tools/Handbook.cs (the texts), Components/Docs/Article.cs (the cards)

using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class HandbookPage : PageBase
    {
        private readonly HandbookArticle[] articles = Handbook.Read();
        private readonly Area body = new Area { Dock = DockStyle.Fill };
        private readonly PageHeader header = new PageHeader("Handbook",
            "How this program is built, and how to work on it.");
        private NavButton[] items;
        private FieldBox choice;            // replaces the items when small
        private ScrollArea reader;
        private int current = -1;

        protected override void Build()
        {
            items = articles.Select(a =>
                new NavButton(a.Title, Icons.ByName(a.IconName))).ToArray();
            choice = new FieldBox(Field.List("Article", "Article",
                articles.Select(a => a.Title).ToArray()));
            choice.Changed += () => Open(Array.FindIndex(
                articles, a => a.Title == choice.Value as string));

            for (int i = 0; i < items.Length; i++)
            {
                int index = i;
                items[i].Click += (s, e) => Open(index);
            }

            body.Controls.Add(header);
            body.Controls.Add(choice);
            body.Controls.AddRange(items);
            body.Layout += (s, e) => Arrange();
            Controls.Add(body);
        }

        protected override void LoadData()
        {
            if (articles.Length == 0)
                throw new InvalidOperationException(
                    "The folder Handbook is missing next to the program.");

            Open(0);
        }

        private void Open(int index)
        {
            if (index < 0 || index == current)
                return;

            Rectangle place = reader == null ? Rectangle.Empty : reader.Bounds;

            Transition.Run(body, place, () =>
            {
                ScrollArea old = reader;
                reader = new ScrollArea(new Article(articles[index].Text)
                {
                    Padding = new Padding(0, 0, PagePadding, PagePadding)
                })
                { Dock = DockStyle.None };

                if (current >= 0)
                    items[current].Selected = false;

                items[index].Selected = true;
                current = index;
                choice.Value = articles[index].Title;
                body.Controls.Add(reader);

                if (old != null)
                    old.Dispose();
            }, Transition.Along(current, index, true));
        }

        private void Arrange()
        {
            int top = PagePadding + header.Height + Gap;
            bool wide = body.Width >= Px(760) &&
                body.Height >= top + items.Length * Px(40);
            int left = PagePadding + (wide ? Px(220) : 0);
            header.SetBounds(PagePadding, PagePadding,
                body.Width - PagePadding * 2, header.Height);

            for (int i = 0; i < items.Length; i++)
            {
                items[i].Visible = wide;
                items[i].SetBounds(PagePadding, top + i * Px(40), Px(200), NavHeight);
            }

            choice.Visible = !wide;
            choice.SetBounds(PagePadding, top,
                body.Width - PagePadding * 2, choice.HeightFor(0));

            if (!wide)
                top += choice.Height + Gap;

            // The scroll bar lies in the empty margin on the right.
            if (reader != null)
                reader.SetBounds(left, top, body.Width - left, body.Height - top);
        }
    }
}
