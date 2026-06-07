using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Task_Tracker
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            ProgramTaskTracker.Run();
            ProgramStudents.Run();
            ProgramCycles.Run();
            ProgramEnum.Run();
            ProgramPolymorphism.Run();
            ProgramNestedObjects.Run();
            ProgramVersioning.Run();
            ProgramErrorHandling.Run();
        }
    }
}
