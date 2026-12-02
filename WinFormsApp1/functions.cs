using System;
using System.Collections.Generic;
using System.Text;
using swed32;

namespace ACCOOLMENU
{
    public class methods
    {
        public swed mem;
        public IntPtr moduleBase;
        public Entity ReadLocalPlayer()
        {
            var localPlayer = ReadEntity(mem.ReadPointer(moduleBase, Offsets.iLocalPlayer));
            localPlayer.viewAngle.X = mem.ReadFloat(localPlayer.baseAddress, Offsets.vAngles);
            localPlayer.viewAngle.Y = mem.ReadFloat(localPlayer.baseAddress, Offsets.vAngles + 0x4);
            return localPlayer;
        }


        public Entity ReadEntity(IntPtr entBase)
        {
            var ent = new Entity();

            ent.baseAddress = entBase;

            ent.currentAmmo = mem.ReadInt(ent.baseAddress, Offsets.iCurrentAmmo);
            ent.health = mem.ReadInt(ent.baseAddress, Offsets.iHealth);
            ent.team = mem.ReadInt(ent.baseAddress, Offsets.iTeam);

            ent.feet = mem.ReadVector3(entBase, Offsets.vFoot);
            ent.head = mem.ReadVector3(entBase, Offsets.vHead);
            
            ent.name = Encoding.UTF8.GetString(mem.ReadBytes(ent.baseAddress, Offsets.sName, 11));

            return ent;


        }

        public methods()
        {
            mem = new swed();
            mem.GetProcess("ac_client");
            moduleBase = mem.GetModuleBase(".exe");

        }

    }
}
