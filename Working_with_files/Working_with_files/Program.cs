var path = @"/Users/vendease/Documents/Projects/c_sharp/Working_with_files/Program.cs";



IEnumerable<string> FindFiles(string folderName)
{
    var files = new List<string>();

    var foundFiles = Directory.EnumerateFiles(folderName, "*", SearchOption.AllDirectories);
    foreach(var file in foundFiles)
    {
        if(Path.GetExtension(file) == ".json")
        {
            files.Add(file);
        }
    }
    return files;
}

var currentDirectory = Directory.GetCurrentDirectory();
var obj = FindFiles(Path.Combine(currentDirectory, "obj"));

foreach(var o in obj)
{
    Console.WriteLine(o);
}
