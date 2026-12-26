// FILE:     Components/Inputs/FilterBar.cs
// PURPOSE:  The "Filters" card above a table: search box, lists, dates and
//           price ranges, a Reset button, and "More" when there are many.
//           Fields move to the next line when the window is narrow.
// EXAMPLE:  new FilterBar("Name or brand", Field.List(...), ...)
// CONNECTS: Field.cs, FieldBox.cs; gives Lib/Data/Filter.cs to the adapter
// USED BY:  Pages/ListPage.cs

using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal class FilterBar : Card, IFitHeight
    {
        // Search and this many filters are always visible.
        private const int AlwaysShown = 4;
        private const string SearchName = "Search";

        private readonly List<FieldBox> boxes = new List<FieldBox>();
        private readonly AppButton reset =
            new AppButton("Reset", ButtonKind.Ghost, Icons.Reset);
        private readonly AppButton more =
            new AppButton("More filters", ButtonKind.Ghost, Icons.Filter);
        private readonly Timer timer = new Timer { Interval = 250 };
        private bool showAll;

        // Raised shortly after the last change.
        public event Action Changed;

        public FilterBar(string searchExample, params Field[] fields)
            : base("Filters", "Show only what you need.")
        {
            if (searchExample != null)      // reports have no search box
            {
                Add(Field.Text(SearchName, SearchName, 0).WithHint(searchExample));
                boxes[0].Field.Glyph = Icons.Search;
            }

            foreach (Field field in fields)
                Add(field);

            reset.Click += (s, e) => Reset();
            more.Click += (s, e) => ToggleMore();
            Controls.Add(reset);

            if (boxes.Count > AlwaysShown)
                Controls.Add(more);

            timer.Tick += (s, e) =>
            {
                timer.Stop();
                Changed();
            };
        }

        private void Add(Field field)
        {
            FieldBox box = new FieldBox(field);
            box.Changed += () =>
            {
                timer.Stop();
                timer.Start();
            };
            boxes.Add(box);
            Controls.Add(box);
        }

        public void LoadChoices()
        {
            foreach (FieldBox box in boxes)
                box.LoadChoices();

            timer.Stop();
        }

        // Wrong input turns red and is not used.
        public Filter Read()
        {
            Filter filter = new Filter();

            foreach (FieldBox box in boxes)
            {
                box.Problem = box.FindProblem();

                if (box.Field.Column == SearchName)
                    filter.Search = (string)box.Value;
                else if (box.Problem == null)
                    filter.With(box.Field.Column, box.Value);
            }

            return filter;
        }

        public bool IsEmpty
        {
            get { return boxes.All(b => b.Value == null); }
        }

        private void Reset()
        {
            foreach (FieldBox box in boxes)
                box.Clear();

            timer.Stop();
            Changed();
        }

        private void ToggleMore()
        {
            Transition.Run(FindForm(), () =>
            {
                showAll = !showAll;
                more.SetText(showAll ? "Fewer filters" : "More filters");
                Refit(this);
                PerformLayout();
            });
        }

        // ---------- Layout ----------

        public int HeightFor(int width)
        {
            return Arrange(width, false);
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);

            if (timer != null)
                Arrange(Width, true);
        }

        // Fills lines from left to right. The search box takes what is left.
        private int Arrange(int width, bool move)
        {
            int inside = width - CardPadding * 2;
            int count = showAll ? boxes.Count : Math.Min(AlwaysShown, boxes.Count);
            int columns = Math.Max(1, Math.Min(count,
                (inside - reset.Width - Gap - Px(60)) / (Px(140) + Gap)));

            if (inside < Px(420))
                columns = 1;

            bool sameLine = columns > 1;
            int column = sameLine
                ? Math.Min(Px(181), (inside - reset.Width - Gap) / columns - Gap)
                : inside;
            int first = sameLine
                ? inside - reset.Width - Gap - (column + Gap) * (columns - 1)
                : inside;
            int top = CardPadding + TitleHeight;

            for (int i = 0; i < boxes.Count; i++)
            {
                int place = i % columns;
                int height = boxes[i].HeightFor(column);

                if (move)
                {
                    boxes[i].Visible = i < count;
                    boxes[i].SetBounds(CardPadding +
                        (place == 0 ? 0 : first + Gap + (place - 1) * (column + Gap)),
                        top, place == 0 ? first : column, height);
                }

                if (i < count - 1 && place == columns - 1)
                    top += Px(20) + ControlHeight + Gap;
            }

            int bottom = top + Px(20) + ControlHeight +
                (boxes.Take(count).Any(b => b.Problem != null) ? Px(20) : 0);
            int buttonTop = sameLine
                ? CardPadding + TitleHeight + Px(20) : bottom + Px(6);

            if (move)
            {
                reset.Location = new Point(sameLine
                    ? width - CardPadding - reset.Width : CardPadding, buttonTop);
                more.Location = new Point(
                    width - CardPadding - more.Width, CardPadding);
            }

            return (sameLine ? bottom : buttonTop + ControlHeight) + CardPadding;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
                timer.Dispose();

            base.Dispose(disposing);
        }
    }
}
