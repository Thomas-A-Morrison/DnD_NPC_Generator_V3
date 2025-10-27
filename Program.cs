// Program:    DnD_NPC_Generator_V3
// Date:       27 OCT 2025
// Programmer: Thomas A. Morrison

using System;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
namespace DnD_NPC_Generator_V3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("This program rolls the stats for basic, non-elite Dungeons & Dragons NPCs: Adepts, Commoners, Experts, and Warriors.\n");
            Console.WriteLine("For each of the six attributes, it uses the sum of three six-sided dice, weighted toward mean value,");
            Console.WriteLine("  meaning that the result of each die can be 2, 3, 3, 4, 4, or 5, giving each attribute a range of 6-15.\n");
            Console.WriteLine("This program assigns a random, gender-appropriate given name from a bank of Old English given names: 100 male and 100 female.\n");
            Console.WriteLine("This program also assigns a random surname to the NPC from a bank of 100 Old English surnames.\n");
            Console.WriteLine("This program determines the NPC's level, using the following assumptions:");
            Console.WriteLine("  10% of Commoners would advance to the next level.");
            Console.WriteLine("  25% of Adepts, Experts, and Warriors would advance to the next level.\n");

            string[] gender = { "Female", "Male" };

            string[,] firstNames =
            {
                {
                    "Aelina", "Agnes", "Aislinn", "Aldith", "Althea", "Alyson", "Amelina", "Anais", "Anne", "Amicia",
                    "Ariana", "Arvina", "Athelina", "Audrey", "Augusta", "Barbetta", "Basilia", "Beatrix", "Berta", "Beverly",
                    "Blanche", "Brea", "Brenda", "Bridget", "Cady", "Cassandra", "Catelin", "Cecily", "Celestria", "Clare",
                    "Colleta", "Dameta", "Dassella", "Delia", "Denise", "Demelza", "Dulcia", "Ebete", "Edeva", "Edith",
                    "Eglenti", "Elaine", "Eleanor", "Elizabeth", "Elysande", "Emeline", "Emma", "Ethel", "Eva", "Evaine",
                    "Felicia", "Floria", "Genevieve", "Gisela", "Golda", "Gracia", "Gwendolyn", "Gundred", "Hawisia", "Hazel",
                    "Helewisa", "Holly", "Ida", "Isabeau", "Isemay", "Isolda", "Ivy", "Janet", "Joan", "Joyce",
                    "Justina", "Kyla", "Laudine", "Lavina", "Legarda", "Leticia", "Lillian", "Lindsay", "Linota", "Lucy",
                    "Mabella", "Maida", "Margaret", "Marion", "Matilda", "Maude", "Milicent", "Misty", "Nara", "Nesta",
                    "Oliva", "Philyppa", "Rosa", "Radella", "Sapphira", "Sibilia", "Sigga", "Swanhild", "Thora", "Ysmeina"
                },

                {
                    "Ackley", "Aiken", "Alfred", "Allard", "Arledge", "Arlo", "Athelstan", "Awarnach", "Bancroft", "Bede",
                    "Blake", "Booker", "Brent", "Brigham", "Brock", "Bromley", "Burne", "Caldwell", "Cameron", "Carleton",
                    "Cedric", "Chad", "Chilton", "Colbert", "Colter", "Creighton", "Dale", "Digby", "Douglas", "Doyle",
                    "Duncan", "Dwight", "Edsel", "Edward", "Eldridge", "Esmond", "Farley", "Ford", "Gordon", "Hadden",
                    "Halbert", "Hallam", "Harlan", "Harold", "Hedley", "Hendrick", "Herbert", "Hollis", "Humphrey", "Ives",
                    "Kenelm", "Kim", "Kipp", "Landon", "Lee", "Litton", "Llewellyn", "Mace", "Madison", "Marden",
                    "Mather", "Millard", "Morven", "Nedes", "Neville", "Nyle", "Olin", "Osbert", "Packard", "Pell",
                    "Percival", "Preston", "Raleigh", "Ravinger", "Raymond", "Reginald", "Ridley", "Rochester", "Rodney", "Rowan",
                    "Rudyard", "Rutherford", "Rylan", "Seabert", "Shaw", "Sherman", "Slade", "Stanley", "Tate", "Thane",
                    "Thurlow", "Tostig", "Trent", "Tyne", "Wallace", "Wayland", "Wesley", "Wilfred", "Woodrow", "Wylie"
                }
            };

            string[] surnames =
            {
                "Aldridge", "Alford", "Alston", "Arrington", "Astbury", "Barlow", "Bingham", "Blackburn", "Bolton", "Brandon",
                "Byron", "Caldwell", "Camden", "Cantrell", "Carlisle", "Carlton", "Clark", "Clemons", "Clifford", "Compton",
                "Cooper", "Copeland", "Cotton", "Cromwell", "Davenport", "Davison", "Denton", "Drake", "Dudley", "Dunham",
                "Eaton", "Fulton", "Gifford", "Godwin", "Hadley", "Hanley", "Hart", "Hastings", "Hawkins", "Hayden",
                "Helton", "Henley", "Hinton", "Holbrook", "Hollingsworth", "Hurt", "Jacobs", "Kendall", "Kent", "Kirby",
                "Lancaster", "Langford", "Langley", "Langston", "Law", "Lester", "Lindsay", "Lockwood", "Lynn", "Manley",
                "Marlowe", "Mead", "Miller", "Milton", "Nevis", "Payton", "Ramsey", "Reeves", "Riley", "Rutherford",
                "Sanford", "Saxton", "Sheffield", "Sheldon", "Sherrow", "Shipley", "Shirley", "Smith", "Stapleton", "Stanford",
                "Stanton", "Stratton", "Strickland", "Sutherland", "Tatum", "Thorpe", "Thornton", "Townsend", "Vance", "Waddell",
                "Wainwright", "Westbrook", "Weston", "Whaley", "Whitfield", "Whitmarsh", "Whitley", "Whitney", "Worsham", "Yarbrough"
            };

            string[] attributes = { "STR", "DEX", "CON", "INT", "WIS", "CHA" };
            int[] values = { 2, 3, 3, 4, 4, 5 };
            int[] rolls = new int[3];
            int[] stats = new int[6];
            Random dice = new Random();
            string charClass;
            int level = 1;
            int sex = -1;

            int number = DetermineNumber();
            Console.WriteLine();

            PrintHeader();
            for (int i = 0; i < number; i++) 
            {
                sex = dice.Next(0, 2);
                RollStats(values, rolls, stats);
                charClass = DetermineClass(stats);
                level = DetermineLevel(charClass);
                DisplayNPC(i, firstNames[sex, dice.Next(0, 100)], surnames[dice.Next(0, 100)], gender[sex], stats, charClass, level);
            }

            Console.WriteLine();

            Console.Write("Press any key to continue. ");
            Console.ReadKey();
        }

        static int DetermineNumber() 
        {
            int number = -1;
            do
            {
                Console.Write("How many NPCs do you want to generate (1-100)? ");
            } while (!int.TryParse(Console.ReadLine(), out number) || number < 0 || number > 100);
            return number;
        }

        static void RollStats(int[] values, int[] rolls, int[] stats) 
        {
            Random dice = new Random();
            for (int i = 0; i < 6; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    rolls[j] = values[dice.Next(0, 6)];
                }
                stats[i] = rolls.Sum();
            }
        }

        static void PrintHeader() 
        {
            Console.WriteLine("### | First Name   | Last Name     | Gender | STR | DEX | CON | INT | WIS | CHA | Class    | Level ");
            Console.WriteLine("===================================================================================================");
        }

        static void DisplayNPC(int i, string firstName, string surname, string gender, int[] stats, string charClass, int level) 
        {
            Console.WriteLine($"{i+1, -3} | {firstName, -12} | {surname, -13} | {gender, -6} | {stats[0], 3} | {stats[1], 3} | {stats[2], 3} | {stats[3], 3} | {stats[4], 3} | {stats[5], 3} | {charClass, -8} | {level, 3}   ");
        }

        static string DetermineClass(int[] stats)
        {
            Random percent = new Random();
            int roll = percent.Next(1, 101);
            int[] tempStats = new int[6];
            Array.Copy(stats, 0, tempStats, 0, 6);
            Array.Sort(tempStats);
            if (roll < 81)
            {
                return "Commoner";
            }
            else if (roll < 93)
            {
                if (tempStats[5] < 12 && tempStats[4] < 12 && tempStats[3] < 10)    // If the three highest rolls are too low, the NPC would be rejected for military service.
                {
                    return "Commoner";
                }
                if (stats[0] < 12 || stats[1] < 10 || stats[2] < 12)    // A Warrior needs a minimum of STR 12, DEX 10, CON 12.
                {
                    stats[0] = tempStats[5];
                    stats[1] = tempStats[3];
                    stats[2] = tempStats[4];
                    stats[3] = tempStats[1];
                    stats[4] = tempStats[2];
                    stats[5] = tempStats[0];
                }
                return "Warrior";
            }
            else if (roll < 98)
            {
                if (tempStats[5] < 12 && tempStats[4] < 12)    // If the two highest rolls are too low, the NPC would be rejected as an apprentice.
                {
                    return "Commoner";
                }
                if (stats[3] < 12 || stats[4] < 12)    // An Expert needs a minimum of INT 12, WIS 12: Crafting is an INT skill; Profession is a WIS skill.
                {
                    stats[0] = tempStats[3];
                    stats[1] = tempStats[0];
                    stats[2] = tempStats[2];
                    stats[3] = tempStats[5];
                    stats[4] = tempStats[4];
                    stats[5] = tempStats[1];
                }
                return "Expert";
            }
            else
            {
                if (tempStats[5] < 13 && tempStats[4] < 10 && tempStats[3] < 10)    // If the three highest rolls are too low, the NPC would be rejected as an apprentice.
                {
                    return "Commoner";
                }
                if (stats[4] < 13 || stats[3] < 10)    // An Adept needs a minimum of INT 10, WIS 13: Divine spells require high WIS; Knowledge is an INT skill.
                {
                    stats[0] = tempStats[1];
                    stats[1] = tempStats[0];
                    stats[2] = tempStats[2];
                    stats[3] = tempStats[4];
                    stats[4] = tempStats[5];
                    stats[5] = tempStats[3];
                }
                return "Adept";
            }

        }
        static int DetermineLevel(string charClass)
        {
            int level = 1;
            Random percent = new Random();
            if (charClass == "Commoner")
            {
                while (percent.Next(1, 101) <= 10)  // Commoners rarely seek out danger and are the least equipped to survive it.
                {
                    level++;
                }
            }
            else
            {
                while (percent.Next(1, 101) <= 25)  // Warriors, adepts, and experts are more likely to seek out and survive danger.
                {
                    level++;
                }
            }
            return level;
        }
    }
}
