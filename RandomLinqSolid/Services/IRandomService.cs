using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RandomLinqSolid.Services
{
    // Interface Segregation Principle (SOLID):
    // Esta interfaz representa la habilidad de generar números aleatorios.
    public interface IRandomService
    {
       IEnumerable<int> GenerateNumbers(int total);
        
    }
}
