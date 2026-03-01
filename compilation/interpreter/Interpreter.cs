using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace CraftLang_IC.compilation.interpreter
{
    internal class Interpreter
    {
        internal static void interpret()
        {
          tokenizer();
        }
        private static List<> tokenizer() 
        {
            int pos = 0;
            string sorceCode = File.ReadAllText(GlobalVariables.mainFilePath);
            return proggramLines;
        }
    }
}
