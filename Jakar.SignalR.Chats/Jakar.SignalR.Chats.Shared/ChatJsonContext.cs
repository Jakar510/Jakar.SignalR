// Jakar.SignalR.Chats :: Jakar.SignalR.Chats
// 10/21/2026

using Jakar.Json.SignalR;
using Jakar.Json.SystemTextJson;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;



namespace Jakar.SignalR.Chats;


/// <summary>
///     Source-generated System.Text.Json metadata for the chat models (what the hub protocol needs, also under
///     Native AOT).
/// </summary>
[JsonSourceGenerationOptions(JsonSerializerDefaults.Web, UseStringEnumConverter = true)]
[JsonSerializable(typeof(ChatUser))]
[JsonSerializable(typeof(ChatUser[]))]
[JsonSerializable(typeof(ChatRoomState))]
[JsonSerializable(typeof(ChatRoomState[]))]
[JsonSerializable(typeof(FileData))]
[JsonSerializable(typeof(FileData[]))]
[JsonSerializable(typeof(HistoryQuery))]
[JsonSerializable(typeof(HubEvent))]
[JsonSerializable(typeof(InstantMessage))]
[JsonSerializable(typeof(InstantMessage[]))]
[JsonSerializable(typeof(string[]))]
public sealed partial class ChatJsonContext : JsonSerializerContext;



public static class ChatProtocol
{
    /// <summary>
    ///     The hub protocol both sides of the chat use: SignalR's JSON protocol (Jakar.Json.SignalR's <c>AddJakarJsonProtocol</c>), with the
    ///     <c>[JsonModel]</c> chat models read and written by Jakar.Json and the rest from <see cref="ChatJsonContext" /> (no reflection).
    ///     Call it on the server's <c>AddSignalR()</c> and on the client's <c>HubConnectionBuilder</c> (the chat packages do).
    /// </summary>
    public static TBuilder AddChatProtocol<TBuilder>( this TBuilder builder, Action<JsonHubProtocolOptions>? configure = null )
        where TBuilder : ISignalRBuilder
    {
        return builder.AddJakarJsonProtocol(options =>
                                            {
                                                options.PayloadSerializerOptions.AddJakarJson(static factory => factory.Add<ChatUser>()
                                                                                                                      .Add<ChatRoomState>()
                                                                                                                      .Add<HistoryQuery>()
                                                                                                                      .Add<HubEvent>()
                                                                                                                      .Add<InstantMessage>());
                                                options.PayloadSerializerOptions.TypeInfoResolverChain.Insert(0, ChatJsonContext.Default);
                                                configure?.Invoke(options);
                                            });
    }
}
