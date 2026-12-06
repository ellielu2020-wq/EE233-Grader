using System;
using System.Collections.Generic;
using System.Data;
using System.Reflection;
using System.Reflection.Metadata.Ecma335;
using System.Runtime.CompilerServices;
using System.Text;

namespace EE233.GraderDemo {
    public class AssignmentInfo<T> : IExportable, IImportable<T> where T : new() {

        protected AssignmentInfo() {
            // Nothing yet...
        }

        public static Boolean FromDataRow(in DataRow NewRow, out T NewInfo) {
            // throw new NotImplementedException();
            Boolean Results = true;
            Boolean Found = false;
            int i = 0;
            int j = 0;
            FieldInfo[] fields = GetFieldInfo(typeof(T));

            NewInfo = new T();
            while ((Results == true) && (i < NewRow.Table.Columns.Count)) {
                Found = false;
                while ((Found == false) && (j < fields.Length)) {
                    if (NewRow.Table.Columns[i].ColumnName.CompareTo(fields[j].Name, StringComparison.OrdinalIgnoreCase) == 0) {
                        fields[j].SetValue(NewInfo, NewRow[i]);
                        Found = true;
                    } else {
                        // keep looking...
                        j++;
                    }
                }
                i++;
                Results = Found;
            }

            return (Results);
        }

        public static bool FromInfoToDataTable(in IExportable Info, DataTable InfoDataTable) {
            // throw new NotImplementedException();
            Boolean Results = false;
            DataRow NewRow;

            // TODO: Validation...
            NewRow = InfoDataTable.NewRow();
            if (Info.ToDataRow(NewRow) == true) {
                InfoDataTable.Rows.Add(NewRow);
                Results = true;
            } else {
                // nothing yet...
            }
            return (Results);
        }

        public static bool FromInfoToDataTable(in List<IExportable> Infos, DataTable InfoDataTable, out ushort Count) {
            //throw new NotImplementedException();

            Boolean Results = true;
            Count = 0;

            // TODO: Validation....
            DataRow NewRow;
            
            Count = 0;
            foreach (IExportable Info in Infos) {
                NewRow = InfoDataTable.NewRow();
                if (Info.ToDataRow(NewRow) == true) {
                    InfoDataTable.Rows.Add(NewRow); // TODO: Exception...
                    Count++;                    
                } else {
                    Results = Results && false; // Note: Still process... just return false; should trigger Count check in caller
                    System.Console.WriteLine("Error: Failed to ConvertToRow!");
                }
            }
            return (Results);
        }

        public bool ToDataRow(DataRow NewRow) {
            // throw new NotImplementedException();
            Boolean Results = true;
            int i = 0;
            FieldInfo[] fields = GetFieldInfo(this.GetType());

            // Note: ColumnName is not case sensitive
            while ((Results == true) && (i < fields.Length)) {
                if (NewRow.Table.Columns.Contains(fields[i].Name) == true) {
                    try {
                        // Use refelecting to pull the values out of the fields.
                        // Why fields insteas of properties?  Meant to be generic...
                        //  1) a little lazy... i.e. I may have not written the get/set for the properties
                        //  2) matched other reflection/serialization techniques
                        NewRow[fields[i].Name] = fields[i].GetValue(this);
                        i++;
                    } catch (Exception ex) {
                        System.Console.WriteLine(ex.ToString());
                        Results = false;
                    }
                } else {
                    Results = false;
                }
            }    

            return ( Results );
        }

        public String ToCustom() {
            String Output = "";
            PropertyInfo[] properties = GetPropertyNames(this.GetType());

            foreach (PropertyInfo property in properties) {
                // Console.WriteLine($"- {property.PropertyType.Name} {property.Name} ");
                Output += property.Name + ": " + property.GetValue(this).ToString() + System.Environment.NewLine;
            }

            return (Output);
        }

        protected static PropertyInfo[] GetPropertyNames(System.Type CurrentType) {
            // Type type = this.GetType();            

            // Define BindingFlags to include everything
            BindingFlags flags = BindingFlags.Public |
                             BindingFlags.NonPublic |
                             BindingFlags.Instance |
                             BindingFlags.Static;

            PropertyInfo[] properties = CurrentType.GetProperties(flags);
            Console.WriteLine($"Properties found in {CurrentType.Name}:");
            foreach (PropertyInfo property in properties)
            {
                Console.WriteLine($"- {property.PropertyType.Name} {property.Name} ");
            }
            return (properties);
        }

        protected static FieldInfo[] GetFieldInfo(System.Type CurrentType) {
            // Type type = this.GetType();            

            // Define BindingFlags to include everything
            BindingFlags flags = BindingFlags.Public |
                             BindingFlags.NonPublic |
                             BindingFlags.Instance |
                             BindingFlags.Static;
            FieldInfo[] fields = CurrentType.GetFields(flags);

            // Display the fields
            Console.WriteLine($"Fields found in {CurrentType.Name}:");
            foreach (FieldInfo field in fields)
            {
                Console.WriteLine($"- {field.FieldType.Name} {field.Name} (Visibility: {(field.IsPublic ? "Public" : "Non-Public")})");
            }
            return (fields);
        }
    }
}
