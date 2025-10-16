namespace Engine

open System.IO
open System.IO.Compression

module Zip =
  let openUpdate (report: string) (zipped: bool) =
    if zipped then
      let zip =
        ZipFile.Open(report + ".zip", ZipArchiveMode.Update)

      let entry =
        report |> Path.GetFileName |> zip.GetEntry

      let stream =
        if entry |> isNull |> not then
          entry.Open()
        else
          new MemoryStream() :> Stream

      (zip, stream)
    else
      let stream =
        new FileStream(
          report,
          FileMode.Open,
          FileAccess.ReadWrite,
          FileShare.None,
          4096,
          FileOptions.SequentialScan
        )

      (null, stream :> Stream)