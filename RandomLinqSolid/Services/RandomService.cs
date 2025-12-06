using System;
using System.Collections.Generic;
using System.Linq;

namespace RandomLinqSolid.Services
{
    // Dependency Inversion Principle (DIP):
    // Esta clase depende de la interfaz IRandomService, no de implementaciones concretas.
    public class RandomService : IRandomService
    {
        private readonly Random _random = new();

        public IEnumerable<int> GenerateNumbers(int total)
        {
            // LINQ: Enumerable.Repeat crea una secuencia ficticia
            // Select: genera números aleatorios para cada elemento
            return Enumerable
                .Repeat(0, total)
                .Select(_ => _random.Next(0, 100));
        }
    }
}
