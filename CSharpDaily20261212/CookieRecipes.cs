using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpDaily20261212
{
    public class CookieRecipes
    {
        //properties
        public string Name { get; set; }
        public int BakingTime { get; set; }
        //Constructor
        public CookieRecipes(string name, int bakingTime)
        {
            Name = name;
            BakingTime = bakingTime;
        }
    }
}
