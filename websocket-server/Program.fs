open System
open System.Net
open System.Net.WebSockets
open System.Text
open System.Threading

let bufferSize = 4096

let echoLoop (webSocket: WebSocket) =
    let buffer = Array.zeroCreate<byte> bufferSize
    let segment = ArraySegment<byte> buffer

    let rec loop () = async {
        let! result = Async.AwaitTask <| webSocket.ReceiveAsync(segment, CancellationToken.None) 

        if result.MessageType = WebSocketMessageType.Close then
            let t = webSocket.CloseAsync(WebSocketCloseStatus.NormalClosure, "Closing", CancellationToken.None)
            do! Async.AwaitTask t
        else
            let receivedText = Encoding.UTF8.GetString(buffer, 0, result.Count)
            printfn "Received: %s" receivedText

            let responseSegment =
                receivedText.Trim().ToUpper()
                |> Seq.rev
                |> Seq.toArray
                |> String
                |> Encoding.UTF8.GetBytes
                |> ArraySegment<byte>

            let st = webSocket.SendAsync(responseSegment, WebSocketMessageType.Text, true, CancellationToken.None)
            do! Async.AwaitTask st
            return! loop ()
    }

    loop ()

let startServer (prefix: string) =
    let listener = new HttpListener()
    listener.Prefixes.Add(prefix)
    listener.Start()
    printfn "WebSocket server listening at %s" prefix

    let rec waitLoop () = async {
        let! context = listener.GetContextAsync() |> Async.AwaitTask

        if context.Request.IsWebSocketRequest then
            let! wsContext = context.AcceptWebSocketAsync null |> Async.AwaitTask
            printfn "Client connected"
            do! echoLoop wsContext.WebSocket
        else
            context.Response.StatusCode <- 400
            context.Response.Close()

        return! waitLoop ()
    }

    waitLoop ()

[<EntryPoint>]
let main _ =
    startServer "http://localhost:8080/"
    |> Async.RunSynchronously
    0

