using EE233.GraderDemo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Xml;

namespace EE233.GraderDemo {
    public class FileInfo : AssignmentInfo<FileInfo> {
        private String assignmentName;
        private String fileName;
        private string fileType;

        public FileInfo() {
            this.assignmentName = "";
            this.fileName = "";
            this.fileType = "";
        }

        public FileInfo(string AssignmentName, string FileName, string FileType) {
            this.assignmentName = AssignmentName;
            this.fileName = FileName;
            this.fileType = FileType;
        }

        public string AssignmentName { get => assignmentName; set => assignmentName = value; }
        public string FileName { get => fileName; set => fileName = value; }
        public string FileType { get => fileType; set => fileType = value; }

        public static Boolean ImportFileInfo(DataTable FileInfoDataTable, String AssignmentName) {
            Boolean Results = false;
            String[] Lines;
            String[] Chunks;

            // TODO: Validate schema!
            if ((AssignmentName == null) || (AssignmentName.Length == 0) || (System.IO.File.Exists(AssignmentName + ".Settings\\" + AssignmentName + ".FileInfo.csv") == false)) {
                System.Console.WriteLine("Error: Invalid AssignmentName!");

                
            } else if (( Lines = System.IO.File.ReadAllLines(AssignmentName + ".Settings\\" + AssignmentName + ".FileInfo.csv") ).Length == 0) {
                System.Console.WriteLine("Error: No FileInfo available!");
            } else {
                System.Console.WriteLine(FileInfoDataTable.Constraints[0]);
                // Note: Former self to future self...
                //  When you call DataTable.Clear(), ADO.NET attempts to remove all rows from the table at once for performance reasons.
                //  It does not iterate through the rows to delete them individually, so the cascade delete rules are never triggered.
                for (int i = FileInfoDataTable.Rows.Count - 1; i >= 0; i--) {
                    FileInfoDataTable.Rows[i].Delete();
                }
                Lines = System.IO.File.ReadAllLines(AssignmentName + ".Settings\\" + AssignmentName + ".FileInfo.csv");
                foreach (String Line in Lines) {
                    Chunks = Line.Split(",");
                    if (Chunks.Length != 2) {
                        System.Console.WriteLine("Warning: Unhandled Chunks length!  Expected: 2, Found: " + Chunks.Length + "!");
                        System.Console.WriteLine("Format: FileName,FileType");
                    } else if (FromInfoToDataTable(new FileInfo(AssignmentName, Chunks[0], Chunks[1]), FileInfoDataTable) == false) {
                        System.Console.WriteLine("Error: Failed to ImportFileInfo!");
                    } else {
                        System.Console.WriteLine("Note: Successful ImportFileInfo!");
                        Results = true;
                    }
                }
            }
            return (Results);
        }
    }
}
