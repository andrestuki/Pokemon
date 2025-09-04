using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BatallaPokemon
{
    internal class Program
    {
       
        public class Pokemon
        {
            public string nombre { get; set; }
            public int vida { get; set; }
            public Dictionary<string,int> ataques{ get; set; }
            
            public static List<Pokemon> pokemones=new List<Pokemon> 
            {
                new Pokemon("Pikachu",100),
                new Pokemon("charmander",80),
                new Pokemon("mew",120),
                new Pokemon("metapod",70),
            };
            public static List<Pokemon> pokemones2=new List<Pokemon> 
            {
                new Pokemon("ratata",60),
                new Pokemon("charizar",120),
                new Pokemon("bulbasur",100),
                new Pokemon("flin",50),
            };
            public Pokemon(string nombre, int vida)
            {
                this.nombre = nombre;
                this.vida = vida;
                this.ataques = new Dictionary<string,int> 
                { 
                    { "placaje",10},
                    {"mordisco",13 },
                    { "Lanzallamas",15},
                    {"terremoto",15 }

                };

            }
            public void elegir_pokemon()
            {
                int i = 1;
                foreach (var pokemon in pokemones)
                {
                    Console.WriteLine($"{i }.{pokemon.nombre}");
                    i++;
                }

                Console.WriteLine("elige un pokemon: ");
                string seleccion = Console.ReadLine().ToLower();

                if (pokemones.Any(p => p.nombre.ToLower() == seleccion))
                {
                    Console.WriteLine($"Gracias por elegir");
                }
                else
                {
                    Console.WriteLine("No existe ese pokemon");
                }
                
            }
            public void ataque(Pokemon enemigo)
            {
                int i = 1;
                
                while (true) 
                {
                    foreach (var atk in ataques)
                    {
                        Console.WriteLine($"{i}. {atk.Key} (Daño: {atk.Value})");
                        i++;
                    }
                    Console.WriteLine("Escribe el nombre del ataque que desea");
                    string nombreAtk = Console.ReadLine().ToLower();
                    if (ataques.ContainsKey(nombreAtk))
                    {
                        int daño = ataques[nombreAtk];
                        enemigo.vida -= daño;
                        if (enemigo.vida <= 0)
                        {
                            Console.WriteLine("Pokemon debilitado");
                            break;
                        }
                        else
                        {
                            Console.WriteLine($"el Pokemon enemigo recibio {nombreAtk} y perdio {daño} de vida");
                        }


                    }
                    else
                    {
                        Console.WriteLine("ese ataque no existe\nintenta de nuevo");
                    }

                }
                

            }

        }
        static void Main(string[] args)
        {
            Boolean seguir = true;
            while (seguir)
            {
                Pokemon bat = new Pokemon("otro", 100);
                Console.WriteLine("Que desea hacer en la batalla?");
                Console.WriteLine("1.elegir pokemon\n2.peliar\n3.huir");
                int seleccion = int.Parse(Console.ReadLine());
                switch (seleccion) 
                {
                    case 1:
                        bat.elegir_pokemon();
                        break;
                    case 2:
                        bat.ataque(bat);
                        break;
                    case 3:
                        Console.WriteLine("Haz huido");
                        seguir= false;
                        break;
                }
            }
        }
    }
}
