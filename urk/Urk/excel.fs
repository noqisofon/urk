module Urk.Excel

open System.IO
open System.Data
open ExcelDataReader

// Register the code pages encoding provider needed for ExcelDataReader
// do System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance)

let openFile (path: string) : DataSet =
    let stream = File.Open(path, FileMode.Open, FileAccess.Read)

    // Try to auto-detect format.
    // ExcelReaderFactory.CreateReader auto-detects binary formats (Xls, Xlsx).
    // It does NOT detect CSV automatically in some versions or without specific headers.

    let reader =
        try
            ExcelReaderFactory.CreateReader(stream)
        with
        | :? ExcelDataReader.Exceptions.HeaderException ->
            // If it fails (Invalid file signature), try CSV
            stream.Position <- 0L
            ExcelReaderFactory.CreateCsvReader(stream)

    let conf =
        ExcelDataSetConfiguration(
            ConfigureDataTable = fun _ ->
                ExcelDataTableConfiguration(
                    UseHeaderRow = false // We treat everything as data for now, awk style
                )
        )

    let result = reader.AsDataSet(conf)
    reader.Dispose() // Dispose reader but we need to return data. DataSet holds data in memory.
    // Note: stream is disposed by reader if IsFirstRowAsColumnNames etc don't keep it open?
    // ExcelDataReader default behavior: Dispose of reader disposes stream.
    // But we defined stream with 'use' above? No, I changed it to 'let'.
    // If I use 'use stream', it might be disposed before AsDataSet returns if I am not careful with scope.
    // But AsDataSet reads everything. So it's fine.

    result

let getRows (data: DataSet) =
    if data.Tables.Count > 0 then
        let table = data.Tables.[0]
        [
            for row in table.Rows do
                yield [
                    for item in row.ItemArray do
                        yield item.ToString()
                ]
        ]
    else
        []
