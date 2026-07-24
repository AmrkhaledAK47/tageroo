using System;
using System.Reflection;
using Microsoft.Extensions.AI;

class Program {
    static void Main() {
        var type = typeof(ChatResponse);
        foreach (var prop in type.GetProperties()) {
            Console.WriteLine(prop.Name + " : " + prop.PropertyType.Name);
        }
    }
}
