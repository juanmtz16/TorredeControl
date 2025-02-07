using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;

namespace TorreControl.Services
{
    public class Loggs
    {
        static public void File_errors(string error, int no_error)
        {
            try
            {
                string pathLogs = Directory.GetCurrentDirectory() + "\\Logs";
                if (!Directory.Exists(pathLogs))
                {
                    Directory.CreateDirectory(pathLogs);
                }
                string date = DateTime.Today.ToString("yyyy-MM-dd");
                string path = pathLogs + "\\" + date + ".log";
                if (!File.Exists(path))
                {
                    StreamWriter sw = new StreamWriter(path);
                    sw.AutoFlush = false;
                    sw.WriteLine(no_error.ToString() + " - " + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") + " - " + error);
                    sw.Close();
                }
                else
                {
                    StreamWriter sw = File.AppendText(path);
                    //sw.WriteLine(no_error.ToString() + " - " + DateTime.Now.ToString("yyyy-MM-dd hh:mm:ss") + " - " + error);
                    sw.WriteLine(error);
                    sw.Close();
                }
                foreach (var file in Directory.EnumerateFiles(pathLogs))
                {
                    DateTime hoy = DateTime.Now;

                    if (File.GetCreationTime(file) < hoy.AddDays(-90))
                    {
                        File.Delete(file);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                Console.ReadLine();
            }

        }
    }
}