/*
*
* test exe, nothing to say
*
*/

using Hacknet;
using Hacknet.Extensions;
using Hacknet.Gui;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Pathfinder.Executable;
using Pathfinder.GUI;


namespace ProjectEclipse.Executables
{
    class TestExec : BaseExecutable
    {
        public int buttonID = PFButton.GetNextID();
        public TestExec(Rectangle location, OS operatingSystem, string[] args) : base(location, operatingSystem, args)
        {
            this.ramCost = 100;
            this.IdentifierName = "test";
        }

        public override void LoadContent()
        {
            base.LoadContent();
        }

        public override void Draw(float t)
        {
            base.Draw(t);
            drawTarget();
            drawOutline();
            bool test = Button.doButton(buttonID, bounds.X + 25, bounds.Y + 25, 100, 100, "Test", Color.Red);
            if (test)
            {
                this.os.write(ExtensionInfo.NODES_FOLDER);
            }
        }

        private float lifetime = 0f;
        public override void Update(float t)
        {
            base.Update(t);
            lifetime += t;
        }
    }
}
