using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

using static CraftLang_IC.Error;

namespace CraftLang_IC
{
    internal class Filemanager
    {
        internal static Error CheckForFile(string rawPath)
        {
            string fullPath = Path.GetFullPath(rawPath);
            if (File.Exists(fullPath))
            {

                return Error.OK;
            }
            else
            {
                return Error.NoFile;
            }
        }
    }
}
