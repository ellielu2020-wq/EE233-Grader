using EE233.GraderDemo;
using EE233.GraderDemo;
using System;
using System.ComponentModel.Design;
using System.Data;
using System.Diagnostics;
using System.Numerics;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.RegularExpressions;

namespace EE233 // Note: actual namespace depends on the project name.
{
    internal class Program {

        static void Main(string[] args) {
            if (args.Length == 0) {

            } else if ((args.Length >= 1) && (args[0].CompareTo("/AssignmentInfoManager", StringComparison.OrdinalIgnoreCase) == 0)) {
                EE233.GraderDemo.AssignmentInfoManager.AssignmentInfoDemo(args);
            } else if ((args.Length >= 1) && (args[0].CompareTo("/Beta", StringComparison.OrdinalIgnoreCase) == 0)) {
                EE233.GraderDemo.FileInfo SampleA = new("P1", "P1.exe", "Executable");
                EE233.GraderDemo.FileInfo SampleB;
                DataRow NewRow;
                Boolean Results = false;

                System.Data.DataTable FileInfoDataTable = new DataTable("FileInfo");
                FileInfoDataTable.Columns.Add("AssignmentName", typeof(String));
                FileInfoDataTable.Columns.Add("FileName", typeof(String));
                FileInfoDataTable.Columns.Add("FileType", typeof(String));
                FileInfoDataTable.PrimaryKey = new DataColumn[] { FileInfoDataTable.Columns["FileName"] };
                
                SampleA.ToDataRow(NewRow = FileInfoDataTable.NewRow());
                foreach (DataColumn NewRowDataColumn in NewRow.Table.Columns) {
                    System.Console.WriteLine(NewRowDataColumn.ColumnName + ": " + NewRow[ NewRowDataColumn].ToString());                    
                }
               
                Results = EE233.GraderDemo.FileInfo.FromDataRow(NewRow, out SampleB);
                if (Results == true) {
                    System.Console.WriteLine(SampleB.ToCustom());
                } else {
                    System.Console.WriteLine("Error: Something went wrong!");
                }

                System.Console.WriteLine( FileInfoDataTable.Rows.Count ) ;
                EE233.GraderDemo.FileInfo.FromInfoToDataTable(SampleB, FileInfoDataTable);
                System.Console.WriteLine( FileInfoDataTable.Rows.Count ) ;

            } else {

            }
        }        
    }
}