/* 
*
* for one of the missions
* working
*
*/

using Hacknet;
using System;
using System.Xml;
using Pathfinder.Action;
using Pathfinder.Util;

namespace ProjectEclipse.Conditions
{
    public class LoginFailedCondition : PathfinderCondition
    {
        [XMLStorage]
        public string target;

        public override bool Check(object os_obj)
        {
            OS os = (OS)os_obj;
            Computer computer = Programs.getComputer(os, this.target);

            if (os.displayCache.StartsWith("loginData"))
            {
                string[] split = os.displayCache.Split(new string[] { "#$#$#$$#$&$#$#$#$#" }, StringSplitOptions.None);
                if (split.Length > 3)
                {
                    if (int.TryParse(split[3], out int loginResult))
                    {
                        if (loginResult == 0)
                        {
                            if (os.connectedComp == computer)
                            {
                                return true;
                            }
                        }
                    }
                }
            }

            return false;
        }


        public static PathfinderCondition DeserealizeFromReader(XmlReader rdr)
        {
            LoginFailedCondition condition = new LoginFailedCondition();
            if (rdr.MoveToAttribute("target"))
            {
                condition.target = rdr.ReadContentAsString();
            }
            if(condition.target == null)
            {   
                throw new FormatException("Need target! No target! Where target? Why target? Who target? Target?");
            }
            return condition;
        }
    }
}
