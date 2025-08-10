using System;
using System.Collections.Generic;
using System.Threading;


namespace Aquarium
{
    class Program{
        static Random rnd = new Random();
        static List<Fish> fishes = new List<Fish>();
        static int tankWidth = 200;
        static int tankHeight = 50;
        static List<Character> algae = new List<Character>();
        static bool changeAlgae = false;

        static void Main(string[] args){
            initializeAquarium();
            drawAquarium();
            Thread.Sleep(200);
            while(true){
                updateAquarium();
                drawAquarium();
                Thread.Sleep(100);

            }
        }
        static void initializeAquarium(){
            fishes.Add(new Fish(new List<string> { "><((('>" }, rnd.Next(tankWidth), rnd.Next(tankHeight), 1));
            fishes.Add(new Fish(new List<string> { "<><" }, rnd.Next(tankWidth), rnd.Next(tankHeight), -2));
            fishes.Add(new Fish(new List<string> { "<><" }, rnd.Next(tankWidth), rnd.Next(tankHeight), -1));
            fishes.Add(new Fish(new List<string> { "<><" }, rnd.Next(tankWidth), rnd.Next(tankHeight), -1));
            fishes.Add(new Fish(new List<string> { "><>" }, rnd.Next(tankWidth), rnd.Next(tankHeight), 1));
            fishes.Add(new Fish(new List<string> { "><>" }, rnd.Next(tankWidth), rnd.Next(tankHeight), 2));
            fishes.Add(new Fish(new List<string> { " __\n/o \\/\n\\__/\\" }, rnd.Next(tankWidth), rnd.Next(tankHeight), -1));
            fishes.Add(new Fish(new List<string> { "\\,_____)\\______\n/--v____  __`<\n        )/\n        '" }, rnd.Next(tankWidth), rnd.Next(tankHeight), 2));
            fishes.Add(new Fish(new List<string> { "  ___v_\n ('_____\\/{" }, rnd.Next(tankWidth), rnd.Next(tankHeight), -1));
            fishes.Add(new Fish(new List<string> { "   ,-----.\n  /______/ _\n / O     \\/ |\n>           |\n \\_______/\\_|" }, rnd.Next(tankWidth), rnd.Next(tankHeight), -1));

            algae.Add(new Character(new List<string> { "      .\n  /.   \\/\n  \\. //.\n    \\///\n     \\/\n   \\./" }, 15, 44 ));
            algae.Add(new Character(new List<string> { "      .\n  /.   \\/\n  \\. //.\n    \\///\n     \\/\n   \\./" }, 31, 44 ));
            algae.Add(new Character(new List<string> { "      .\n  /.   \\/\n  \\. //.\n    \\///\n     \\/\n   \\./" }, 90, 44 ));
            algae.Add(new Character(new List<string> { "      .\n  /.   \\/\n  \\. //.\n    \\///\n     \\/\n   \\./" }, 150, 44 ));
            algae.Add(new Character(new List<string> { "      .\n  /.   \\/\n  \\. //.\n    \\///\n     \\/\n   \\./" }, 160, 44 ));

            
            algae.Add(new Character(new List<string> { "      .\n  /.   \\/\n  \\. //.\n    \\///\n     \\/\n   \\./" }, 15, 44 ));
            algae.Add(new Character(new List<string> { "      .\n  /.   \\/\n  \\. //.\n    \\///\n     \\/\n   \\./" }, 31, 44 ));
            algae.Add(new Character(new List<string> { "      .\n  /.   \\/\n  \\. //.\n    \\///\n     \\/\n   \\./" }, 90, 44 ));
            algae.Add(new Character(new List<string> { "      .\n  /.   \\/\n  \\. //.\n    \\///\n     \\/\n   \\./" }, 150, 44 ));
            algae.Add(new Character(new List<string> { "      .\n  /.   \\/\n  \\. //.\n    \\///\n     \\/\n   \\./" }, 160, 44 ));

            algae.Add(new Character(new List<string> { "/)\n|\\\n( )",  "(\\\n /|\n( )", " (\\\n /(\n( )", "/)\n)\\\n( )"}, 27, 47 ));
            algae.Add(new Character(new List<string> { "/)\n)\\\n( )", "/)\n|\\\n( )",  "(\\\n /|\n( )", " (\\\n /(\n( )"}, 30, 47));
            algae.Add(new Character(new List<string> { "(\\\n /|\n( )", " (\\\n /(\n( )", "/)\n)\\\n( )", "/)\n|\\\n( )"}, 33, 47 ));

            algae.Add(new Character(new List<string> { "/)\n|\\\n( )",  "(\\\n /|\n( )", " (\\\n /(\n( )", "/)\n)\\\n( )"}, 52, 47 ));
            algae.Add(new Character(new List<string> { "/)\n)\\\n( )", "/)\n|\\\n( )",  "(\\\n /|\n( )", " (\\\n /(\n( )"}, 55, 47));

            
            algae.Add(new Character(new List<string> { "/)\n|\\\n( )",  "(\\\n /|\n( )", " (\\\n /(\n( )", "/)\n)\\\n( )"}, 100, 47 ));
            algae.Add(new Character(new List<string> { "/)\n)\\\n( )", "/)\n|\\\n( )",  "(\\\n /|\n( )", " (\\\n /(\n( )"}, 102, 47));
            algae.Add(new Character(new List<string> { "/)\n)\\\n( )", "/)\n|\\\n( )",  "(\\\n /|\n( )", " (\\\n /(\n( )"}, 104, 47));
            algae.Add(new Character(new List<string> { "/)\n)\\\n( )", "/)\n|\\\n( )",  "(\\\n /|\n( )", " (\\\n /(\n( )"}, 107, 47));

            algae.Add(new Character(new List<string> { "/)\n|\\\n( )",  "(\\\n /|\n( )", " (\\\n /(\n( )", "/)\n)\\\n( )"}, 150, 47 ));
            algae.Add(new Character(new List<string> { "/)\n)\\\n( )", "/)\n|\\\n( )",  "(\\\n /|\n( )", " (\\\n /(\n( )"}, 152, 47));
            algae.Add(new Character(new List<string> { "/)\n)\\\n( )", "/)\n|\\\n( )",  "(\\\n /|\n( )", " (\\\n /(\n( )"}, 155, 47));
            algae.Add(new Character(new List<string> { "/)\n)\\\n( )", "/)\n|\\\n( )",  "(\\\n /|\n( )", " (\\\n /(\n( )"}, 157, 47));
            algae.Add(new Character(new List<string> { "(\n)\n(\n)\n", ")\n(\n)\n(\n"}, 112, 47));
            algae.Add(new Character(new List<string> { "(\n)\n(\n)\n", ")\n(\n)\n(\n"}, 13, 47));
            algae.Add(new Character(new List<string> { "(\n)\n(\n)\n", ")\n(\n)\n(\n"}, 67, 47));
            algae.Add(new Character(new List<string> { "(\n)\n(\n)\n", ")\n(\n)\n(\n"}, 85, 47));
            algae.Add(new Character(new List<string> { "(\n)\n(\n)\n", ")\n(\n)\n(\n"}, 180, 47));
            algae.Add(new Character(new List<string> { "(\n)\n(\n)\n", ")\n(\n)\n(\n"}, 182, 47));
            algae.Add(new Character(new List<string> { "(\n)\n(\n)\n", ")\n(\n)\n(\n"}, 183, 47));
        }
        
        static void updateAquarium(){
            foreach (var fish in fishes)
            {
                fish.X += fish.Speed;
                if (fish.X >= tankWidth)
                {
                    fish.X = 0;
                    fish.Y = rnd.Next(tankHeight);
                }
                else if(fish.X <= 0){
                    fish.X = tankWidth;
                    fish.Y = rnd.Next(tankHeight);
                }
                fish.switchShape();
            }
            if(changeAlgae){
                foreach(var alg in algae){
                    alg.switchShape();
                }
                changeAlgae = false;
            }
            else
                changeAlgae = true;
            
        }
        static void drawAquarium(){
            Console.Clear();
            
            foreach (var alg in algae)
            {
                var lines = alg.CurrentShape.Split("\n");
                for (int i = 0; i < lines.Length; i++)
                {
                    Console.SetCursorPosition(alg.X, alg.Y + i);
                    Console.Write(lines[i]);
                }
            }
            foreach (var fish in fishes)
            {
                
                var lines = fish.CurrentShape.Split("\n");
                for (int i = 0; i < lines.Length; i++)
                {
                    
                    Console.SetCursorPosition(fish.X, fish.Y + i);
                    Console.Write(lines[i]);
                }
            }
            Console.SetCursorPosition(0, 2);
            Console.Write("~~~  ~ ~~ ~- -~ -~~- ~~~  ~ ~~ ~- -~ -~~- ~~~  ~ ~~ ~- -~ -~~- ~~~  ~ ~~ ~- -~ -~~- ~~~  ~ ~~ ~- -~ -~~- ~~~  ~ ~~ ~- -~ -~~- ~~~  ~ ~~ ~- -~ -~~- ~~~  ~ ~~ ~- -~ -~~- ~~~  ~ ~~ ~- -~ -~~- ~~~  ~ ~~ \n");
            
            Console.SetCursorPosition(0, 50);
            Console.Write(".---.____..._-'----....__-'`'`_____.-.__.'''_.---.____..._-'----..__..___.-.__.'''_.---.____..._-'----....___.-.__.'''___.---.____..._-'---..__-'`'`_____.-.__.'''_.---.____..._-'----..__.._____.-.__.--.__'''_\n################################################################################################################################################################################################################\n################################################################################################################################################################################################################\n################################################################################################################################################################################################################\n################################################################################################################################################################################################################\n");
        }
    }
}
    


