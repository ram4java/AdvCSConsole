using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using static System.Net.Mime.MediaTypeNames;

namespace AdvCSConsole.FilesIO
{
    internal class FileUtil
    {
        public void CopyBinaryFile()
        {
            FileStream fin = null;
            BufferedStream bin = null;

            FileStream fout = null;
            BufferedStream bout = null;

            try
            {
                //1.initialize stream object
                 //fin = new FileStream("D:\\Movies\\Ramayana.mkv", FileMode.Open, FileAccess.Read);
                 //fout = new FileStream("E:\\Ramayana.mkv", FileMode.Create, FileAccess.Write);

                fin = new FileStream("D:\\Students.txt", FileMode.Open, FileAccess.Read);
                bin = new BufferedStream(fin, 200000);//reading 200kb at a time
               
                fout = new FileStream("E:\\Students.txt", FileMode.Append, FileAccess.Write);
                bout = new BufferedStream(fout, 200000);//writes 200kb at a time

                //2. do copy byte by byte into the stream
                int myByte;
                byte[] buffer = new byte[200000]; // 200 KB chunk array

                while ((myByte = bin.ReadByte()) != -1) 
                //while ((myByte = bin.Read(buffer, 0, buffer.Length)) > 0) 
                {
                    fout.WriteByte((byte) myByte);
                    //bout.Write(buffer, 0, buffer.Length);

                    Console.Write((char)myByte);//we can also pring what we read :: if its a text file
                }

                //3. Flush all the bytes from the stream to target..
                fout.Flush();
                bout.Flush();

                //4. confirm the enduser that the operation is compelted..
                Console.WriteLine(fin.Name + " - copied successfully to - " + fout.Name);

            } catch (Exception e) { 
                Console.WriteLine("Error in copying the file..");
                Console.WriteLine(e.ToString() + ":: " + e.Message);
                Console.WriteLine(e.StackTrace);
            }
            finally
            {
                if (bout != null) bout.Close();
                if (fout != null) fout.Close();                
               
                if(bin  != null) bin.Close();
                if (fin != null) fin.Close();
            }
            
        }
        public void CopyTextFile()
        {
            StreamReader sread = null;
            StreamWriter swrite = null;

            FileStream fin = null;
            FileStream fout = null;
            try
            {
                //fin = new FileStream("D:\\Students.txt", FileMode.Open, FileAccess.Read);
                //fout = new FileStream("E:\\MyStudentsFile.txt", FileMode.Create, FileAccess.Write);

                sread = new StreamReader("D:\\Students.txt");
                swrite = new StreamWriter("E:\\MyStudentsFile.txt", true);
                string line;
                while ((line = sread.ReadLine()) != null) {
                    Console.WriteLine(line);
                    swrite.WriteLine(line);
                }

                swrite.Flush();
            }
            catch (Exception e) {
                Console.WriteLine(e.Message);
                Console.WriteLine(e.StackTrace);
            }

        }

        
        public void CopyObjectThroughJson()
        {
            Student stud = new Student();
            stud.Name = "Sangeetha";
            stud.Age = 21;
            Console.WriteLine("original object student :: name: " + stud.Name + ", Age: "+ stud.Age);

            Console.WriteLine("Serializing Student object as json file...");
            string json = JsonSerializer.Serialize(stud);
            //Console.WriteLine(json);

            
            Student stud2 = JsonSerializer.Deserialize<Student>(json);
            Console.WriteLine("copied object student2 ::  name: " + stud2.Name + ", Age: " + stud2.Age);

        }
    }
    class Student { 
        public string Name { get; set; }
        public int Age {  get; set; }
    }
}
