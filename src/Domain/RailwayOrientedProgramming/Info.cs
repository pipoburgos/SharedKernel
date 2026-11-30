using System.Net;

namespace SharedKernel.Domain.RailwayOrientedProgramming;

public sealed class Info : ResultMessage
{
    public override bool IsError => false;

    public Info(string errorMessage, string? propertyName = null, HttpStatusCode httpStatusCode = HttpStatusCode.OK) :
        base(errorMessage, httpStatusCode, propertyName)
    {
        if ((int)HttpStatusCode < 200 || (int)HttpStatusCode > 299)
            throw new InvalidOperationException("Invalid HTTP status code.");
    }

    public static Info Create(string errorMessage, string? propertyName = null,
        HttpStatusCode httpStatusCode = HttpStatusCode.OK)
    {
        return new Info(errorMessage, propertyName, httpStatusCode);
    }
}