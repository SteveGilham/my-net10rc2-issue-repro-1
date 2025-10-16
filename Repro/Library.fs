namespace Repro

open System
open System.IO.Compression

module Example =

    let doit junkzip junkfile =
      do
        use archive =
          ZipFile.Open(junkzip, ZipArchiveMode.Create)

        let entry =
          Guid.NewGuid().ToString() |> archive.CreateEntry

        use sink = entry.Open()
        sink.Write([| 0uy |], 0, 1)
        ()

      let (c0, w0) = Engine.Zip.openUpdate junkfile true

      try
        if isNull c0 then
          failwith "c0 is null"
        if w0.Length <> 0L then
          failwithf "w0.Length is %d, expected 0" w0.Length
      finally
        c0.Dispose()
        w0.Dispose()