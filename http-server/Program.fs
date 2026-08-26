(* based on http://fssnip.net/1X *)

open System
open System.Net
open System.IO
open System.Text

let runHttpListener (url:string) (handler: HttpListenerRequest -> HttpListenerResponse -> Async<unit>) =
    Console.WriteLine("Start listener on {0}", url)
    let listener = new HttpListener()
    listener.Prefixes.Add url
    listener.Start()
    let asynctask = Async.FromBeginEnd(listener.BeginGetContext,listener.EndGetContext)
    async {
        while true do
            let! context = asynctask
            Async.Start <| handler context.Request context.Response
    } |> Async.Start
    listener

let httpRequestHandler (req: HttpListenerRequest) (resp: HttpListenerResponse) =
    async {
        use reader = new StreamReader(req.InputStream, Encoding.UTF8)
        let! reqContent = Async.AwaitTask <| reader.ReadToEndAsync()
        Console.WriteLine("{0}: {1}\n{2}\n----", req.HttpMethod, req.RawUrl, reqContent)
        // printfn "%s: %s\n%s\n----" req.HttpMethod req.RawUrl reqContent
        let out = Text.Encoding.ASCII.GetBytes "hello world"
        resp.OutputStream.Write(out,0,out.Length)
        resp.OutputStream.Close()
    }

let _listener = runHttpListener "http://localhost:8088/App/" httpRequestHandler
Console.Read () |> ignore
