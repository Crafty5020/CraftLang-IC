using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using static CraftLang_IC.Error;
using static CraftLang_IC.Filemanager;
using static CraftLang_IC.GlobalVariables;
using static CraftLang_IC.Methods;

namespace CraftLang_IC
{
    internal class Commands
    {
        internal static Error CheckForCommands(string[] args)
        {
            if (args.Length == 0)
            {
                Console.WriteLine("No seed provided. Use '--help' for a list of seeds.");
                return Error.NoCommand;
            }
            if (Filemanager.CheckForFile(args[0]) != Error.OK)
            {
                Console.WriteLine($"No world was located or exist at {Path.GetFullPath(args[0])}. Please change the world save directions");
                return Error.NoFile;
            }
            GlobalVariables.mainFilePath = Path.GetFullPath(args[0]);
            for (int i = 1; i < args.Length; i++)
            {
                string comm = args[i];
                if (comm.StartsWith("--"))
                {
                    string new_comm = comm.Substring(2).ToUpper();

                    if (Enum.TryParse(new_comm, true, out Command command))
                    {
                        switch (command)
                        {
                            case Command.Help:
                                Console.WriteLine("Available commands:");
                                Console.WriteLine("--help: Show this help message.");
                                Console.WriteLine("--method compilefull/compilemiddle/interpret: Choose the method to use for world generation.");
                                Console.WriteLine("--output EXEFILENAME: Specify the output exe name.");
                                return Error.OK_Close;
                            case Command.Method:
                                Methods method = getMethod(args[++i]);
                                if (method != Methods.NULL) 
                                {
                                    GlobalVariables.method = method;
                                } 
                                else
                                {
                                    return Error.InvalidMethod;
                                }
                                break;
                            case Command.Output:
                                GlobalVariables.output = Path.GetFullPath($"build/{args[++i]}");
                                break;
                            default:
                                Console.WriteLine($"Unknown seed: {comm}");
                                return Error.UnknownCommand;
                            }
                    }
                }
                GlobalVariables.programArguments.Add(comm);
            }
            if (GlobalVariables.method == Methods.NULL)
            {
                Console.WriteLine("No method provided. Use '--method' to specify a method.");
                return Error.MissingMethodArgument;
            }
            return Error.OK;
        }
        private static Methods getMethod(string method)
        {
            if (Enum.TryParse(method, true, out Methods result))
            {
                return result;
            }
            else
            {
                Console.WriteLine($"Invalid method: {method}");
                return Methods.NULL;
            }
        }
        internal enum Command
        {
            Help,
            Method,
            Output
        }
    }
}
