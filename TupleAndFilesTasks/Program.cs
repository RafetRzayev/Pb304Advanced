using System.Diagnostics.CodeAnalysis;

namespace TupleAndFilesTasks
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Task 1
            //var result = CalculateStudentResult("Kenan", [45, 89, 98]);

            //Console.WriteLine($"Student: {result.Name}");
            //Console.WriteLine($"Average: {Math.Round(result.Average,2)}");
            //Console.WriteLine($"Status: {result.Status}");

            #endregion

            #region Task 2
            //var point = new Point2D(6, 8);

            //Console.WriteLine(point.DistanceToOrigin());
            //Console.WriteLine(point.DistanceTo(new Point2D(1, 2)));

            #endregion

            #region Task 3

            //var path = "StudentFiles";
            //if (!Directory.Exists(path))
            //{
            //    Directory.CreateDirectory(path);
            //}

            //var studentNames = new List<string>();
            //for (int i = 0; i < 3; i++)
            //{
            //    studentNames.Add(Console.ReadLine());
            //    var fs = File.Create(Path.Combine(path, studentNames[i] + ".txt"));
            //    fs.Close();
            //}

            //for (int i = 0;i < studentNames.Count;i++)
            //{
            //    var comment = Console.ReadLine();

            //    File.WriteAllText(Path.Combine(path, studentNames[i]+".txt"),comment);
            //}

            //foreach (var studentName in studentNames)
            //{
            //    Console.WriteLine(File.ReadAllText(Path.Combine(path, studentName + ".txt")));
            //}

            #endregion
            

            var directory = new DirectoryInfo("Organizer");
            var files = directory.GetFiles();

            var filesByExt = files.GroupBy(f => f.Extension);

            //Dictionary<string, List<string>> dict = new Dictionary<string, List<string>>();

            //foreach (var file in files)
            //{
            //    var ext = Path.GetExtension(file.FullName);

            //    if(dict.TryGetValue(ext, out List<string> filePathes))
            //    {
            //        filePathes.Add(file.FullName);
            //    }
            //    else
            //    {
            //        dict.Add(ext, [file.FullName]);
            //    }
            //}

            foreach (var keyValue in filesByExt)
            {
                var newFolderPath = Path.Combine("Organizer", GetFolderNameByExtension(keyValue.Key));
                Directory.CreateDirectory(newFolderPath);

                foreach (var fileInfo in keyValue)
                {
                    //var fileName = Path.GetFileName(path);
                    File.Copy(fileInfo.FullName, Path.Combine(newFolderPath, fileInfo.Name ));
                }
            }
        
        }

        static string GetFolderNameByExtension(string extension)
        {
            switch (extension)
            {
                case ".txt":
                    return "Text files";
                case ".pdf":
                    return "PDFs";
                case ".jpeg" or ".jpg" or ".png":
                    return "Images";
                default:
                    return "Others";
            }
        }

        //static (string Name, double Average, string Status) CalculateStudentResult(string name, List<int> grades)
        //{
        //    var avg = grades.Average();
        //    var status = avg >= 60 ? "Pass" : "Fail";

        //    return (name, avg, status);
        //}
    }

    public struct Point2D
    {
        public double X;
        public double Y;

        public Point2D(double x, double y)
        {
            X = x;
            Y = y;
        }

        public double DistanceToOrigin()
        {
            return Math.Sqrt(X * X + Y * Y);
        }

        public double DistanceTo(Point2D other)
        {
            return Math.Sqrt(((X - other.X) * (X - other.X)) + (Y - other.Y) * (Y - other.Y));
        }
    }
}
