/*
*
* based on EOSComp
* working
*
*/

using Hacknet;
using System;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Xml;

namespace ProjectEclipse.Computers
{
    public class AndroidComp
    {
        public static void AddAndroidComp(XmlReader rdr, Computer compAttatchedTo, object osObj)
        {
            Console.WriteLine("[DEBUG] Created AddAndroidComp for " + compAttatchedTo.idName);

            OS os = (OS)osObj;
            string compName = "Android Device";
            string idName = compAttatchedTo.idName + "_droid";
            bool flag = false;

            if (rdr.MoveToAttribute("name")) compName = ComputerLoader.filter(rdr.ReadContentAsString());
            if (rdr.MoveToAttribute("id")) idName = rdr.ReadContentAsString();
            if (rdr.MoveToAttribute("empty")) flag = (rdr.ReadContentAsString().ToLower() == "true");

            string adminPassword = "android";
            if (rdr.MoveToAttribute("passOverride")) adminPassword = rdr.ReadContentAsString();

            Computer device = new Computer(compName, NetworkMap.generateRandomIP(), os.netMap.getRandomPosition(), 0, 5, os);
            device.idName = idName;

            string icon = "android";
            if (rdr.MoveToAttribute("icon")) icon = rdr.ReadContentAsString();
            device.icon = icon;

            device.location = compAttatchedTo.location + Corporation.getNearbyNodeOffset(compAttatchedTo.location, Utils.random.Next(12), 12, os.netMap, 0f, false);
            device.users.Add(new UserDetail("root", adminPassword, 0));

            device.admin = null;
            //UserDetail adminUser = device.users.FirstOrDefault(u => u.name == "admin");
            //if (!ReferenceEquals(adminUser, null))
            //{
            //    device.users.Remove(adminUser);
            //}

            ComputerLoader.loadPortsIntoComputer("22,80,5555", device);
            device.portsNeededForCrack = 3;

            AndroidComp.GenerateAndroidFilesystem(device);

            rdr.Read();
            
            Folder folder = device.files.root.searchForFolder("sdcard");
            if (folder == null)
            {
                Console.WriteLine("[AndroidComp] Warning: sdcard folder not found after filesystem generation");
                folder = new Folder("sdcard");
                device.files.root.folders.Add(folder);
            }
            
            Folder folder2 = folder.searchForFolder("Notes");
            if (folder2 == null)
            {
                Console.WriteLine("[AndroidComp] Warning: Notes folder not found, creating it");
                folder2 = new Folder("Notes");
                folder.folders.Add(folder2);
            }
            
            Folder folder3 = folder.searchForFolder("Mail");
            if (folder3 == null)
            {
                Console.WriteLine("[AndroidComp] Warning: Mail folder not found, creating it");
                folder3 = new Folder("Mail");
                folder.folders.Add(folder3);
            }
                
                while (!rdr.EOF && (rdr.Name != "androidDevice" || rdr.IsStartElement()))
                {
                    if (rdr.Name.ToLower() == "note" && rdr.IsStartElement())
                    {
                        string text = null;
                        if (rdr.MoveToAttribute("filename")) text = ComputerLoader.filter(rdr.ReadElementContentAsString());
                        rdr.MoveToContent();
                        string text2 = rdr.ReadElementContentAsString();
                        text2 = ComputerLoader.filter(text2.TrimStart(new char[0]));
                        if (text == null)
                        {
                            int num = text2.IndexOf("\n");
                            if (num == -1)
                            {
                                num = text2.IndexOf("\n");
                            }
                            if (num == -1)
                            {
                                num = text2.Length;
                            }
                            text = text2.Substring(0, num);
                            if (text.Length > 50)
                            {
                                text = text.Substring(0, 47) + "...";
                            }
                            text = text.Replace(" ", "_").Replace(":", "").ToLower().Trim() + ".txt";
                        }
                        FileEntry fileEntry = new FileEntry(text2, text);
                        folder2.files.Add(fileEntry);
                    }
                    else if (rdr.Name.ToLower() == "mail" && rdr.IsStartElement())
                    {
                        string text3 = null;
                        string text4 = null;
                        if (rdr.MoveToAttribute("username"))
                        {
                            text3 = ComputerLoader.filter(rdr.ReadContentAsString());
                        }
                        if (rdr.MoveToAttribute("pass"))
                        {
                            text4 = ComputerLoader.filter(rdr.ReadContentAsString());
                        }
                        string dataEntry = string.Concat(new string[]
                        {
                            "Moodle Mail Account : ",
                            text3,
                            "\nPassword :",
                            text4,
                            "\nLast Sync :",
                            DateTime.Now.ToString(),
                            "\n\n",
                            Computer.generateBinaryString(512)
                        });
                        string nameEntry = text3 + ".mmail";
                        folder3.files.Add(new FileEntry(dataEntry, nameEntry));
                    }
                    else if (rdr.Name.ToLower() == "file" && rdr.IsStartElement())
                    {
                        string text = null;
                        if (rdr.MoveToAttribute("name"))
                        {
                            text = rdr.ReadContentAsString();
                        }
                        string path = "sdcard";
                        if (rdr.MoveToAttribute("path"))
                        {
                            path = rdr.ReadContentAsString();
                        }
                        rdr.MoveToContent();
                        string text2 = ComputerLoader.filter(rdr.ReadElementContentAsString());
                        text2 = text2.TrimStart(new char[0]);
                        Folder folderFromPath = device.getFolderFromPath(path, true);
                        FileEntry fileEntry2 = new FileEntry(text2, text);
                        folderFromPath.files.Add(fileEntry2);
                    }
                    
                    rdr.Read();
                    
                    if (rdr.EOF)
                    {
                        if (flag)
                        {
                            Folder folder4 = device.files.root.searchForFolder("data");
                            Folder folder5 = folder4?.searchForFolder("app");
                            if (folder5 != null)
                            {
                                folder5.files.Clear();
                                folder5.folders.Clear();
                            }
                        }
                        
                        device.initDaemons();
                        
                        os.netMap.nodes.Add(device);
                        ComputerLoader.postAllLoadedActions += delegate()
                        {
                            device.links.Add(os.netMap.nodes.IndexOf(compAttatchedTo));
                        };

                        if (compAttatchedTo.attatchedDeviceIDs != null)
                        {
                            compAttatchedTo.attatchedDeviceIDs += ",";
                        }
                        else
                        {
                            compAttatchedTo.attatchedDeviceIDs = "";
                        }
                        compAttatchedTo.attatchedDeviceIDs += device.idName;
                        
                        Console.WriteLine($"[AndroidComp] AndroidComp '{device.idName}' created successfully");
                        return;
                    }
                }
                
                if (flag)
                {
                    Folder folder4 = device.files.root.searchForFolder("data");
                    Folder folder5 = folder4?.searchForFolder("app");
                    if (folder5 != null)
                    {
                        folder5.files.Clear();
                        folder5.folders.Clear();
                    }
                }
                
                device.initDaemons();
                
                os.netMap.nodes.Add(device);
                ComputerLoader.postAllLoadedActions += delegate()
                {
                    device.links.Add(os.netMap.nodes.IndexOf(compAttatchedTo));
                };

                if (compAttatchedTo.attatchedDeviceIDs != null)
                {
                    compAttatchedTo.attatchedDeviceIDs += ",";
                }
                else
                {
                    compAttatchedTo.attatchedDeviceIDs = "";
                }
                compAttatchedTo.attatchedDeviceIDs += device.idName;
                
                Console.WriteLine($"[AndroidComp] AndroidComp '{device.idName}' created successfully");
        }

        public static void GenerateAndroidFilesystem(Computer device)
        {
            device.files.root.folders.Clear();
            
            // Создаем основные Android папки
            Folder system = new Folder("system");
            Folder data = new Folder("data");
            Folder sdcard = new Folder("sdcard");
            Folder proc = new Folder("proc");
            Folder dev = new Folder("dev");
            Folder etc = new Folder("etc");
            Folder mnt = new Folder("mnt");
            Folder cache = new Folder("cache");
            Folder storage = new Folder("storage");
            Folder vendor = new Folder("vendor");
            Folder sys = new Folder("sys");
            Folder log = new Folder("log");
            Folder bin = new Folder("bin");

            Folder mail = new Folder("Mail");
            Folder notes = new Folder("Notes");

            system.folders.Add(new Folder("bin"));
            system.folders.Add(new Folder("lib"));
            system.folders.Add(new Folder("etc"));
            system.folders.Add(new Folder("framework"));

            Folder data_app = new Folder("app");
            data.folders.Add(data_app);
            int num = 4 + Utils.random.Next(8);
            for (int i = 0; i < num; i++)
            {
                data_app.folders.Add(EOSAppGenerator.GetAppFolder());
            }

            sdcard.folders.Add(new Folder("DCIM"));
            sdcard.folders.Add(new Folder("Download"));
            sdcard.folders.Add(new Folder("Music"));
            sdcard.folders.Add(new Folder("Pictures"));
            sdcard.folders.Add(notes);
            sdcard.folders.Add(mail);

            proc.files.Add(new FileEntry("PID info", "status"));

            etc.files.Add(new FileEntry("127.0.0.1 localhost", "hosts"));
            etc.files.Add(new FileEntry("network config", "wifi.conf"));

            cache.folders.Add(new Folder("app_cache"));

            storage.folders.Add(new Folder("emulated"));
            storage.folders.Add(new Folder("usbdrive"));

            device.files.root.folders.Add(system);
            device.files.root.folders.Add(data);
            device.files.root.folders.Add(sdcard);
            device.files.root.folders.Add(proc);
            device.files.root.folders.Add(dev);
            device.files.root.folders.Add(etc);
            device.files.root.folders.Add(mnt);
            device.files.root.folders.Add(cache);
            device.files.root.folders.Add(storage);
            device.files.root.folders.Add(vendor);
            device.files.root.folders.Add(sys);
            device.files.root.folders.Add(log);
            device.files.root.folders.Add(bin);
        }
    }
}
