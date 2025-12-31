module Urk.Console

open Urk.Cli
open Urk.Excel
open Argu

[<EntryPoint>]
let main argv =
  // Register the code pages encoding provider needed for ExcelDataReader
  System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance)

  let parser = create_parser ()
  try
    let result = parser.Parse(argv)

    if result.Contains <@ Version @> then
        print_version()
        0
    else
        let inputFile = result.TryGetResult <@ InputFile @>

        match inputFile with
        | Some path ->
            try
                let data = openFile path
                let rows = getRows data
                printfn "Read %d rows from %s" rows.Length path
                // Print first 5 rows
                rows |> Seq.truncate 5 |> Seq.iter (fun row ->
                    printfn "%A" row
                )
                0
            with
            | ex ->
                printfn "Error reading file: %s" ex.Message
                1
        | None ->
            print_usage parser
            0

  with
    | :? ArguParseException as ex ->
      print_line ex.Message
      1
    | ex ->
      print_line (ex.Message)
      1
