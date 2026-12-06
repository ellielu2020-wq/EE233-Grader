using EE233.GraderDemo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace EE233.GraderDemo {
    public class StudentInfo : AssignmentInfo<StudentInfo> {
        private String studentName;
        private Int16 rawScore;        
        private DateTime dateTime;

        public StudentInfo() {
            this.studentName = "";
            this.rawScore = 0;
            this.dateTime = DateTime.Now;  
        }

        public StudentInfo(String[] Chunks) {
            this.studentName = Chunks[0];
            Int16.TryParse(Chunks[1], out this.rawScore);
            DateTime.TryParse(Chunks[2], out this.dateTime);
        }

        public StudentInfo(string studentName, short rawScore, DateTime dateTime) {
            this.studentName = studentName;
            this.rawScore = rawScore;
            this.dateTime = dateTime;
        }

        public string StudentName { get => studentName; set => studentName = value; }
        public short RawScore { get => rawScore; set => rawScore = value; }
        public DateTime DateTime { get => dateTime; set => dateTime = value; }

        public static Boolean ImportStudentInfo(DataTable StudentInfoDataTable, String[] StudentNames) {
            Boolean Results = true;
            DataRow NewRow;

            // TODO: Validation...            
            foreach (String StudentName in StudentNames ) {
                // Results = Results && ImportStudentInfo(StudentInfoDataTable, new StudentInfo( StudentName, 0, DateTime.Now));
                // EE233.GraderDemo.AssignmentInfo<StudentInfo>.
                Results = Results && FromInfoToDataTable(new StudentInfo(StudentName, 0, DateTime.Now),StudentInfoDataTable);
            }

            return (Results);
        }

        public static Boolean ImportStudentInfo(DataTable StudentInfoDataTable, String AssignmentName) {
            Boolean Results = false;
            String[] Lines;
            String[] Chunks;

            // TODO: Validate schema!
            if ((AssignmentName == null) || (AssignmentName.Length == 0)) {
                System.Console.WriteLine("Error: Invalid AssignmentName!");
            } else if (System.IO.File.Exists("Students.txt") == false) {
                System.Console.WriteLine("Error: Invalid Students source file!");
            } else if (( Lines = System.IO.File.ReadAllLines("Students.txt")).Length == 0 ) {
                System.Console.WriteLine("Error: No StudentInfo available!");
            } else {
                for (int i = StudentInfoDataTable.Rows.Count - 1; i >= 0; i--) {
                    StudentInfoDataTable.Rows[i].Delete();
                }

                foreach (String Line in Lines) {
                    Chunks = Line.Split(",");
                    if (Chunks.Length != 1) {
                        System.Console.WriteLine("Warning: Unhandled Chunks length!  Expected: 1, Found: " + Chunks.Length + "!");
                        System.Console.WriteLine("Format: StudentName");
                    } else if (FromInfoToDataTable(new StudentInfo(Chunks[0], 0, DateTime.Now), StudentInfoDataTable) == false) {
                        System.Console.WriteLine("Error: Failed to ImportStudentInfo!");
                    } else {
                        System.Console.WriteLine("Note: Successful!");
                        Results = true;
                    }
                }
            }

            return (Results);
        }

    }
}
