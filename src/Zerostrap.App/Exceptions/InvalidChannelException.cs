using System;
using System.Net;

namespace Zerostrap.Exceptions;

public class InvalidChannelException(HttpStatusCode? statusCode) : Exception
{
    public HttpStatusCode? StatusCode = statusCode;
}
