using System.Net;

namespace HackatonManagmentWebAPI.Responses;

public class Response<T>
{
    public int StatusCode { get; set; }
    public List<string> Description { get; set; } = new List<string>();
    public T Data { get; set; }


    public Response(HttpStatusCode statusCode, List<string> description, T data)
    {
        StatusCode = (int)statusCode;
        Description = description;
        Data = data;
    } 
    public Response(HttpStatusCode statusCode, string message, T data)
    {
        StatusCode = (int)statusCode;
        Description.Add(message);
        Data = data;
    } 
    public Response(HttpStatusCode statusCode, List<string> description)
    {
        StatusCode = (int)statusCode;
        Description=description;
    }
    public Response(HttpStatusCode statusCode, string message)
    {
        StatusCode = (int)statusCode;
        Description.Add(message);
    }
    
}