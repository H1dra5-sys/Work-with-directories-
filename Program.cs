/******************************************
*  Создал Коновалов К.М.                  *
*  Вариант: нету                          *
*  Язык программирования: C#              *
*******************************************/

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Text.RegularExpressions;
using System.Runtime.InteropServices;

namespace Collections {
  
  public class Program {
    static Dictionary<string, string> wrongWords;
    string file, directoryPath, fileExtension;
    string[] directory;
    List<string> stringFiles;

    public void newFile() {
      wrongWords = new Dictionary<string, string>() {
        ["Пирвет"] = "Привет",
        ["Превет"] = "Привет",
        ["Первет"] = "Привет",
        ["Превед"] = "Привет",
        ["чё каво"] = "давно не виделись",
        ["медвед"] = "дружище"
      };

      try {
        Console.Write("Enter the path to the directory where you want to search for .txt files: ");
        directoryPath = Console.ReadLine();
        Console.WriteLine();

        directory = Directory.GetFiles(directoryPath);
        stringFiles = new List<string>();
      }

      catch {
        Console.WriteLine("You are entering the file path incorrectly. Here is an example: your disk:\\your directory");
        return;
      }

      for (int count = 0; count < directory.Length; ++count) {
        fileExtension = Path.GetExtension(directory[count]);

        if (fileExtension == ".txt") {
          stringFiles.Add(directory[count]);
        }
      }
      
      Console.WriteLine("All .txt files contained in this directory: ");
      for (int count = 0; count < stringFiles.Count; ++count) {
        Console.WriteLine($"- {stringFiles[count]}");
        file = File.ReadAllText(stringFiles[count]);

        foreach (var files in wrongWords) {
          file = file.Replace(files.Key, files.Value);
          File.WriteAllText(stringFiles[count], file);

          while (Regex.IsMatch(file, @"\(\d\d\d\)\s\d\d\d-\d\d-\d\d")) {
            file = Regex.Replace(file, @"\(\d\d\d\)\s\d\d\d-\d\d-\d\d", "+380 12 345 67 89");
          }
        }
      }
    }
    
    static void Main(string[] args) {
      Program work = new Program();
      work.newFile();
    }
  }
}
