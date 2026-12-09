using Xunit;
using LogHound.Core;

namespace LogHound.Tests;

public class UnitTest1
{

    [Theory]
    [InlineData("192.168.1.1 - - [10/Oct/2024:13:55:36 +00:00] \"GET /index.html HTTP/1.1\" 200 1234")]
    [InlineData("10.0.0.1 - - [15/Nov/2023:10:20:30 +02:00] \"POST /login HTTP/1.1\" 404 500")]
    public void Test1(string line)
    {
        var result = LogParser.Parse(line);

        Assert.NotNull(result);
    }

    [Fact]
    public void Test2()
    {
        var result = LogParser.Parse("");

        Assert.Null(result);
    }

  
    [Theory]
    [InlineData("Просто текст")]
    [InlineData("Hello World")]
    public void Test3(string line)
    {
        var result = LogParser.Parse(line);

        Assert.Null(result);
    }

    [Theory]
    [InlineData("192.168.1.1 - - [10/Oct/2024:13:55:36 +00:00]")]
    [InlineData("10.0.0.1 - - [15/Nov/2023:10:20:30 +02:00] \"GET /index.html")]
    public void Test4(string line)
    {
        var result = LogParser.Parse(line);

        Assert.Null(result);
    }
}