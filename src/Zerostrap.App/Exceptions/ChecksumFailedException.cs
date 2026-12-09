using System;

namespace Zerostrap.Exceptions;

internal sealed class ChecksumFailedException(string message) : Exception(message)
{
}
