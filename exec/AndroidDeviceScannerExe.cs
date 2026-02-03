/*
*
* scanner ONLY for android devices (see comp/AndroidComp.cs)
* based on EOSDeviceScannerExe
* patrly working (see below)
*
*/


using System;
using System.Collections.Generic;
using Hacknet.Gui;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Hacknet;
using Pathfinder.Executable;

namespace ProjectEclipse.Executables
{
    public class AndroidDeviceScannerExe : BaseExecutable
    {
        public const float TOTAL_TIME = 8f;
        public const float SHORTCUT_TIME = 3.5f;
        public const float timeBetweenBounces = 0.07f;

        public List<Vector2> locations = new List<Vector2>();
        public float timeToNextBounce = 0f;
        public List<string> ResultTitles = new List<string>();
        public List<string> ResultBodies = new List<string>();
        public float timer = 0f;
        public Computer targetComp;
        public bool IsComplete = false;
        public int devicesFound = 0;
        public bool isError = false;
        public string errorMessage = null;

        public AndroidDeviceScannerExe(Rectangle location, OS operatingSystem, string[] p) : base(location, operatingSystem, p)
        {
            this.name = "AndroidDeviceScanner";
            this.ramCost = 350;
            this.IdentifierName = "Android Device Scanner";
            this.targetComp = this.os.connectedComp;
            if (this.targetComp == null)
            {
                this.targetComp = this.os.thisComputer;
            }
            this.locations.Add(new Vector2(Utils.rand(), Utils.rand()));
            this.locations.Add(new Vector2(Utils.rand(), Utils.rand()));
            
            Console.WriteLine($"[AndroidDeviceScanner] Initialized for computer {this.targetComp.idName}");
            if (this.targetComp.attatchedDeviceIDs != null)
            {
                Console.WriteLine($"[AndroidDeviceScanner] Attached devices: {this.targetComp.attatchedDeviceIDs}");
            }
            else
            {
                Console.WriteLine("[AndroidDeviceScanner] No attached devices found");
            }
            
            if (!this.os.hasConnectionPermission(true))
            {
                this.isError = true;
                this.errorMessage = "ADMIN ACCESS\nREQUIRED FOR SCAN";
                this.IsComplete = true;
                for (int i = 0; i < 30; i++)
                {
                    this.locations.Add(new Vector2(Utils.rand(), Utils.rand()));
                }
            }
        }

        public override void Update(float t)
        {
            base.Update(t);
            this.timer += t;
            bool flag = this.targetComp.attatchedDeviceIDs == null || !HasAndroidDevices();
            if ((this.timer > TOTAL_TIME || (flag && this.timer > SHORTCUT_TIME)) && !this.IsComplete)
            {
                this.Completed();
            }
            if (this.timer < TOTAL_TIME && this.errorMessage == null)
            {
                this.timeToNextBounce -= t;
                if (this.timeToNextBounce <= 0f)
                {
                    this.locations.Add(new Vector2(Utils.rand(), Utils.rand()));
                    this.timeToNextBounce = timeBetweenBounces;
                }
            }
        }

        private bool HasAndroidDevices()
        {
            if (this.targetComp.attatchedDeviceIDs == null) return false;
            
            string[] deviceIds = this.targetComp.attatchedDeviceIDs.Split(Utils.commaDelim, StringSplitOptions.RemoveEmptyEntries);
            
            foreach (string deviceId in deviceIds)
            {
                Computer device = Programs.getComputer(this.os, deviceId);
                if (device != null && IsAndroidDevice(device))
                {
                    return true;
                }
            }
            return false;
        }

        private bool IsAndroidDevice(Computer device)
        {
            bool hasSDCard = device.files.root.searchForFolder("sdcard") != null;
            bool hasSystem = device.files.root.searchForFolder("system") != null;
            bool hasData = device.files.root.searchForFolder("data") != null;
            
            return hasSDCard && hasSystem && hasData;
        }

        public override void Completed()
        {
            base.Completed();
            this.IsComplete = true;
            if (this.targetComp.attatchedDeviceIDs != null)
            {
                string[] array = this.targetComp.attatchedDeviceIDs.Split(Utils.commaDelim, StringSplitOptions.RemoveEmptyEntries);
                float num = 0f;
                for (int i = 0; i < array.Length; i++)
                {
                    Computer device = Programs.getComputer(this.os, array[i]);
                    if (device != null && IsAndroidDevice(device))
                    {
                        Action action = delegate()
                        {
                            this.os.netMap.discoverNode(device);
                            Vector2 loc = this.os.netMap.GetNodeDrawPos(device) + new Vector2((float)this.os.netMap.bounds.X, (float)this.os.netMap.bounds.Y) + new Vector2((float)(NetworkMap.NODE_SIZE / 2));
                            SFX.addCircle(loc, this.os.highlightColor, 120f);
                            this.os.delayer.Post(ActionDelayer.Wait(0.2), delegate
                            {
                                SFX.addCircle(loc, this.os.highlightColor, 80f);
                            });
                            this.os.delayer.Post(ActionDelayer.Wait(0.4), delegate
                            {
                                SFX.addCircle(loc, this.os.highlightColor, 65f);
                            });
                            string text = string.Format("ADB Device \"{0}\" connected at {1}:5555", device.name, device.ip);
                            this.os.write(text);
                            this.ResultTitles.Add(device.name);
                            this.ResultBodies.Add(string.Concat(new string[]
                            {
                                device.ip,
                                " ",
                                device.location.ToString(),
                                "\nAndroid ID: ",
                                Guid.NewGuid().ToString().Substring(0, 16).ToUpper()
                            }));
                        };
                        this.os.delayer.Post(ActionDelayer.Wait((double)num), action);
                        num += 1f;
                        this.devicesFound++;
                    }
                }
            }
            if (this.devicesFound == 0)
            {
                this.isError = true;
            }
        }
        public override void Draw(float t)
        {
            base.Draw(t);
            this.drawOutline();
            this.drawTarget("adb:");
            bool drawShadow = TextItem.DrawShadow;
            TextItem.DrawShadow = false;
            
            Vector2 vector = new Vector2((float)this.bounds.X + 4f, (float)this.bounds.Y + 26f);
            Vector2 value2 = new Vector2((float)this.bounds.Width - 8f, (float)this.bounds.Height - 30f);
            
            SpriteFont font = GuiData.detailfont;
            SpriteFont titleFont = GuiData.font;
            
            if (this.IsComplete)
            {
                bool flag = this.errorMessage != null;
                Rectangle rectangle = new Rectangle(this.bounds.X + 1, this.bounds.Y + 26, this.bounds.Width - 2, this.bounds.Height - 28);
                this.spriteBatch.Draw(Utils.white, rectangle, Color.Black * 0.8f);
                
                Rectangle titleRect = new Rectangle(rectangle.X + 4, rectangle.Y + 4, rectangle.Width - 8, 25);
                string titleText = flag ? "ADB SCAN ERROR" : "ADB SCAN COMPLETE";
                TextItem.doFontLabel(new Vector2((float)titleRect.X, (float)titleRect.Y), titleText, titleFont, 
                    new Color?(flag ? Color.Red : Color.Lime), (float)titleRect.Width, (float)titleRect.Height, false);
                
                Rectangle separatorRect = new Rectangle(titleRect.X, titleRect.Y + titleRect.Height, titleRect.Width, 1);
                this.spriteBatch.Draw(Utils.white, separatorRect, Color.Lime * 0.6f);
                
                Vector2 pos = new Vector2((float)(titleRect.X), (float)(titleRect.Y + titleRect.Height + 8));
                
                if (!this.isExiting)
                {
                    if (flag)
                    {
                        TextItem.doFontLabel(pos, this.errorMessage, font, new Color?(Color.Red * 0.9f), 
                            (float)(this.bounds.Width - 16), (float)this.bounds.Height * 0.7f, false);
                    }
                    else
                    {
                        // not working, always returns "Closed" and "Disabled"
                        bool hasADBPort = this.targetComp.ports.Contains(5555);
                        string adbStatus = hasADBPort ? "Active" : "Closed";
                        string usbDebugging = hasADBPort ? "Enabled" : "Disabled";
                        Color adbColor = hasADBPort ? Color.Lime : Color.Red;
                        
                        string statsText = string.Format("ADB Devices Found: {0}\nPort 5555 (ADB): {1}\nUSB Debugging: {2}", 
                            this.devicesFound, adbStatus, usbDebugging);
                        TextItem.doFontLabel(pos, statsText, font, new Color?(adbColor * 0.8f), 
                            (float)(this.bounds.Width - 16), 60f, false);
                        pos.Y += 65f;
                        
                        for (int i = 0; i < this.ResultTitles.Count; i++)
                        {
                            if (pos.Y - (float)this.bounds.Y + 80f > (float)this.bounds.Height)
                            {
                                break;
                            }
                            
                            string[] bodyLines = this.ResultBodies[i].Split('\n');
                            string deviceIP = bodyLines[0].Split(' ')[0];
                            Computer device = FindDeviceByIP(deviceIP);
                            
                            if (device == null)
                            {
                                device = FindDeviceByName(this.ResultTitles[i]);
                            }
                            
                            bool hostHasADB = this.targetComp.ports.Contains(5555);
                            string connectionStatus = hostHasADB ? "Connected (ADB Ready)" : "Connected (ADB Unavailable)";
                            Color statusColor = hostHasADB ? Color.Lime : Color.Orange;

                            
                            Color deviceColor = Color.Lerp(Color.Lime, Color.White, 0.3f + 0.2f * (float)Math.Sin(this.timer * 3f + i));
                            TextItem.doFontLabel(pos, ">> " + Utils.FlipRandomChars(this.ResultTitles[i], 0.02), titleFont, 
                                new Color?(deviceColor), (float)(this.bounds.Width - 16), 22f, false);
                            pos.Y += 20f;
                            
                            string deviceInfo = bodyLines[0];
                            string androidId = bodyLines.Length > 1 ? bodyLines[1] : "Android ID: Unknown";
                            
                            TextItem.doFontLabel(pos, "   IP: " + deviceInfo.Split(' ')[0], font, 
                                new Color?(Color.Cyan * 0.7f), (float)(this.bounds.Width - 16), 16f, false);
                            pos.Y += 14f;
                            
                            TextItem.doFontLabel(pos, "   " + androidId, font, 
                                new Color?(Color.Yellow * 0.6f), (float)(this.bounds.Width - 16), 16f, false);
                            pos.Y += 14f;
                            
                            TextItem.doFontLabel(pos, "   Status: " + connectionStatus, font, 
                                new Color?(statusColor * 0.7f), (float)(this.bounds.Width - 16), 16f, false);
                            pos.Y += 20f;
                        }
                    }
                }
                
                if (!this.isExiting && Button.doButton(646464029 + this.PID, this.bounds.X + 4, 
                    this.bounds.Y + this.bounds.Height - 24, this.bounds.Width - 8, 20, "Close ADB Scanner", 
                    new Color?(Color.Lime * 0.8f)))
                {
                    this.isExiting = true;
                }
            }
            else
            {
                Rectangle scanRect = new Rectangle(this.bounds.X + 1, this.bounds.Y + 26, this.bounds.Width - 2, this.bounds.Height - 28);
                this.spriteBatch.Draw(Utils.white, scanRect, Color.Black * 0.8f);
                
                Vector2 pos = new Vector2((float)(scanRect.X + 8), (float)(scanRect.Y + 8));
                
                TextItem.doFontLabel(pos, "Android Debug Bridge Scanner v2.1", titleFont, 
                    new Color?(Color.Lime), (float)(scanRect.Width - 16), 22f, false);
                pos.Y += 25f;
                
                Rectangle separatorRect = new Rectangle((int)pos.X, (int)pos.Y, scanRect.Width - 16, 1);
                this.spriteBatch.Draw(Utils.white, separatorRect, Color.Lime * 0.4f);
                pos.Y += 8f;
                
                float progress = this.timer / (HasAndroidDevices() ? TOTAL_TIME : SHORTCUT_TIME);
                int logLines = (int)(progress * 8) + 1;
                
                string[] scanLogs = {
                    "Initializing ADB daemon...",
                    "Scanning network interfaces...",
                    "Checking port 5555 (ADB)...",
                    "Probing USB debugging endpoints...",
                    "Enumerating connected devices...",
                    "Validating device signatures...",
                    "Establishing secure connections...",
                    "Finalizing device discovery..."
                };
                
                for (int i = 0; i < Math.Min(logLines, scanLogs.Length); i++)
                {
                    Color logColor = Color.Cyan * (0.6f + 0.3f * (float)Math.Sin(this.timer * 2f + i * 0.5f));
                    string logText = scanLogs[i];
                    
                    if (i == logLines - 1 && i < scanLogs.Length - 1)
                    {
                        float charProgress = (progress * 8) - i;
                        int visibleChars = (int)(charProgress * logText.Length);
                        logText = logText.Substring(0, Math.Min(visibleChars, logText.Length));
                        if (visibleChars < scanLogs[i].Length)
                        {
                            logText += "_";
                        }
                    }
                    
                    TextItem.doFontLabel(pos, "[" + DateTime.Now.ToString("HH:mm:ss") + "] " + logText, font, 
                        new Color?(logColor), (float)(scanRect.Width - 16), 16f, false);
                    pos.Y += 18f;
                }
                
                pos.Y += 10f;
                Rectangle progressBg = new Rectangle((int)pos.X, (int)pos.Y, scanRect.Width - 16, 8);
                Rectangle progressFill = new Rectangle((int)pos.X, (int)pos.Y, (int)((scanRect.Width - 16) * progress), 8);
                
                this.spriteBatch.Draw(Utils.white, progressBg, Color.Gray * 0.3f);
                this.spriteBatch.Draw(Utils.white, progressFill, Color.Lime * 0.7f);
                
                pos.Y += 15f;
                TextItem.doFontLabel(pos, string.Format("Progress: {0:F1}%", progress * 100), font, 
                    new Color?(Color.White * 0.8f), (float)(scanRect.Width - 16), 16f, false);

                if (value2.X > 0f && value2.Y > 0f)
                {
                    Vector2 center = vector + value2 * 0.5f;
                    float radarRadius = Math.Min(value2.X, value2.Y) * 0.2f;
                    
                    for (int i = 1; i <= 3; i++)
                    {
                        float radius = radarRadius * i / 3f;
                        float alpha = 0.3f - (i * 0.1f);
                        Color circleColor = Color.Lime * alpha;
                        
                        for (float angle = 0; angle < Math.PI * 2; angle += 0.2f)
                        {
                            Vector2 point = center + new Vector2(
                                (float)Math.Cos(angle) * radius,
                                (float)Math.Sin(angle) * radius
                            );
                            this.spriteBatch.Draw(Utils.white, new Rectangle((int)point.X, (int)point.Y, 2, 2), circleColor);
                        }
                    }
                    
                    float sweepAngle = this.timer * 2f;
                    Vector2 sweepEnd = center + new Vector2(
                        (float)Math.Cos(sweepAngle) * radarRadius,
                        (float)Math.Sin(sweepAngle) * radarRadius
                    );
                    Utils.drawLine(this.spriteBatch, center, sweepEnd, Vector2.Zero, Color.Lime * 0.8f, 2f);
                }
            }
            
            TextItem.DrawShadow = drawShadow;
        }
        private Computer FindDeviceByIP(string ip)
        {
            foreach (Computer comp in this.os.netMap.nodes)
            {
                if (comp.ip == ip)
                {
                    return comp;
                }
            }
            return null;
        }
        
        private Computer FindDeviceByName(string name)
        {
            foreach (Computer comp in this.os.netMap.nodes)
            {
                if (comp.name == name)
                {
                    return comp;
                }
            }
            return null;
        }
    }
}