using System;
using System.Linq;
using System.Collections.Generic;

namespace Corridor
{
    public enum Category { None, Physical, Mental, Social }
    public class Check
    {
        public List<int> Rolls = new List<int>();
        public int Dice, Hits, Bonus;
        public bool AutomaticFailure;
        public bool BonusVoid => Hits == 0 && Bonus > 0;
        public int Total => Hits == 0 ? 0 : Math.Max(0, Hits + Bonus);

        public static Check Roll(Func<int> d10, int attribute, int skill,
            Category category = Category.None, int extraDice = 0, int extraSuccess = 0)
        {
            if (category == Category.Mental && skill <= 0)
                return new Check { AutomaticFailure = true };
            var c = new Check { Dice = Math.Max(1, attribute + skill + extraDice) };
            for (int i = 0; i < c.Dice; i++)
            {
                int face;
                do {
                    face = d10();
                    if (face < 1 || face > 10) throw new ArgumentOutOfRangeException(nameof(d10));
                    c.Rolls.Add(face);
                    if (face >= 8) c.Hits++;
                } while (face == 10);
            }
            c.Bonus = extraSuccess;
            if (attribute >= 6) c.Bonus += 1 + (attribute - 6) / 5;
            if (skill >= 5) c.Bonus += 1 + (skill - 5) / 2;
            if (skill <= 0 && category == Category.Physical) c.Bonus--;
            if (skill <= 0 && category == Category.Social) c.Bonus -= 2;
            return c;
        }
    }

    public class Actor
    {
        public readonly string Name;
        public readonly int Initiative;
        public readonly double Interval;
        public double Value;
        public int Turns;
        public int HP;
        public Actor(string name, int speed, int initiative, int hp)
        {
            Name = name;
            HP = hp;
            Initiative = initiative;
            Interval = 1000d / Math.Max(1, speed);
            Value = Interval - initiative;
        }
        public Actor Copy() => (Actor)MemberwiseClone();
    }

    public class Timeline
    {
        readonly Actor[] actors;
        public Timeline(params Actor[] units) { actors = units; }
        public Actor Advance()
        {
            Actor next = null;
            foreach (var a in actors)
            {
                if (a.HP <= 0) continue;
                if (next == null || a.Value < next.Value - .001 ||
                    (Math.Abs(a.Value - next.Value) <= .001 && a.Initiative > next.Initiative))
                    next = a;
            }
            if (next != null) { next.Value += next.Interval; next.Turns++; }
            return next;
        }
        public IEnumerable<string> Preview(int count)
        {
            var sim = new Timeline(actors.Select(a => a.Copy()).ToArray());
            for (int i = 0; i < count; i++)
            {
                var a = sim.Advance();
                if (a == null) yield break;
                yield return a.Name;
            }
        }
    }
}
