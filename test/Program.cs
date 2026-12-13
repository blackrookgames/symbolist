using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using symbolist;

namespace test
{
    public class TestList : SymbioticControlledList<string>
    {
        protected override void PreAdd(string item)
        {
            base.PreAdd(item);
            Console.WriteLine($"Pre-add {item}");
        }
        
        protected override void PostAdd(string item)
        {
            base.PostAdd(item);
            Console.WriteLine($"Post-add {item}");
        }
        
        protected override void PreRemove(string item)
        {
            base.PreRemove(item);
            Console.WriteLine($"Pre-remove {item}");
        }
        
        protected override void PostRemove(string item)
        {
            base.PostRemove(item);
            Console.WriteLine($"Post-remove {item}");
        }
    }

    public class Program
    {
        static void Main(string[] args)
        {
            TestList list = [];
            void printList()
            {
                foreach (var item in list)
                    Console.WriteLine(item);
                Console.WriteLine();
            }
            list.Add("apple");
            list.Add("banana");
            list.Add("cherry");
            list.Add("date");
            list.Add("elderberry");
            list.Add("fig");
            list.Add("grape");
            list.Add("honeydew");
            
            Console.WriteLine();
            printList();
            list.Remove(0);
            list.Add("apple");
            list.Add("apple");
            Console.WriteLine();
            Console.WriteLine($"Found the {list[0]}");
            Console.WriteLine();
            printList();
        }
    }
}