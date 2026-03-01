using static CraftLang_IC.Commands;
using static CraftLang_IC.Error;
using static CraftLang_IC.GlobalVariables;
using static CraftLang_IC.compilation.compiler.Compiler;
using static CraftLang_IC.compilation.interpreter.Interpreter;

namespace CraftLang_IC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Error status = Commands.CheckForCommands(args);
            if (status != Error.OK)
            {
                Console.WriteLine($"Error: {status}");
                return;
            }
            else if (status == Error.OK_Close)
            {
                return;
            } 
            else
            {
                Console.Write($"""
                    Info:
                         EXE Name: {GlobalVariables.output},
                         Compile Method: {GlobalVariables.method}

                    """);
                Thread.Sleep(500);
                Console.WriteLine("Processing...");
                if (GlobalVariables.method != Methods.Interpret)
                {
                    compile();
                }
                else
                {
                    interpret();
                }
                    return;

            } 
        }
    }
}