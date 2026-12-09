using System;

namespace Zerostrap.Exceptions;

internal sealed class InvalidHTTPResponseException(string message) : Exception(message)
{
}
