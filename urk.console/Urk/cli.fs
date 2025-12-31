module Urk.Cli

open System

open Argu

type LintMode =
  | Fatal   = 1
  | Invalid = 2

type UrkArg =
  | [<AltCommandLine("-f")>] File                of string
  | [<AltCommandLine("-F")>] Field_Separator     of string
  | [<AltCommandLine("-v")>] Assign              of string * string
  | [<AltCommandLine("-b")>] Characters_As_Bytes
  | [<AltCommandLine("-c")>] Traditional
  | [<AltCommandLine("-C")>] Copyright
  | [<AltCommandLine("-d")>] Dump_Variables      of string
  | [<AltCommandLine("-D")>] Debug               of string
  | [<AltCommandLine("-e")>] Source              of string
  | [<AltCommandLine("-E")>] Exec                of string
  | [<AltCommandLine("-g")>] Gen_Pot
  | [<AltCommandLine("-i")>] Include             of string
  | [<AltCommandLine("-l")>] Load                of string
  | [<AltCommandLine("-M")>] Bignum
  | [<AltCommandLine("-N")>] Use_Ic_Numeric
  | [<AltCommandLine("-n")>] Non_Decimal_Data
  | [<AltCommandLine("-o")>] Pretty_Print        of string
  | [<AltCommandLine("-O")>] Optimize
  | [<AltCommandLine("-p")>] Profile             of string
  | [<AltCommandLine("-P")>] Posix
  | [<AltCommandLine("-r")>] Re_Interval
  | [<AltCommandLine("-S")>] Sandbox
  | [<AltCommandLine("-t")>] Lint                of LintMode
  | [<AltCommandLine("-V")>] Version
  | [<MainCommand; Last>]    InputFile           of string
  with
    interface IArgParserTemplate with
      member this.Usage =
        match this with
         | File _                 -> "Program text is read from the file."
         | Field_Separator _      -> "Use for the input field separator."
         | Assign _               -> "Assign the value val to the variable var."
         | Characters_As_Bytes    -> "Treat all input data as single-byte characters."
         | Traditional            -> "Run in compatibility mode."
         | Copyright              -> "Print the short version of the GNU copyright information message."
         | Dump_Variables _       -> "Print a sorted list of global variables."
         | Debug _                -> "Enable debugging options."
         | Source _               -> "Program text is read from source."
         | Exec _                 -> "Program text is read from exec."
         | Gen_Pot                -> "Generate a .pot file."
         | Include _              -> "Process the source file as if it were included."
         | Load _                 -> "Load a library."
         | Bignum                 -> "Force arbitrary-precision arithmetic."
         | Use_Ic_Numeric         -> "Use LC_NUMERIC to parse input data."
         | Non_Decimal_Data       -> "Recognize octal and hexadecimal values in input data."
         | Pretty_Print _         -> "Output a pretty printed version of the program."
         | Optimize               -> "Enable optimizations."
         | Profile _              -> "Enable profiling."
         | Posix                  -> "Turn on POSIX compatibility."
         | Re_Interval            -> "Enable interval expressions in regex."
         | Sandbox                -> "Disable system() and command pipes."
         | Lint _                 -> "Warn about dubious or non-portable constructs."
         | Version                -> "Print version information."
         | InputFile _            -> "Input Excel file to process."

let create_parser () =
  ArgumentParser.Create<UrkArg>()

let print_line (text : string) =
  Console.WriteLine( text )

let print_version () =
  print_line "urk 0.1.0"

let print_usage (parser : ArgumentParser<UrkArg>) =
  print_line ( parser.PrintUsage() )
