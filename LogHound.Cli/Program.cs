using System;
using System.IO;
using LogHound.Core;
int lineCounter = 0, goodLineCounter = 0, badLineCounter = 0;
if(!File.Exists(Path.Combine("access.log"))) 
{
    Console.WriteLine("ERROR. Log file dont exist");
    return 0;
}
string logFile = Path.Combine("access.log");
foreach(string line in File.ReadLines(logFile))
{
    lineCounter++;
    if (LogParser.Parse(line) != null)
    {
        goodLineCounter++;
        continue;    
    }   
    badLineCounter++;
}
Console.WriteLine("Всего строк: "+lineCounter+"\nСтрок разобрано: "+goodLineCounter+"\nСтрок не разобрано: "+badLineCounter);
return 1;