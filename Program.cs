

public class Program
{
    public static void Main(string[] args)
    {
        // Prompt the user to enter a folder path || EX C:\Program Files\dotnet\sdk
        Console.WriteLine("Enter the folder path:");
        string? startFolder = Console.ReadLine();

        // Validate the folder path
        if(string.IsNullOrEmpty(startFolder) || !Directory.Exists(startFolder))
        {
            Console.WriteLine("Invalid folder path. Please enter a valid folder path.");
            return;
        }

        // V1 - Extract all files from the folder and its subfolders - Literally all files from the root folder and its subfolders
        string[] fileList;
        try
        {
            fileList = Directory.GetFiles(startFolder, "*.*", SearchOption.AllDirectories);
        }
        catch (DirectoryNotFoundException ex) // Catch Directory Not Found Exception
        { 
            Console.WriteLine("Directory not found: {0}", ex.Message);
            return;
        }
        catch (UnauthorizedAccessException ex) // Catch Unauthorized Acess Exception 
        {
            Console.WriteLine("Access denied: {0}", ex.Message);
            return;
        }
        catch (Exception ex) // Catch any other exception
        {
            Console.WriteLine("An error occurred: {0}", ex.Message);
            return;
        }
        

        // Print anything we find sucessfully
        Console.WriteLine("Extracting files from {0}:", startFolder);
        Console.WriteLine("--------------------------------------------------");
        foreach (var file in fileList)
        {   
            
            Console.WriteLine(file);
        }
        Console.WriteLine("--------------------------------------------------");

    }
}