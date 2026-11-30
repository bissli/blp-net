namespace Blp;

/// <summary>
/// A <see cref="BlpClient"/> session's connection, as its status events report.
/// </summary>
public enum ConnectionState
{
    /// <summary>Connected. A started client begins here.</summary>
    Open,

    /// <summary>
    /// SessionConnectionDown arrived. SessionConnectionUp returns the state to Open.
    /// The SDK reconnects only where AutoRestartOnDisconnection is set, and this
    /// client leaves it at its default, false.
    /// </summary>
    Reconnecting,

    /// <summary>SessionTerminated arrived. No state follows it.</summary>
    Terminated,
}
