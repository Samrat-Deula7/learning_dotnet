
using System.Runtime.Serialization;

throw new CustomException();

[Serializable]  // This is an attribute that tells .NET: " Objects of this class can be converted into a stream of bytes and later reconstructed. "

// Serialization is the process of converting an object into a format that can be:

// Saved to a file
// Sent across a network
// Stored in memory
// Passed between application domains (older .NET Framework scenarios)
public class CustomException : Exception
{
    public int StatusCode { get; }

    //     This is called the deserialization constructor.

    // It is used when .NET is rebuilding an object that was previously serialized.
    protected CustomException(SerializationInfo info, StreamingContext context) : base(info, context)
    {

    }
    public CustomException()
    {

    }

    public CustomException(string message, int statusCode) : base(message)
    {
        StatusCode = statusCode;
    }

    public CustomException(string message, int statusCode, Exception innerException) : base(message, innerException)
    {
        StatusCode = statusCode;
    }
    public CustomException(string message) : base(message)
    {

    }

    public CustomException(string message, Exception innerException) : base(message, innerException)
    {

    }
}