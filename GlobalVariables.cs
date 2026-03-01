using System;
using System.Collections.Generic;
using System.Text;
using static CraftLang_IC.Methods;

namespace CraftLang_IC
{
    internal static class GlobalVariables
    {
        internal static Methods method = Methods.NULL;
        internal static string output = "C://build/MineProject.exe";
        internal static string mainFilePath = "C://main.Mlang";
        internal static List<string> programArguments = [];
    }
}
