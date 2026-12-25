// FILE:     Components/Theme/Motion.cs
// PURPOSE:  Small animations of one control: mouse-over, press, focus, tick.
//           Larger changes use Components/Theme/Transition.cs.
// RULES:    Fast start and soft end, never longer than 260 ms. Nothing moves
//           when animations are switched off in Windows.
// BASED ON: Emil Kowalski's advice on interface animation
// USED BY:  Buttons, inputs, scroll bar, Transition.cs

using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace ComputerShop
{
    internal static class Motion
    {
        public const int Hover = 140;
        public const int Press = 120;
        public const int Page = 160;
        public const int Slide = 260;

        // Calls "step" with values from 0 to 1 until the time is over.
        // Returns the timer so that a newer animation can stop this one.
        public static Timer Run(Control owner, int duration, Action<float> step)
        {
            if (!Enabled || !owner.IsHandleCreated)
            {
                step(1);
                return null;
            }

            Stopwatch clock = Stopwatch.StartNew();
            Timer timer = new Timer { Interval = 10 };

            timer.Tick += (s, e) =>
            {
                float time = Math.Min(
                    1f, clock.ElapsedMilliseconds / (float)duration);

                if (time >= 1 || owner.IsDisposed)
                    timer.Dispose();

                if (!owner.IsDisposed)
                    step(EaseOut(time));
            };

            step(0);
            timer.Start();
            return timer;
        }

        public static void Stop(Timer timer)
        {
            if (timer != null)
                timer.Dispose();
        }

        // The curve cubic-bezier(0.23, 1, 0.32, 1): find the point on the
        // curve that belongs to this moment, then return its height.
        public static float EaseOut(float time)
        {
            if (time <= 0 || time >= 1)
                return time <= 0 ? 0 : 1;

            float low = 0, high = 1, t = time;

            for (int i = 0; i < 14; i++)
            {
                if (Curve(t, 0.23f, 0.32f) < time)
                    low = t;
                else
                    high = t;

                t = (low + high) / 2;
            }

            return Curve(t, 1, 1);
        }

        private static float Curve(float t, float a, float b)
        {
            float u = 1 - t;
            return 3 * u * u * t * a + 3 * u * t * t * b + t * t * t;
        }

        // The Windows setting "Show animations".
        public static bool Enabled
        {
            get
            {
                bool on = true;
                SystemParametersInfo(0x1042, 0, ref on, 0);
                return on;
            }
        }

        [DllImport("user32.dll")]
        private static extern bool SystemParametersInfo(
            uint action, uint size, ref bool value, uint flags);
    }

    // A value between 0 and 1 that moves smoothly, for example how strongly
    // the mouse-over colour of a button is shown.
    internal class Fade
    {
        private readonly Control owner;
        private readonly int duration;
        private float target;
        private Timer timer;

        public Fade(Control owner, int duration = Motion.Hover)
        {
            this.owner = owner;
            this.duration = duration;
        }

        public float Value { get; private set; }

        public void To(bool on)
        {
            float start = Value, end = on ? 1 : 0;

            if (target == end)
                return;

            target = end;
            Motion.Stop(timer);
            timer = Motion.Run(owner, duration, t =>
            {
                Value = start + (end - start) * t;
                owner.Invalidate();
            });
        }
    }
}
