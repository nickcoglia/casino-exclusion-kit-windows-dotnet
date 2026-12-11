# Casino Self-Exclusion Identity Check using FaceOnLive SDK Windows C# .NET

> Confirm the identity of a guest against the self-exclusion register.

**Engine:** Recognition service, port 8092  
**Deployment:** On-premise Windows  
**Language:** C#  
**SDK repo:** [Face-Recognition-SDK-Windows](https://github.com/FaceOnLive/Face-Recognition-SDK-Windows)

## Run it

1. Start the recognition service on port 8092 and activate it.
2. Set `Reference:ImagePath` in `appsettings.json`.
3. Run `dotnet run`.

## Troubleshooting

- **`REFERENCE_IMAGE` error.** Point it at a readable reference photo before the backend starts.
- **License rejected in Docker.** The machine code changes between environments. Request the key for the code of the environment you deploy in.

## How it works

```
Browser  ->  Backend (C#, :8000)  ->  FaceOnLive service (:8092)  ->  decision
```

The SDK does the biometric work on-premise. This project only moves data between the screen and the SDK and turns the result into a decision.

## Files

- `Program.cs`
- `FaceClient.cs`
- `CasinoExclusion.csproj`

## Configuration

| Setting | Default | Purpose |
|---|---|---|
| `FACE_SDK_URL` | `http://127.0.0.1:8092` | Address of the on-premise service |
| `SdkService:BaseUrl` | `http://127.0.0.1:8092` | Service address in `appsettings.json` |

## About the use case

Venues must keep excluded people out. Use the match only for the entry decision and delete the probe image straight away.

## Questions

Open a discussion for questions about this sample. Engine behaviour is covered in the [Face-Recognition-SDK-Windows](https://github.com/FaceOnLive/Face-Recognition-SDK-Windows docs.
