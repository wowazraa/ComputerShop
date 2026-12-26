// FILE:     Pages/EditPage.Layout.cs
// PURPOSE:  Draws the edit page: bar on top, list of sections on the left,
//           the form on the right with Back and Next below it.
// PART OF:  Pages/EditPage.cs (the behaviour is there)
// CONNECTS: Components/Layout/TopBar.cs, Components/Inputs/FormCard.cs,
//           Components/Buttons/NavButton.cs

using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using static ComputerShop.Sizes;

namespace ComputerShop
{
    internal partial class EditPage
    {
        private FormCard[] cards;
        private NavButton[] steps;
        private Area body;
        private int current;

        protected override void Build()
        {
            string action = (IsNew ? "New " : canSave ? "Edit " : "View ") + module.One;
            string item = IsNew ? "" : row[module.TitleColumn].ToString();

            AppButton cancel = new AppButton(
                canSave ? "Cancel" : "Close", ButtonKind.Ghost);
            cancel.Click += (s, e) => Cancel();

            AppButton save = new AppButton(
                "Save " + module.One, ButtonKind.Primary, Icons.Check);
            save.Click += (s, e) => Save();

            body = new Area { Dock = DockStyle.Fill };
            BuildSections();
            body.Layout += (s, e) => Arrange();

            Controls.Add(body);
            Controls.Add(new TopBar(module.Name, action, item, Cancel, canSave
                ? new Control[] { save, cancel } : new Control[] { cancel }));
        }

        private void BuildSections()
        {
            Section[] sections = module.Form;
            cards = new FormCard[sections.Length];
            steps = new NavButton[sections.Length];

            for (int i = 0; i < sections.Length; i++)
            {
                int index = i;
                bool many = sections.Length > 1;

                cards[i] = new FormCard(sections[i], boxes[i],
                    many ? (i + 1) + " / " + sections.Length : "")
                {
                    Visible = i == 0
                };

                if (many)
                    cards[i].Controls.Add(BuildFooter(i));

                steps[i] = new NavButton(sections[i].Name, sections[i].Glyph);
                steps[i].Click += (s, e) => ShowSection(index);
                steps[i].Selected = i == 0;
                body.Controls.Add(steps[i]);
                body.Controls.Add(cards[i]);
            }
        }

        private Control BuildFooter(int index)
        {
            Area footer = new Area { Dock = DockStyle.Bottom, Height = Px(50) };
            footer.Paint += (s, e) => Draw.Fill(e.Graphics,
                new Rectangle(0, 0, footer.Width, 1), Theme.Border);

            if (index > 0)
            {
                AppButton back = new AppButton(
                    "Back", ButtonKind.Secondary, Icons.Back)
                {
                    Location = new Point(Px(20), Px(12))
                };
                back.Click += (s, e) => ShowSection(index - 1);
                footer.Controls.Add(back);
            }

            if (index < cards.Length - 1)
            {
                AppButton next = new AppButton("Next: " +
                    module.Form[index + 1].Name, ButtonKind.Secondary, Icons.Next)
                {
                    IconRight = true
                };
                next.Click += (s, e) => ShowSection(index + 1);
                footer.Controls.Add(next);
                footer.Layout += (s, e) => next.Location = new Point(
                    footer.Width - next.Width - Px(20), Px(12));
            }

            return footer;
        }

        // In a narrow window only the form stays; Back and Next still work.
        private void Arrange()
        {
            bool showSteps = cards.Length > 1 && body.Width >= Px(760);
            int left = PagePadding + (showSteps ? Px(220) : 0);

            for (int i = 0; i < cards.Length; i++)
            {
                steps[i].Visible = showSteps;
                steps[i].SetBounds(PagePadding, PagePadding + i * Px(40),
                    Px(200), NavHeight);
                cards[i].SetBounds(left, PagePadding,
                    body.Width - left - PagePadding,
                    body.Height - PagePadding * 2);
            }
        }

        private void ShowSection(int index)
        {
            if (index == current)
                return;

            Transition.Run(body, () =>
            {
                cards[index].Visible = true;
                cards[current].Visible = false;
                steps[current].Selected = false;
                steps[index].Selected = true;
                current = index;
                FocusFirst();
            }, Transition.Along(current, index, false));
        }

        // Puts the cursor into the first input of the open section.
        public void FocusFirst()
        {
            FieldBox first = boxes[current].FirstOrDefault(
                b => b != null && b.Input.CanSelect);
            if (first != null)
                first.Input.Focus();
        }

        // Green tick for each section that is used and has no mistakes.
        private void ShowProgress()
        {
            for (int i = 0; i < steps.Length; i++)
            {
                FieldBox[] inputs = boxes[i].Where(b => b != null).ToArray();
                steps[i].Complete = inputs.Any(b => b.HasValue) &&
                                    inputs.All(b => b.FindProblem() == null);
            }
        }
    }
}
