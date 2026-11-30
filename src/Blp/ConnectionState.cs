namespace Blp;

/// <summary>
/// A <see cref="BlpClient"/> session's connection, as its status events report.
/// </summary>
public enum ConnectionState
{
    /// <summary>Connected. A started client begins here.</summary>
    Open,

    /// <summary>
    /// SessionConnectionDown arrived and the SDK is reconnecting. SessionConnectionUp
    /// returns the state to Open.
    /// </summary>
    Reconnecting,

    /// <summary>SessionTerminated arrived. No state follows it.</summary>
    Terminated,
}
