using System;
using System.Collections.Generic;
using System.Text;

namespace EE233.GraderDemo.Beta {
    public class ResultInfo : AssignmentInfo<ResultInfo> {
        private String fileName;
        private String studentName;
        private Int16 rawScore;
        private String description;
        private String comment;
        private DateTime dateTime;

        public ResultInfo() {
            this.fileName = "";
            this.studentName = "";
            this.rawScore = 0;
            this.description = "";
            this.comment = "";
            this.dateTime = DateTime.Now;  
        }
        public ResultInfo(string fileName, string studentName, short rawScore, string description, string comment, DateTime dateTime) {
            this.fileName = fileName;
            this.studentName = studentName;
            this.rawScore = rawScore;
            this.description = description;
            this.comment = comment;
            this.dateTime = dateTime;
        }

        public string FileName { get => fileName; set => fileName = value; }
        public string StudentName { get => studentName; set => studentName = value; }
        public short RawScore { get => rawScore; set => rawScore = value; }
        public string Description { get => description; set => description = value; }
        public string Comment { get => comment; set => comment = value; }
        public DateTime DateTime { get => dateTime; set => dateTime = value; }
    }
}
