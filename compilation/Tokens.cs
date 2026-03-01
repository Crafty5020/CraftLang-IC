using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Reflection;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace CraftLang_IC.compilation
{
    internal enum TokensTypes
    {
        Inventory, // list statement
        Spawn, //function
        If, // if statement
        Else, // else statement
        ElIf, // else if statement
        Structure, // enum statement
        Stack, // int statement
        Stacks, // long statement
        Builds, // array statement
        Bool, // boolean statement
        Return, // return statement
        pause, // pause proggram statement
        Sign, // print statement
        Enchant, // for statement
        Grind, // while statement
        Equal, // == statement
        NotEqual, // != statement
        SmallerEqual, // <= statement
        BiggerEqual, // >= statement
        Smaller, // < statement
        Bigger, // > statement
        Loot, // get user input statement
        B, //one line comment statement
        Change, // = statement
        BB, // multiline statemnt statement
        Addition, // + statement
        Divion, // "/" statement
        Multiplication, // * statement
        Substaction, // - statement
        Modulo, // % statement
        Jump, // goto statement
        Position, // goto jump place statement
        Shift, // switch statement
        Speed, // case statement
        Pointer, // ^ statement (pointer statement)
        Locate, // & statement
        bedrock, // cant change variable statement
        BitwiseShiftLeft, // << statement
        BitwiseShiftRight, // >> statement
        And, // and statement
        Xor, // xor statement
        Not, // not statement
        Smelt, // casting statement
        Collect, // malloc statement
        trash, // free statement
        Import, // import statement
        Identifier,     // For variable/function names like 'Maria'
        NumberLiteral,  // For '42'
        StringLiteral,  // For "Hello"
        OpenParen,      // (
        CloseParen,     // )
        OpenBrace,      // {
        CloseBrace,     // }
        Semicolon,      // ;
        EOF             // End of File (so the parser knows when to stop)
    }
}
