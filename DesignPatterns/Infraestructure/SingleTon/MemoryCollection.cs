using DesignPatterns.Models;
using System.Collections.Generic;
namespace DesignPatterns.Infraestructure.SingleTon
{
    public class MemoryCollection
    {
        private static MemoryCollection _instance;
        public ICollection <Vehicle> Vehicles { get; set; }

        private MemoryCollection () 
        {
            Vehicles = new List <Vehicle> ();
        }

        public static MemoryCollection GetInstance() 
        {
            if (_instance == null)
            {
                _instance = new MemoryCollection ();
            }
            return _instance;
        }
    }
}