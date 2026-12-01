using System;
using System.IO;

namespace PersonnelSystem.Services
{
    public class EmployeePhotoStorage : IEmployeePhotoStorage
    {
        public string Store(string selectedPath)
        {
            if (string.IsNullOrWhiteSpace(selectedPath)) return "";
            if (!File.Exists(selectedPath)) return selectedPath;

            string folder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data", "Photos");
            Directory.CreateDirectory(folder);
            string fileName = Guid.NewGuid().ToString("N") + Path.GetExtension(selectedPath);
            string destination = Path.Combine(folder, fileName);
            File.Copy(selectedPath, destination);
            return Path.Combine("Data", "Photos", fileName);
        }
    }
}
