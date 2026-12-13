using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpDaily20261212
{
    //Klassen CookieRecipes er min skabelon for mine opskrifter.
    //Den har to Properties, samt en Constructor, der tager to parametre.
    //Constructoren bruges til at initialisere objektets properties med "new".
    public class CookieRecipes
    {
        //Properties
        public string Name { get; set; }
        public int BakingTime { get; set; }

        //Constructor er en særlig metode inde i klassen, der bruges til at initialisere objektets properties til konkrete værdier.
        public CookieRecipes(string name, int bakingTime)
        {
            Name = name;
            BakingTime = bakingTime;
        }
    }
}
