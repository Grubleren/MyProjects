using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FiveHouse
{
    public partial class Form1 : Form
    {
        public class Houses
        {
            public string[][] houses;
            int count;

            public string[][] Init()
            {
                string[][] houses;

                houses = new string[5][];
                //houses[0] = new string[] { "s", "d", "k", "y", "o" };
                //houses[1] = new string[] { "n", "s", "c", "b", "t" };
                //houses[2] = new string[] { "u", "h", "o", "g", "c" };
                //houses[3] = new string[] { "e", "f", "l", "i", "m" };
                //houses[4] = new string[] { "j", "z", "p", "r", "w" };

                houses[0] = new string[] { "s", "n", "u", "e", "j" };
                houses[1] = new string[] { "d", "s", "h", "f", "z" };
                houses[2] = new string[] { "k", "c", "o", "l", "p" };
                houses[3] = new string[] { "y", "b", "g", "i", "r" };
                houses[4] = new string[] { "o", "t", "c", "m", "w" };

                return houses;
            }

            public bool Solution(string[][] houses)
            {
                //if (Condition0(houses) &&
                //    Condition1(houses) &&
                //    Condition2(houses) &&
                //    Condition3(houses) &&
                //    Condition4(houses) &&
                //    Condition5(houses) &&
                //    Condition6(houses) &&
                //    Condition7(houses) &&
                //    Condition8(houses) &&
                //    Condition9(houses) &&
                //    Condition10(houses) &&
                //    Condition11(houses) &&
                //    Condition12(houses) &&
                //    Condition13(houses))
                if (houses == null)
                {
                    Console.WriteLine(houses);
                    return true;
                }
                string[][] newHouses = Permute(houses);

                if (newHouses == null)
                {
                    Console.WriteLine("No solution");
                    return false;
                }

                return Solution(newHouses);
            }

            private string[][] Permute(string[][] houses)
            {
                string[][] first = new string[1][];
                Permute(houses[0], 0);

                if (houses.Length == 1)
                    return first;

                string[][] p = Permute(CopyRest(houses));

                string[][] r = new string[houses.Length][];
                r[0] = first[0];

                for (int i = 0; i < houses.Length - 1; i++)
                    r[i + 1] = p[i];

                return r;

            }

            private void Permute(string[] line, int level)
            {
                string[] x = new string[line.Length];

                if (level == line.Length - 1)
                {
                    for (int i = 0; i < line.Length; i++)
                        Console.Write(line[i]);
                    count++;
                    Console.WriteLine(count);
                    
                    return;
                }

                for (int i = level; i < line.Length; i++)
                {
                    x[0] = line[i];
                    for (int j = 0; j < i; j++)
                        x[j + 1] = line[j];
                    for (int j = i + 1; j < line.Length; j++)
                        x[j] = line[j];
                    Permute(x, level + 1);

                }

            }

            private string[][] CopyRest(string[][] houses)
            {
                string[][] r = new string[houses.Length - 1][];

                for (int i = 0; i < houses.Length - 1; i++)
                    r[i] = houses[i + 1];

                return r;

            }

        }
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Houses houses = new Houses();
            houses.houses = houses.Init();
            houses.Solution(houses.houses);
        }
    }
}

//The Englishman lives in the red house
//The Spaniard owns the dog
//The Norwegian lives in the first house on the left
//Kools are smoked in the yellow house.
//The man who smokes Chesterfields lives in the house next to the man with the fox.
//The Norwegian lives next to the blue house
//The Old Gold smoker owns snails.
//The Lucky Strike smoker drinks orange juice
//The Ukrainian drinks tea
//The Japanese smokes parliaments
//Kools are smoked in the house next to the house where the horse is kept.
//Coffee is drunk in the green house
//The green house is immediately to the right of the ivory house
//Milk is drunk in the middle house.

//The question is then: Where does the zebra live, and in which house do they drink water?
