using System;
using System.Collections.Generic;
using System.Text;

namespace CraftLang_IC
{
    internal enum Error
    {
        OK,
        OK_Close,
        NoCommand,
        NoFile,
        InvalidCommand,
        UnknownCommand,
        MissingMethodArgument,
        InvalidMethod
    }
}
